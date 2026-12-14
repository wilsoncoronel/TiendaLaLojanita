using System.Collections.Generic;
using System.Globalization;
using TiendaLaLojanita.Models.DTO;
using TiendaLaLojanita.Models.Interfaces;
using TiendaLaLojanita.Utilidad;
using System.Windows.Forms;

namespace TiendaLaLojanita.Views
{
    public partial class SeleccionArticulo : Form
    {
        private readonly IArticuloService articuloService;
        private readonly bool esVenta;
        private readonly List<ArticuloInventarioDTO> todosLosArticulos = new();
        private readonly HashSet<string> clavesSeleccionadas = new();
        private ProgressBar? prog;

        public List<ArticuloInventarioDTO> ArticulosSeleccionados { get; private set; } = new();

        public SeleccionArticulo(IArticuloService articuloService, bool esVenta = false)
        {
            InitializeComponent();
            this.articuloService = articuloService;
            this.esVenta = esVenta;
            ConfigurarTabla();
        }

        private async void SeleccionArticulo_Load(object sender, EventArgs e)
        {
            await CargarArticulos();
        }

        private void ConfigurarTabla()
        {
            dgvArticulos.ReadOnly = false;
            dgvArticulos.Columns["CostoUnitario"].HeaderText = esVenta ? "Valor venta" : "Costo unitario";
            dgvArticulos.Columns["CostoUnitario"].DefaultCellStyle.Format = "N2";
            dgvArticulos.Columns["CostoUnitario"].DefaultCellStyle.FormatProvider = CultureInfo.CurrentCulture;
            foreach (DataGridViewColumn columna in dgvArticulos.Columns)
            {
                columna.ReadOnly = columna.Name != "Seleccionar";
            }
        }

