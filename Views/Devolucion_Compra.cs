using iText.Commons.Actions;
using iText.Layout.Element;
using SistemaTienda.DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TiendaLaLojanita.Models.DTO;
using TiendaLaLojanita.Models.Interfaces;
using TiendaLaLojanita.Services;
using TiendaLaLojanita.Utilidad;

namespace TiendaLaLojanita.Views
{
    public partial class Devolucion_Compra : Form, ISesionReceptor
    {
        private readonly ICompraService compraService;
        private readonly IProveedorService proveedorService;
        private List<CompraMinDTO> listaCompras;
        private List<DetalleCompraDTO> ListaDetallesCompra;
        private List<TipoDevolucionDTO> ListaTipoDevolucion;
        private List<DevolucionCompraDTO> ListaDevolucionesCompra;
        private List<DetalleDevolucionCompraDTO> ListaDetallesDevolucion;
        private List<DetalleDevolucionMemoria> detallesDevolucion = new();
        private List<ProveedorDTO> ListaProveedores;
        private CreditoProveedorDTO CreditoDevolucion;
        private List<ArticuloVentaDTO> ListaArticulosVenta;
        private List<TipoImpuestoDTO> ListaTipoImpuestoDTO;
        private int idCompra = 0;
        private decimal imp = 0;
        private int contador = 1;
        private int cant = 1;
        private ProgressBar prog;
        public readonly IDevolucionCompraService devolucionCompraService;
        private readonly ICreditoProveedorService creditoProveedorService;
        private readonly IImpuestoService impuestoService;
        private readonly IArticuloService articuloService;
        private List<ArticuloVentaDTO> listaTemp;
        private DevolucionCompraDTO DevolucionCompraDTO;
        private readonly ListBox sugerenciasArticulos = new ListBox();
        private bool seleccionandoSugerencia;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public SesionDTO Sesion { get; set; }
        private sealed class DetalleDevolucionMemoria
        {
            public int IdArticulo { get; init; }
            public int IdDetalleCompra { get; init; }
            public string Lote { get; init; } = string.Empty;
            public string Codigo { get; init; } = string.Empty;
            public string NombreArticulo { get; init; } = string.Empty;
            public decimal Valor { get; init; }
            public decimal Cantidad { get; set; }
            public ArticuloInventarioDTO ArticuloInventario { get; init; }
            public List<DetalleDevolucionCompraImpuestoDTO> Impuestos { get; init; } = new();

        }

        public Devolucion_Compra(
            ICompraService compraService,
            IProveedorService proveedorService,
            IDevolucionCompraService devolucionCompraService,
            ICreditoProveedorService creditoProveedorService,
            IImpuestoService impuestoService,
            IArticuloService articuloService)
        {
            InitializeComponent();
            this.compraService = compraService;
            this.proveedorService = proveedorService;
            this.devolucionCompraService = devolucionCompraService;
            this.creditoProveedorService = creditoProveedorService;
            this.impuestoService = impuestoService;
            this.articuloService = articuloService;
            this.listaCompras = new List<CompraMinDTO>();
            this.cbxEstado.SelectedIndex = 0;
            this.ListaDetallesCompra = new List<DetalleCompraDTO>();
            this.ListaTipoDevolucion = new List<TipoDevolucionDTO>();
            this.ListaProveedores = new List<ProveedorDTO>();
            this.detallesDevolucion = new List<DetalleDevolucionMemoria>();
            this.CreditoDevolucion = new CreditoProveedorDTO();
            this.ListaArticulosVenta = new List<ArticuloVentaDTO>();
            this.listaTemp = new List<ArticuloVentaDTO>();
            this.ListaTipoImpuestoDTO = new List<TipoImpuestoDTO>();
            ConfigurarSugerenciasArticulos();
        }

        private async void Devolucion_Compra_Load(object sender, EventArgs e)
        {
            this.HabilitarBusqueda(false);

            this.lblUsuario.Text = $"Usuario: {Sesion?.Usuario}";
            this.lblFechaIngreso.Text = $"Fecha Ingreso: {DateTime.Now.ToString("g")}";
            try
            {
                await this.CargarCombos();
            }
            catch (ApiException ex)
            {
                ApiErrorHandler.Mostrar(ex);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Ocurrió un error al cargar los catálogos: {ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }

            try
            {
                this.ListaArticulosVenta = await this.CargarListaArticulos();
            }
            catch (ApiException ex)
            {
                ApiErrorHandler.Mostrar(ex);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Ocurrió un error al cargar los artículos: {ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }

            ActualizarSugerenciasArticulos();
            this.HabilitarBusqueda(true);
        }

        private void HabilitarBusqueda(bool habilitar)
        {
            this.txtArtículo.Enabled = habilitar;
            this.button1.Enabled = habilitar;
        }

        private void ConfigurarSugerenciasArticulos()
        {
            sugerenciasArticulos.Visible = false;
            sugerenciasArticulos.IntegralHeight = false;
            sugerenciasArticulos.TabStop = false;
            txtArtículo.Parent.Controls.Add(sugerenciasArticulos);
            txtArtículo.TextChanged += (sender, e) => ActualizarSugerenciasArticulos();
            txtArtículo.Enter += (sender, e) => ActualizarSugerenciasArticulos();
            txtArtículo.Leave += OcultarSugerenciasAlPerderFoco;
            sugerenciasArticulos.Leave += OcultarSugerenciasAlPerderFoco;
            sugerenciasArticulos.MouseClick += (sender, e) =>
            {
                int indice = sugerenciasArticulos.IndexFromPoint(e.Location);
                if (indice != ListBox.NoMatches)
                {
                    sugerenciasArticulos.SelectedIndex = indice;
                    SeleccionarSugerenciaArticulo();
                }
            };
        }

        private void ActualizarSugerenciasArticulos()
        {
            if (seleccionandoSugerencia)
            {
                return;
            }

            var valores = ListaArticulosVenta
                .SelectMany(articulo => new[] { articulo.Nombre, articulo.Codigo, articulo.Lote })
                .Where(valor => !string.IsNullOrWhiteSpace(valor))
                .Distinct(StringComparer.OrdinalIgnoreCase);
            var coincidencias = BuscarArticulos.PorNombre(valores, txtArtículo.Text, valor => valor);
            sugerenciasArticulos.BeginUpdate();
            try
            {
                sugerenciasArticulos.Items.Clear();
                sugerenciasArticulos.Items.AddRange(coincidencias.Cast<object>().ToArray());
                sugerenciasArticulos.SelectedIndex = -1;
                sugerenciasArticulos.SetBounds(
                    txtArtículo.Left,
                    txtArtículo.Bottom,
                    txtArtículo.Width,
                    Math.Min(coincidencias.Count, 8) * sugerenciasArticulos.ItemHeight + 4);
                sugerenciasArticulos.Visible = txtArtículo.Focused && coincidencias.Count > 0;
                if (sugerenciasArticulos.Visible)
                {
                    sugerenciasArticulos.BringToFront();
                }
            }
            finally
            {
                sugerenciasArticulos.EndUpdate();
            }
        }

        private void OcultarSugerenciasAlPerderFoco(object? sender, EventArgs e)
        {
            if (IsDisposed || Disposing || !IsHandleCreated)
            {
                return;
            }

            BeginInvoke((Action)(() =>
            {
                if (!IsDisposed && !txtArtículo.Focused && !sugerenciasArticulos.Focused)
                {
                    sugerenciasArticulos.Visible = false;
                }
            }));
        }

        private void SeleccionarSugerenciaArticulo()
        {
            if (sugerenciasArticulos.SelectedItem is not string valor)
            {
                return;
            }

            seleccionandoSugerencia = true;
            try
            {
                txtArtículo.Text = valor;
                txtArtículo.SelectionStart = txtArtículo.TextLength;
                sugerenciasArticulos.Visible = false;
                txtArtículo.Focus();
            }
            finally
            {
                seleccionandoSugerencia = false;
            }
        }

        private async Task BusquedaArticulo()
        {
            string query =
               this.txtArtículo?.Text?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(query))
            {
                MessageBox.Show(
                    "Debe ingresar un nombre, código o lote.",
                    "Dato requerido",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            try
            {
                ArticuloVentaDTO articuloActual = null;
                ArticuloInventarioDTO articuloInventario = null;

                // 1. BUSCAR EN LA LISTA LOCAL

                articuloActual = this.ListaArticulosVenta.FirstOrDefault(art =>
                    (!string.IsNullOrWhiteSpace(art.Codigo) &&
                     art.Codigo.Equals(
                         query,
                         StringComparison.OrdinalIgnoreCase))
                    ||
                    (!string.IsNullOrWhiteSpace(art.Nombre) &&
                     art.Nombre.Equals(
                         query,
                         StringComparison.OrdinalIgnoreCase))
                    ||
                    (!string.IsNullOrWhiteSpace(art.Lote) &&
                     art.Lote.Equals(
                         query,
                         StringComparison.OrdinalIgnoreCase))
                );

                //articuloActual = this.ListaArticulosVenta.FirstOrDefault(art => string.Equals(art.Nombre, query, StringComparison.OrdinalIgnoreCase));

                // 2. SI NO SE ENCUENTRA, BUSCAR POR ID

                if (articuloActual == null &&
                    int.TryParse(query, out int idArticulo))
                {
                    articuloActual =
                        this.ListaArticulosVenta.FirstOrDefault(
                            art => art.Id == idArticulo);
                }


                // 3. CONSULTAR INVENTARIO

                if (articuloActual != null)
                {
                    articuloInventario =
                        await this.articuloService
                            .ObtenerArticuloInventarioId(
                                articuloActual.Id);
                }

                // 4. VALIDAR RESULTADO

                if (articuloInventario == null ||
                    articuloInventario.IdArticulo == 0)
                {
                    MessageBox.Show(
                        "No se encontró ningún artículo con el nombre, código o lote ingresado.",
                        "Artículo no encontrado",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    this.txtArtículo.Clear();

                    return;
                }

                // 5. COMPROBAR SI YA EXISTE EN EL DATAGRIDVIEW

                bool resp =
                    this.ComprobarArticuloDgv(
                        articuloInventario);

                if (resp)
                {
                    foreach (DataGridViewRow row in
                             this.dgvDetalleDevolucion.Rows)
                    {
                        if (row.Cells["IdArticulo"].Value != null &&
                            Convert.ToInt32(
                                row.Cells["IdArticulo"].Value)
                                == articuloInventario.IdArticulo &&
                            row.Cells["Lote"].Value != null &&
                            row.Cells["Lote"].Value.ToString()
                                == articuloInventario.NumeroLote)
                        {
                            row.Cells["Cantidad"].Value =
                                Convert.ToInt32(
                                    row.Cells["Cantidad"].Value) + 1;

                            this.CalcularTotales();
                            break;
                        }
                    }

                    this.LimpiarValores();
                }
                else
                {
                    this.CargarDataGrid(
                        articuloInventario);

                    this.LimpiarValores();
                }
            }
            catch (ApiException ex)
            {
                // =====================================================
                // ERROR PROVENIENTE DE LA API
                // =====================================================

                ApiErrorHandler.Mostrar(ex);

                this.txtArtículo.Clear();
            }
            catch (Exception ex)
            {
                // =====================================================
                // ERROR NO CONTROLADO
                // =====================================================

                MessageBox.Show(
                    $"Ocurrió un error inesperado: {ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                this.txtArtículo.Clear();
            }
        }
        private void CargarDataGrid(ArticuloInventarioDTO articuloActual)
        {
            ConfigurarColumnasDetallesVenta();

            int index = this.dgvDetalleDevolucion.Rows.Add();

            DataGridViewRow fila = this.dgvDetalleDevolucion.Rows[index];

            fila.Cells["IdDetalle"].Value = contador;
            fila.Cells["IdArticulo"].Value = articuloActual.Articulo.Id;
            fila.Cells["Articulo"].Value = articuloActual.Articulo.Nombre;
            fila.Cells["Codigo"].Value = articuloActual.Codigo;
            fila.Cells["Cantidad"].Value = cant;
            fila.Cells["ValorCompra"].Value = articuloActual.Articulo.ValorCompra;
            fila.Cells["Lote"].Value = articuloActual.NumeroLote;
            contador++;
            if (txtId.Text == "")
                this.CalcularTotales();
            else
                this.CalcularTotalesDesdeArticulo();
        }

        private void ConfigurarColumnasDetallesVenta()
        {
            if (this.dgvDetalleDevolucion.Columns.Count > 0)
            {
                if (!this.dgvDetalleDevolucion.Columns.Contains("Codigo"))
                {
                    this.dgvDetalleDevolucion.Columns.Add(new DataGridViewTextBoxColumn
                    {
                        Name = "Codigo",
                        HeaderText = "Código",
                        Visible = false
                    });
                }

                if (!this.dgvDetalleDevolucion.Columns.Contains("Lote"))
                {
                    this.dgvDetalleDevolucion.Columns.Add(new DataGridViewTextBoxColumn
                    {
                        Name = "Lote",
                        HeaderText = "Lote",
                        Visible = false
                    });
                }

                return;
            }

            this.dgvDetalleDevolucion.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "IdArticulo",
                HeaderText = "IdArticulo",
                Visible = false
            });
            this.dgvDetalleDevolucion.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "IdDetalle",
                HeaderText = "Id",
                Visible = false
            });
            this.dgvDetalleDevolucion.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Codigo",
                HeaderText = "Código",
                Visible = false
            });
            this.dgvDetalleDevolucion.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Lote",
                HeaderText = "Lote"
            });
            this.dgvDetalleDevolucion.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Articulo",
                HeaderText = "Articulo"
            });
            this.dgvDetalleDevolucion.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ValorCompra",
                HeaderText = "ValorCompra"
            });
            this.dgvDetalleDevolucion.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Cantidad",
                HeaderText = "Cantidad"
            });
            this.dgvDetalleDevolucion.Columns.Add(new DataGridViewImageColumn
            {
                Name = "Quitar",
                HeaderText = "Quitar"
            });

        }
        private void LimpiarValores()
        {
            this.imp = 0;
            this.txtArtículo.Clear();
        }

        private bool ComprobarArticuloDgv(ArticuloInventarioDTO articuloInventario)
        {
            foreach (DataGridViewRow row in dgvDetalleDevolucion.Rows)
            {
                if (row.Cells["IdArticulo"].Value != null && Convert.ToInt32(row.Cells["IdArticulo"].Value) == articuloInventario.IdArticulo && row.Cells["Lote"].Value != null && row.Cells["Lote"].Value.ToString() == articuloInventario.NumeroLote && row.Cells["Codigo"].Value.ToString() == articuloInventario.Codigo)
                {
                    return true;
                    break;
                }
            }
            return false;
        }
        private async void btnBuscarCompra_Click(object sender, EventArgs e)
        {
            this.ValidacionBusquedaVacia();
            var compra = await this.BuscarCompra();
            this.CargarTablaCompra(compra);
        }
        private async Task<List<ArticuloVentaDTO>> CargarListaArticulos()
        {
            List<ArticuloVentaDTO> listaArticulos;
            listaArticulos = await this.articuloService.ListaDevolucionArticulos();
            if (listaArticulos is null || listaArticulos.Count == 0)
            {
                MessageBox.Show("No se encontraron artículos en el sistema", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                throw new Exception("No se encontraron artículos en el sistema");
            }
            return listaArticulos;
        }
        private async Task CargarCombos()
        {
            this.ListaTipoDevolucion = await this.devolucionCompraService.ListaTiposDevolucion();
            this.cbxTipoDevolucion.DataSource = this.ListaTipoDevolucion;
            this.cbxTipoDevolucion.DisplayMember = "Nombre";
            this.cbxTipoDevolucion.ValueMember = "Id";

            this.ListaProveedores = await this.proveedorService.ListarProveedores()
                ?? new List<ProveedorDTO>();
            this.cbxProveedor.DataSource = this.ListaProveedores;
            this.cbxProveedor.DisplayMember = "RazonSocial";
            this.cbxProveedor.ValueMember = "Id";
            this.cbxProveedor.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            this.cbxProveedor.AutoCompleteSource = AutoCompleteSource.CustomSource;

            this.ListaTipoImpuestoDTO = await this.impuestoService.ListarTipoImpuestos();
            var proveedoresAutoComplete = new AutoCompleteStringCollection();
            foreach (var proveedor in this.ListaProveedores)
            {
                if (!string.IsNullOrWhiteSpace(proveedor.RazonSocial))
                {
                    proveedoresAutoComplete.Add(proveedor.RazonSocial.ToUpperInvariant());
                }
            }

            this.cbxProveedor.AutoCompleteCustomSource = proveedoresAutoComplete;
        }



        private async void button1_Click(object sender, EventArgs e)
        {
            await this.AgregarArticuloDesdeBusqueda();
        }

        private async void txtArtículo_KeyDown(object sender, KeyEventArgs e)
        {
            if (sugerenciasArticulos.Visible && (e.KeyCode == Keys.Down || e.KeyCode == Keys.Up))
            {
                int indice = sugerenciasArticulos.SelectedIndex;
                indice = e.KeyCode == Keys.Down
                    ? Math.Min(indice + 1, sugerenciasArticulos.Items.Count - 1)
                    : indice < 0 ? sugerenciasArticulos.Items.Count - 1 : Math.Max(indice - 1, 0);
                sugerenciasArticulos.SelectedIndex = indice;
                e.SuppressKeyPress = true;
                return;
            }

            if (sugerenciasArticulos.Visible && e.KeyCode == Keys.Escape)
            {
                sugerenciasArticulos.Visible = false;
                e.SuppressKeyPress = true;
                return;
            }

            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                if (sugerenciasArticulos.Visible && sugerenciasArticulos.SelectedIndex >= 0)
                {
                    SeleccionarSugerenciaArticulo();
                    return;
                }

                if (!string.IsNullOrWhiteSpace(txtArtículo.Text))
                {
                    await this.AgregarArticuloDesdeBusqueda();
                }
            }
        }

        private async Task AgregarArticuloDesdeBusqueda()
        {
            string consulta = this.txtArtículo.Text.Trim();
            if (string.IsNullOrWhiteSpace(consulta))
            {
                MessageBox.Show("Ingrese un nombre, código, lote o ID de artículo.", "Dato requerido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var articulo = this.ListaArticulosVenta.FirstOrDefault(item =>
                string.Equals(item.Nombre, consulta, StringComparison.OrdinalIgnoreCase) ||
                string.Equals(item.Codigo, consulta, StringComparison.OrdinalIgnoreCase) ||
                string.Equals(item.Lote, consulta, StringComparison.OrdinalIgnoreCase));

            if (articulo == null && int.TryParse(consulta, out int idArticulo))
            {
                articulo = this.ListaArticulosVenta.FirstOrDefault(item => item.Id == idArticulo);
            }

            if (articulo == null)
            {
                MessageBox.Show("No se encontró ningún artículo con el valor ingresado.", "Artículo no encontrado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            await this.AgregarArticulo(articulo);
        }

        private async Task AgregarArticulo(ArticuloVentaDTO articuloBusqueda)
        {
            try
            {
                var articuloInventario = await this.articuloService.ObtenerArticuloInventarioId(articuloBusqueda.Id);
                if (articuloInventario == null || articuloInventario.IdArticulo == 0)
                {
                    MessageBox.Show("El artículo no tiene inventario disponible.", "Artículo no disponible", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                var articulo = await this.articuloService.ObtenerArticuloId(articuloBusqueda.Id);
                await this.AgregarDetalleInventario(
                    articuloInventario,
                    articuloInventario.Codigo ?? articuloBusqueda.Codigo ?? string.Empty,
                    articuloInventario.NumeroLote ?? articuloBusqueda.Lote ?? string.Empty,
                    articulo?.Nombre ?? articuloInventario.Articulo.Nombre ?? articuloBusqueda.Nombre,
                    articuloInventario.Articulo.ValorCompra);
                this.LimpiarBusquedaArticulo();
            }
            catch (ApiException ex)
            {
                ApiErrorHandler.Mostrar(ex);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ocurrió un error al cargar el artículo: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task AgregarDetalleInventario(
            ArticuloInventarioDTO articuloInventario, string codigo, string lote, string nombre, decimal valor)
        {
            if (articuloInventario.IdArticulo <= 0)
            {
                throw new InvalidOperationException("El artículo seleccionado no tiene un identificador válido.");
            }

            var existente = this.detallesDevolucion.FirstOrDefault(detalle =>
                detalle.IdArticulo == articuloInventario.IdArticulo &&
                string.Equals(detalle.Lote, lote, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(detalle.Codigo, codigo, StringComparison.OrdinalIgnoreCase));

            if (existente != null)
            {
                existente.Cantidad++;
                this.SincronizarFila(existente);
            }
            else
            {
                var impuestos = await this.CopiarImpuestosArticulo(articuloInventario);
                foreach (var impuesto in impuestos)
                {
                    CalcularImpuestos.Calcular(impuesto.TipoImpuestoDTO, valor, 1, impuesto.Valor);
                }

                var detalleNuevo = new DetalleDevolucionMemoria
                {
                    IdArticulo = articuloInventario.IdArticulo,
                    Lote = lote,
                    Codigo = codigo,
                    NombreArticulo = nombre,
                    Valor = valor,
                    Cantidad = 1,
                    ArticuloInventario = articuloInventario,
                    Impuestos = impuestos
                };

                this.detallesDevolucion.Add(detalleNuevo);
                this.AgregarFila(detalleNuevo);
            }

            this.CalcularTotales();
        }

        private async Task<List<DetalleDevolucionCompraImpuestoDTO>> CopiarImpuestosArticulo(ArticuloInventarioDTO articuloInventario)
        {
            var articulo = articuloInventario?.Articulo;
            var impuestos = (articulo?.ArticulosImpuestosDTO ?? new List<ArticuloImpuestoMinDTO>())
                .Where(item => item.Estado && item.ImpuestoDTO != null)
                .Select(item => new DetalleDevolucionCompraImpuestoDTO
                {
                    IdImpuesto = item.ImpuestoDTO.Id,
                    Nombre = item.ImpuestoDTO.Nombre,
                    IdTipoCalculo = item.ImpuestoDTO.IdTipoCalculo,
                    Valor = item.ImpuestoDTO.Valor,
                    TipoImpuestoDTO = this.ResolverTipoImpuesto(item.ImpuestoDTO.IdTipoCalculo),
                    Estado = true
                })
                .ToList();

            if (impuestos.Count > 0 || articulo == null)
            {
                return impuestos;
            }

            var impuestosArticulo = await this.articuloService.ListaImpuestosArticuloId(articulo.Id);
            return (impuestosArticulo ?? new List<ImpuestoDTO>())
                .Select(impuesto => new DetalleDevolucionCompraImpuestoDTO
                {
                    IdImpuesto = impuesto.Id,
                    Nombre = impuesto.Nombre,
                    IdTipoCalculo = impuesto.IdTipoCalculo,
                    Valor = impuesto.Valor,
                    TipoImpuestoDTO = this.ResolverTipoImpuesto(impuesto.IdTipoCalculo),
                    Estado = impuesto.Estado
                })
                .ToList();
        }

        private TipoImpuestoDTO ResolverTipoImpuesto(int idTipoCalculo)
        {
            return this.ListaTipoImpuestoDTO?.FirstOrDefault(tipo => tipo.Id == idTipoCalculo);
        }

        private void LimpiarBusquedaArticulo()
        {
            this.txtArtículo.Clear();
            this.txtArtículo.Focus();
        }

        private void AgregarFila(DetalleDevolucionMemoria detalle)
        {
            int indice = this.dgvDetalleDevolucion.Rows.Add();
            DataGridViewRow fila = this.dgvDetalleDevolucion.Rows[indice];

            fila.Cells["IdArticulo"].Value = detalle.IdArticulo;
            fila.Cells["IdDetalle"].Value = detalle.IdDetalleCompra;
            fila.Cells["Codigo"].Value = detalle.Codigo;
            fila.Cells["Lote"].Value = detalle.Lote;
            fila.Cells["Articulo"].Value = detalle.NombreArticulo;
            fila.Cells["ValorCompra"].Value = detalle.Valor;
            fila.Cells["Cantidad"].Value = detalle.Cantidad;
        }

        private void SincronizarFila(DetalleDevolucionMemoria detalle)
        {
            foreach (DataGridViewRow row in this.dgvDetalleDevolucion.Rows)
            {
                if (row.IsNewRow ||
                    Convert.ToInt32(row.Cells["IdArticulo"].Value ?? 0) != detalle.IdArticulo ||
                    !string.Equals(row.Cells["Lote"].Value?.ToString(), detalle.Lote, StringComparison.OrdinalIgnoreCase) ||
                    !string.Equals(row.Cells["Codigo"].Value?.ToString(), detalle.Codigo, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                row.Cells["Cantidad"].Value = detalle.Cantidad;
                return;
            }
        }

        private async Task BuscarDevolucionesPorFechas()
        {
            DateOnly fechaInicial = DateOnly.FromDateTime(this.dtpFechaInicial.Value);
            DateOnly fechaFinal = DateOnly.FromDateTime(this.dtpFechaFinal.Value);

            if (fechaInicial > fechaFinal)
            {
                this.dgvDevoluciones.Rows.Clear();
                MessageBox.Show("La fecha inicial no puede ser posterior a la fecha final.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            this.prog = new ProgressBar();
            try
            {
                this.prog.Show();
                this.ListaDevolucionesCompra = await this.devolucionCompraService.ListarDevolucionesFechas(fechaInicial, fechaFinal)
                    ?? new List<DevolucionCompraDTO>();
                this.CargarTablaDevoluciones();
            }
            catch (Exception ex)
            {
                this.dgvDevoluciones.Rows.Clear();
                this.ListaDevolucionesCompra.Clear();
                MessageBox.Show($"Ocurrió un error al consultar las devoluciones: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                this.prog.Hide();
                this.prog.Dispose();
                this.prog = null;
            }
        }

        private void CargarTablaCreditosDevolucion()
        {
            this.dgvCreditosDevolucion.Rows.Clear();

            if (this.CreditoDevolucion == null)
            {
                MessageBox.Show("La devolución seleccionada no tiene créditos asociados.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }


            this.dgvCreditosDevolucion.Rows.Add(
                this.CreditoDevolucion.Id,
                this.CreditoDevolucion.ValorOriginal,
                this.CreditoDevolucion.ValorDisponible,
                this.CreditoDevolucion.FechaCreacion.ToString("dd/MM/yyyy"),
                this.CreditoDevolucion.Estado ? "ACTIVO" : "INACTIVO");


            this.CargarTablaMovimientosCredito();
        }

        private void CargarTablaMovimientosCredito()
        {
            this.dgvMovimientosCredito.Rows.Clear();

            var movimientos = (this.CreditoDevolucion?.Movimientos
                ?? new List<CreditoProveedorMovimientoDTO>())
                .GroupBy(movimiento => movimiento.Id)
                .Select(grupo => grupo.First())
                .ToList();

            foreach (var movimiento in movimientos)
            {
                this.dgvMovimientosCredito.Rows.Add(
                    movimiento.Id,
                    movimiento.TipoMovimiento,
                    movimiento.Valor,
                    movimiento.FechaCreacion.ToString("dd/MM/yyyy"),
                    movimiento.Observacion ?? string.Empty,
                    movimiento.Estado ? "ACTIVO" : "INACTIVO");
            }
        }

        private async Task CargarCreditosPorDevolucion(int idDevolucion)
        {
            this.dgvCreditosDevolucion.Rows.Clear();
            this.dgvMovimientosCredito.Rows.Clear();
            this.CreditoDevolucion = new CreditoProveedorDTO();

            this.prog = new ProgressBar();
            try
            {
                this.prog.Show();
                this.CreditoDevolucion = await this.devolucionCompraService.VerCreditoPorDevolucion(idDevolucion)
                    ?? new CreditoProveedorDTO();
                this.CargarTablaCreditosDevolucion();
            }
            catch (Exception ex)
            {
                this.CreditoDevolucion = new CreditoProveedorDTO();
                this.dgvCreditosDevolucion.Rows.Clear();
                this.dgvMovimientosCredito.Rows.Clear();
                MessageBox.Show($"Ocurrió un error al consultar el crédito de la devolución: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                this.prog.Hide();
                this.prog.Dispose();
                this.prog = null;
            }
        }


        private void CargarTablaDevoluciones()
        {
            this.dgvDevoluciones.Rows.Clear();

            if (this.ListaDevolucionesCompra.Count == 0)
            {
                MessageBox.Show("No se encontraron devoluciones en el rango de fechas seleccionado.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            foreach (var devolucion in this.ListaDevolucionesCompra)
            {
                this.dgvDevoluciones.Rows.Add(
                    devolucion.Id,
                    devolucion.ProveedorDTO?.RazonSocial ?? string.Empty,
                    devolucion.FechaCreacion.ToString("dd/MM/yyyy"),
                    devolucion.Estado == 1 ? "ACTIVO" : "INACTIVO");
            }
        }

        private async void txtBuscarCompra_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter)
                return;
            this.ValidacionBusquedaVacia();
            e.SuppressKeyPress = true;
            e.Handled = true;
            var compra = await this.BuscarCompra();
            this.CargarTablaCompra(compra);
        }

        private void ValidacionBusquedaVacia()
        {
            if (this.txtBuscarCompra.Text == "")
            {
                MessageBox.Show("Ingrese un parametro de busqueda para realizar la busqueda.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }

        private async Task<List<CompraMinDTO>> BuscarCompra()
        {
            return await this.compraService.ListaCompraDevolucion(this.txtBuscarCompra.Text.Trim());
        }

        private async void btnBuscarDevoluciones_Click(object sender, EventArgs e)
        {
            await this.BuscarDevolucionesPorFechas();
        }

        private void CargarTablaCompra(List<CompraMinDTO> compras)
        {
            if (compras == null || compras.Count == 0)
            {
                MessageBox.Show("No se encontraron compras con el parametro de busqueda.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            this.dgvCompraDevolucion.Rows.Clear();
            foreach (var compra in compras)
            {
                this.dgvCompraDevolucion.Rows.Add(compra.Id, compra.FechaCompra, compra.Documento, compra.ProveedorMinDto.RazonSocial, compra.EstadoCompra.Nombre);
            }
        }

        private async void dgvCompraDevolucion_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.RowIndex >= this.dgvCompraDevolucion.Rows.Count)
                return;

            if (this.dgvCompraDevolucion.Columns[e.ColumnIndex].Name != "Seleccionar")
                return;

            if (!int.TryParse(this.dgvCompraDevolucion.Rows[e.RowIndex].Cells["Id"].Value?.ToString(), out int idCompra))
                return;

            this.idCompra = idCompra;
            await this.CargarDetallesCompraAsync(idCompra);
        }

        private async Task CargarDetallesCompraAsync(int idCompra)
        {
            this.ListaDetallesCompra = await this.compraService.ListarDetallesCompra(idCompra)
                ?? new List<DetalleCompraDTO>();
            this.ListaDetallesDevolucion = new List<DetalleDevolucionCompraDTO>();
            this.CargarTablaDetallesDevolucionCompra();
        }

        private async Task CargarDetallesDevolucionAsync(int idDevolucion)
        {

            this.ListaDetallesDevolucion = await this.devolucionCompraService.ListarDetallesDevolucion(idDevolucion)
                ?? new List<DetalleDevolucionCompraDTO>();
            this.CargarTablaDetallesDevolucionCompra();
        }

        private void CargarTablaDetallesDevolucionCompra()
        {
            this.dgvDetalleDevolucion.Rows.Clear();
            this.detallesDevolucion.Clear();

            if (this.ListaDetallesDevolucion != null && this.ListaDetallesDevolucion.Count > 0)
            {
                foreach (var detalle in this.ListaDetallesDevolucion)
                {
                    var detalleMemoria = new DetalleDevolucionMemoria
                    {
                        IdArticulo = detalle.IdArticulo,
                        IdDetalleCompra = detalle.Id,
                        Codigo = string.Empty,
                        Lote = string.Empty,
                        NombreArticulo = detalle.ArticuloDTO?.Nombre ?? string.Empty,
                        Valor = detalle.Valor,
                        Cantidad = detalle.Cantidad,
                        Impuestos = (detalle.Impuestos ?? new List<ImpuestoDetalleDevolucionDTO>())
                            .Select(impuesto => new DetalleDevolucionCompraImpuestoDTO
                            {
                                IdImpuesto = impuesto.Id,
                                Nombre = impuesto.Nombre,
                                IdTipoCalculo = impuesto.IdTipoCalculo,
                                Valor = impuesto.Valor,
                                Estado = impuesto.Estado,
                                TipoImpuestoDTO = this.ResolverTipoImpuesto(impuesto.IdTipoCalculo)
                            })
                            .ToList()
                    };

                    this.detallesDevolucion.Add(detalleMemoria);
                    this.AgregarFila(detalleMemoria);
                }

                this.CalcularTotales();
            }
            else
            {
                foreach (var detalle in this.ListaDetallesCompra)
                {
                    var detalleMemoria = new DetalleDevolucionMemoria
                    {
                        IdArticulo = detalle.IdArticulo,
                        IdDetalleCompra = detalle.Id,
                        Codigo = detalle.Codigo ?? string.Empty,
                        Lote = detalle.Lote ?? string.Empty,
                        NombreArticulo = detalle.ArticuloDTO?.Nombre ?? string.Empty,
                        Valor = detalle.ValorCompra,
                        Cantidad = (int)detalle.Cantidad,
                        Impuestos = (detalle.Impuestos ?? new List<DetalleImpuestoCreacionDTO>())
                            .Select(impuesto => new DetalleDevolucionCompraImpuestoDTO
                            {
                                IdImpuesto = impuesto.IdImpuesto,
                                Nombre = impuesto.Nombre,
                                IdTipoCalculo = impuesto.IdTipoCalculo,
                                Valor = impuesto.Valor,
                                Estado = true,
                                TipoImpuestoDTO = this.ResolverTipoImpuesto(impuesto.IdTipoCalculo)
                            })
                            .ToList()
                    };

                    this.detallesDevolucion.Add(detalleMemoria);
                    this.AgregarFila(detalleMemoria);
                }
                this.CalcularTotalesDesdeArticulo();
            }

        }

        private void CalcularTotales()
        {
            this.SincronizarDetallesDesdeGrilla();
            decimal subtotal = 0m;
            var impuestos = new Dictionary<(int Id, string Nombre), decimal>();

            foreach (var detalle in this.detallesDevolucion)
            {
                subtotal += detalle.Valor * detalle.Cantidad;

                foreach (var impuesto in detalle.Impuestos ?? new List<DetalleDevolucionCompraImpuestoDTO>())
                {
                    decimal valorImpuesto = CalcularImpuestos.Calcular(
                        impuesto.TipoImpuestoDTO,
                        detalle.Valor,
                        detalle.Cantidad,
                        impuesto.Valor);

                    var clave = (impuesto.IdImpuesto, impuesto.Nombre ?? string.Empty);
                    impuestos[clave] = impuestos.TryGetValue(clave, out decimal acumulado)
                        ? acumulado + valorImpuesto
                        : valorImpuesto;
                }
            }

            this.dgvTotales.Rows.Clear();
            foreach (var impuesto in impuestos)
            {
                this.dgvTotales.Rows.Add(impuesto.Key.Nombre, impuesto.Value);
            }

            decimal totalGeneral = subtotal + impuestos.Values.Sum();
            this.txtTotales.Text = totalGeneral.ToString("C2", CultureInfo.GetCultureInfo("en-US"));
        }

        private void CalcularTotalesDesdeArticulo()
        {
            this.CalcularTotales();
        }

        private void SincronizarDetallesDesdeGrilla()
        {
            foreach (DataGridViewRow row in this.dgvDetalleDevolucion.Rows)
            {
                if (row.IsNewRow ||
                    !int.TryParse(row.Cells["IdArticulo"].Value?.ToString(), out int idArticulo) ||
                    !int.TryParse(row.Cells["Cantidad"].Value?.ToString(), out int cantidad))
                {
                    continue;
                }

                string lote = row.Cells["Lote"].Value?.ToString() ?? string.Empty;
                string codigo = row.Cells["Codigo"].Value?.ToString() ?? string.Empty;
                var detalle = this.detallesDevolucion.FirstOrDefault(item =>
                    item.IdArticulo == idArticulo &&
                    string.Equals(item.Lote, lote, StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(item.Codigo, codigo, StringComparison.OrdinalIgnoreCase));

                if (detalle != null && cantidad >= 0)
                {
                    detalle.Cantidad = cantidad;
                }
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            this.CrearDevolucionCompra();
        }

        private async void CrearDevolucionCompra()
        {
            if (this.txtId.Text != "")
            {
                return;
            }

            if (!this.ValidarDevolucionNueva())
            {
                return;
            }

            bool respuesta = this.ConfirmaAccion("Al registrar una devolución se afectará el inventario, ¿está seguro de continuar?");
            if (!respuesta)
                return;

            var devolucionCompra = this.CargarDevolucionCompra();
            prog = new ProgressBar();
            prog.Show();
            var resultado = await this.devolucionCompraService.CrearDevolucionCompra(devolucionCompra);
            prog.Hide();
            if (resultado > 0)
            {
                MessageBox.Show("Devolución de compra creada exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.LimpiarFormulario();
            }
            else
            {
                MessageBox.Show("Ocurrió un error al crear la devolución de compra.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidarDevolucionNueva()
        {
            if (this.cbxProveedor.SelectedValue is not int idProveedor || idProveedor <= 0)
            {
                MessageBox.Show("Seleccione un proveedor.", "Dato requerido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (this.cbxTipoDevolucion.SelectedValue is not int idTipoDevolucion || idTipoDevolucion <= 0)
            {
                MessageBox.Show("Seleccione un tipo de devolución.", "Dato requerido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            this.SincronizarDetallesDesdeGrilla();
            if (this.detallesDevolucion.All(detalle => detalle.Cantidad <= 0))
            {
                MessageBox.Show("Agregue al menos un artículo con cantidad válida.", "Detalle requerido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private bool ConfirmaAccion(string mensaje)
        {
            DialogResult respuesta = MessageBox.Show(
                mensaje,
                "Confirmar",
                MessageBoxButtons.OKCancel,
                MessageBoxIcon.Question
            );
            if (respuesta == DialogResult.OK)
            {
                return true;
            }
            return false;
        }

        private void LimpiarFormulario()
        {
            this.dgvCompraDevolucion.Rows.Clear();
            this.dgvDetalleDevolucion.Rows.Clear();
            this.txtMotivo.Clear();
            this.txtArtículo.Clear();
            this.cbxEstado.SelectedIndex = 0;
            this.cbxTipoDevolucion.SelectedIndex = 0;
            this.dgvTotales.Rows.Clear();
            this.txtTotales.Text = 0m.ToString("C2", CultureInfo.GetCultureInfo("en-US"));
            this.ListaDetallesCompra.Clear();
            this.ListaDetallesDevolucion?.Clear();
            this.detallesDevolucion.Clear();
            this.listaCompras.Clear();
            this.idCompra = 0;
            this.dgvCreditosDevolucion.Rows.Clear();
            this.dgvMovimientosCredito.Rows.Clear();
            this.CreditoDevolucion = new CreditoProveedorDTO();
        }

        private void btnBorrar_Click(object sender, EventArgs e)
        {
            this.LimpiarFormulario();
        }

        private DevolucionCompraCreacionDTO CargarDevolucionCompra()
        {
            this.SincronizarDetallesDesdeGrilla();
            var devolucionCompra = new DevolucionCompraCreacionDTO
            {
                Estado = cbxEstado.SelectedIndex == 0 ? 1 : 2,
                FechaCreacion = DateTime.Now,
                Motivo = this.txtMotivo.Text,
                IdProveedor = Convert.ToInt32(this.cbxProveedor.SelectedValue),
                IdTipoDevolucion = Convert.ToInt32(this.cbxTipoDevolucion.SelectedValue),
                IdUsuarioCreador = this.Sesion.Id,
                DetalleDevolucionCompraCreacionDTO = this.detallesDevolucion
                    .Where(detalle => detalle.Cantidad > 0)
                    .Select(detalle => new DetalleDevolucionCompraCreacionDTO
                    {
                        IdArticulo = detalle.IdArticulo,
                        Cantidad = detalle.Cantidad,
                        Valor = detalle.Valor,
                        Estado = true,
                        ImpuestosDetalleDTO = detalle.Impuestos
                            .Select(impuesto => new DetalleDevolucionCompraImpuestoDTO
                            {
                                IdImpuesto = impuesto.IdImpuesto,
                                Nombre = impuesto.Nombre,
                                IdTipoCalculo = impuesto.IdTipoCalculo,
                                Valor = impuesto.Valor,
                                Estado = impuesto.Estado,
                                TipoImpuestoDTO = this.ResolverTipoImpuesto(impuesto.IdTipoCalculo)
                            })
                            .ToList()
                    })
                    .ToList()
            };
            return devolucionCompra;
        }
        private void dgvDetalleDevolucion_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 ||
                e.ColumnIndex < 0 ||
                dgvDetalleDevolucion.Rows[e.RowIndex].IsNewRow)
            {
                return;
            }

            if (dgvDetalleDevolucion.Columns[e.ColumnIndex].Name == "Quitar")
            {
                this.EliminarDetalleMemoria(dgvDetalleDevolucion.Rows[e.RowIndex]);
                dgvDetalleDevolucion.Rows.RemoveAt(e.RowIndex);
                if (this.detallesDevolucion.Any(detalle => detalle.ArticuloInventario != null))
                {
                    this.CalcularTotalesDesdeArticulo();
                }
                else
                {
                    this.CalcularTotales();
                }
            }
        }

        private void dgvDetalleDevolucion_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 &&
                e.ColumnIndex >= 0 &&
                this.dgvDetalleDevolucion.Columns[e.ColumnIndex].Name == "Cantidad")
            {
                if (this.detallesDevolucion.Any(detalle => detalle.ArticuloInventario != null))
                {
                    this.CalcularTotalesDesdeArticulo();
                }
                else
                {
                    this.CalcularTotales();
                }
            }
        }

        private void EliminarDetalleMemoria(DataGridViewRow row)
        {
            if (!int.TryParse(row.Cells["IdArticulo"].Value?.ToString(), out int idArticulo))
            {
                return;
            }

            string lote = row.Cells["Lote"].Value?.ToString() ?? string.Empty;
            string codigo = row.Cells["Codigo"].Value?.ToString() ?? string.Empty;
            var detalle = this.detallesDevolucion.FirstOrDefault(item =>
                item.IdArticulo == idArticulo &&
                string.Equals(item.Lote, lote, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(item.Codigo, codigo, StringComparison.OrdinalIgnoreCase));

            if (detalle != null)
            {
                this.detallesDevolucion.Remove(detalle);
            }
        }

        private async void btnBuscarCompraArticulo_Click(object sender, EventArgs e)
        {
            this.ValidarCamposBuscarArtiuclo();
            var compra = await this.BuscarCompraArticulo();
            this.CargarTablaCompra(compra);
        }

        private void ValidarCamposBuscarArtiuclo()
        {
            if (this.txtCodigoArticulo.Text == "" && this.txtLoteArticulo.Text == "" && this.txtIdArticulo.Text == "")
            {
                MessageBox.Show("Debe ingresar el código, lote y seleccionar una compra para buscar un artículo.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }

        private async Task<List<CompraMinDTO>> BuscarCompraArticulo()
        {
            return await this.compraService.BuscarCompraArticulo(this.txtCodigoArticulo.Text, this.txtLoteArticulo.Text, Convert.ToInt32(this.txtIdArticulo.Text));
        }



        private async void dgvDevolucion_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.RowIndex >= this.dgvDevoluciones.Rows.Count)
            {
                return;
            }

            if (this.dgvDevoluciones.Columns[e.ColumnIndex].Name != "Cargar")
            {
                return;
            }

            if (!int.TryParse(this.dgvDevoluciones.Rows[e.RowIndex].Cells["IdDev"].Value?.ToString(), out int idDevolucion))
            {
                return;
            }

            var devolucion = this.ListaDevolucionesCompra.FirstOrDefault(d => d.Id == idDevolucion);
            if (devolucion == null)
            {
                return;
            }

            this.tabControl1.SelectedTab = this.tabPage1;
            await this.CargarDevolucionCompra(devolucion.Id);
            await this.CargarCreditosPorDevolucion(idDevolucion);
        }

        private async void btnRecargarArticulos_Click(object sender, EventArgs e)
        {
            this.prog = new ProgressBar();
            this.prog.Show();
            var resp = ConfirmaAccion("Se recargarán los artículos, desea continuar?");

            if (resp != true)
            {
                return;
            }

            this.UseWaitCursor = true;
            try
            {
                this.ListaArticulosVenta = await this.CargarListaArticulos();
                this.prog.Hide();
            }
            catch (ApiException ex)
            {
                this.ListaArticulosVenta = new List<ArticuloVentaDTO>();
                ApiErrorHandler.Mostrar(ex);
            }
            catch (Exception ex)
            {
                this.ListaArticulosVenta = new List<ArticuloVentaDTO>();
                this.prog.Hide();
                MessageBox.Show(
                    $"Ocurrió un error al recargar los artículos: {ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                this.UseWaitCursor = false;
                ActualizarSugerenciasArticulos();
            }
        }

        private async Task CargarDevolucionCompra(int idDevolucion)
        {
            this.prog = new ProgressBar();
            try
            {
                this.prog.Show();
                var devolucion = await this.devolucionCompraService.CargarDevolucion(idDevolucion);
                this.CargarDevolucionForm(devolucion);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ocurrió un error al cargar la devolución: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                this.prog.Hide();
                this.prog.Dispose();
                this.prog = null;
            }
        }

        private void CargarDevolucionForm(DevolucionCompraDTO devolucion)
        {
            if (devolucion == null)
            {
                MessageBox.Show("No se pudo cargar la devolución.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            this.txtId.Text = devolucion.Id.ToString();
            this.txtMotivo.Text = devolucion.Motivo ?? string.Empty;
            this.cbxProveedor.SelectedValue = devolucion.IdProveedor;
            this.cbxTipoDevolucion.SelectedValue = devolucion.IdTipoDevolucion;
            this.cbxEstado.SelectedIndex = devolucion.Estado == 1 ? 0 : 1;
            this.ListaDetallesDevolucion = devolucion.Detalles ?? new List<DetalleDevolucionCompraDTO>();
            this.CargarTablaDetallesDevolucionCompra();
        }

        private async void btnSeleccionArticulos_Click(object sender, EventArgs e)
        {
            using var seleccionArticulo = new SeleccionArticulo(this.articuloService, esVenta: false)
            {
                StartPosition = FormStartPosition.CenterScreen
            };

            if (seleccionArticulo.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            this.Enabled = false;
            int agregados = 0;
            try
            {
                foreach (var articulo in seleccionArticulo.ArticulosSeleccionados)
                {
                    await this.AgregarDetalleInventario(
                        articulo,
                        articulo.Codigo ?? string.Empty,
                        articulo.NumeroLote ?? string.Empty,
                        articulo.Articulo?.Nombre ?? string.Empty,
                        articulo.CostoUnitario);
                    agregados++;
                }
            }
            catch (ApiException ex)
            {
                ApiErrorHandler.Mostrar(ex);
                MessageBox.Show($"Se incorporaron {agregados} artículos antes del error. Revise el detalle antes de continuar.",
                    "Selección incompleta", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"No se pudieron incorporar todos los artículos: {ex.Message}\nSe incorporaron {agregados} artículos antes del error. Revise el detalle antes de continuar.",
                    "Selección incompleta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                this.Enabled = true;
            }
        }
    }
}