        private async Task CargarArticulos()
        {
            prog = new ProgressBar();
            try
            {
                prog.Show();
                var articulos = await articuloService.ListarTodosArticulos(esVenta);
                todosLosArticulos.Clear();
                todosLosArticulos.AddRange(articulos ?? new List<ArticuloInventarioDTO>());
                AplicarFiltro();

                if (todosLosArticulos.Count == 0)
                {
                    MessageBox.Show("No se encontraron artículos de inventario.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"No se pudieron cargar los artículos.\n\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                prog?.Hide();
                prog?.Dispose();
                prog = null;
            }
        }

        private void AplicarFiltro()
        {
            string filtro = txtArticuloBusqueda.Text.Trim();
            var articulos = string.IsNullOrWhiteSpace(filtro)
                ? todosLosArticulos
                : BuscarArticulos.PorCampos(todosLosArticulos, filtro, ObtenerCamposBusqueda);

            dgvArticulos.Rows.Clear();
            foreach (var articulo in articulos)
            {
                int fila = dgvArticulos.Rows.Add(
                    articulo.IdArticulo,
                    articulo.Articulo?.Nombre ?? string.Empty,
                    articulo.Articulo?.MarcaDTO?.Nombre ?? string.Empty,
                    articulo.Articulo?.UnidadMedidaDto?.Nombre ?? string.Empty,
                    articulo.Articulo?.UnidadValor?.ToString() ?? string.Empty,
                    articulo.NumeroLote,
                    articulo.Codigo,
                    articulo.StockDisponible,
                    esVenta ? articulo.Articulo?.ValorVenta ?? 0 : articulo.CostoUnitario,
                    articulo.FechaExpiracion?.ToString("dd/MM/yyyy") ?? string.Empty,
                    clavesSeleccionadas.Contains(ObtenerClave(articulo)));

                dgvArticulos.Rows[fila].Tag = articulo;
                if ((esVenta ? articulo.Articulo?.ValorVenta ?? 0 : articulo.CostoUnitario) == 0)
                {
                    dgvArticulos.Rows[fila].DefaultCellStyle.BackColor = Color.MistyRose;
                    dgvArticulos.Rows[fila].Cells["CostoUnitario"].ToolTipText = esVenta
                        ? "El artículo no tiene ValorVenta configurado."
                        : "El endpoint devolvió CostoUnitario = 0.";
                }
                else if (esVenta && articulo.StockDisponible == 0)
                {
                    dgvArticulos.Rows[fila].DefaultCellStyle.BackColor = Color.MistyRose;
                }
            }

            ActualizarContadorArticulosSeleccionados();
        }

        private static IEnumerable<string?> ObtenerCamposBusqueda(ArticuloInventarioDTO articulo)
        {
            string? unidadNombre = articulo.Articulo?.UnidadMedidaDto?.Nombre;
            string? unidadValor = articulo.Articulo?.UnidadValor?.ToString(CultureInfo.CurrentCulture);
            return new[]
            {
                articulo.Articulo?.Nombre,
                articulo.Articulo?.MarcaDTO?.Nombre,
                unidadNombre,
                unidadValor,
                string.IsNullOrWhiteSpace(unidadNombre) || string.IsNullOrWhiteSpace(unidadValor)
                    ? null
                    : $"{unidadValor} {unidadNombre}",
                articulo.NumeroLote,
                articulo.Codigo,
                articulo.FechaExpiracion?.ToString("dd/MM/yyyy", CultureInfo.CurrentCulture),
                articulo.FechaExpiracion?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)
            };
        }

        private static string ObtenerClave(ArticuloInventarioDTO articulo)
        {
            return $"{articulo.IdArticulo}|{articulo.NumeroLote}|{articulo.Codigo}";
        }

        private void ActualizarContadorArticulosSeleccionados()
        {
            txtArticulosSeleccionados.Text = clavesSeleccionadas.Count.ToString();
        }

        private void dgvArticulos_CurrentCellDirtyStateChanged(object? sender, EventArgs e)
        {
            if (dgvArticulos.IsCurrentCellDirty)
            {
                dgvArticulos.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void dgvArticulos_CellValueChanged(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || dgvArticulos.Columns[e.ColumnIndex].Name != "Seleccionar")
            {
                return;
            }

            if (dgvArticulos.Rows[e.RowIndex].Tag is not ArticuloInventarioDTO articulo)
            {
                return;
            }

            string clave = ObtenerClave(articulo);
            bool seleccionado = Convert.ToBoolean(dgvArticulos.Rows[e.RowIndex].Cells["Seleccionar"].Value ?? false);
            if (seleccionado)
            {
                clavesSeleccionadas.Add(clave);
            }
            else
            {
                clavesSeleccionadas.Remove(clave);
            }

            ActualizarContadorArticulosSeleccionados();
        }

        private void txtArticuloBusqueda_TextChanged(object? sender, EventArgs e)
        {
            AplicarFiltro();
        }

        private void btnBuscar_Click(object? sender, EventArgs e)
        {
            AplicarFiltro();
        }

        private void btnAgregar_Click(object? sender, EventArgs e)
        {
            prog = new ProgressBar();
            try
            {
                prog.Show();
                ArticulosSeleccionados = todosLosArticulos
                    .Where(a => clavesSeleccionadas.Contains(ObtenerClave(a)))
                    .ToList();

                if (ArticulosSeleccionados.Count == 0)
                {
                    MessageBox.Show("Debe seleccionar al menos un artículo.", "Dato requerido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                foreach (var articulo in ArticulosSeleccionados)
                {
                    if (articulo.CostoUnitario == 0)
                    {
                        articulo.CostoUnitario = esVenta
                            ? articulo.Articulo?.ValorVenta ?? 0
                            : articulo.Articulo?.ValorCompra ?? 0;
                    }
                    else if (esVenta)
                    {
                        articulo.CostoUnitario = articulo.Articulo?.ValorVenta ?? 0;
                    }
                }

                var articulosSinCosto = ArticulosSeleccionados
                    .Where(a => a.CostoUnitario == 0)
                    .Select(a => a.Articulo?.Nombre ?? $"Artículo {a.IdArticulo}")
                    .ToList();
                if (articulosSinCosto.Count > 0)
                {
                    DialogResult confirmar = MessageBox.Show(
                        $"Los siguientes artículos no tienen un valor de compra válido:\n{string.Join("\n", articulosSinCosto)}\n\n¿Desea importarlos de todas formas?",
                        "Costo unitario en cero",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning);
                    if (confirmar != DialogResult.Yes)
                    {
                        return;
                    }
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            finally
            {
                prog.Hide();
                prog.Dispose();
                prog = null;
            }
        }

        private void btnCerrar_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
