using FluentValidation.Results;
using System.ComponentModel;
using System.Globalization;
using TiendaLaLojanita.Models.DTO;
using TiendaLaLojanita.Models.Interfaces;
using TiendaLaLojanita.Services;
using TiendaLaLojanita.Utilidad;
using TiendaLaLojanita.Validaciones;

namespace TiendaLaLojanita.Views
{
    public partial class Registro_Ajustes_Inventario : Form
    {
        private sealed class ImpuestoAjusteMemoria
        {
            public int IdImpuesto { get; init; }
            public string Nombre { get; init; } = string.Empty;
            public int IdTipoCalculo { get; init; }
            public decimal Valor { get; init; }
            public TipoImpuestoDTO TipoImpuesto { get; init; } = null!;
        }

        private sealed class DetalleAjusteMemoria
        {
            public int IdArticulo { get; init; }
            public int IdLote { get; init; }
            public string Lote { get; init; } = string.Empty;
            public string Codigo { get; init; } = string.Empty;
            public string NombreArticulo { get; init; } = string.Empty;
            public decimal CostoUnitario { get; init; }
            public decimal Cantidad { get; set; }
            public DateOnly? FechaExpiracion { get; init; }
            public List<ImpuestoAjusteMemoria> Impuestos { get; init; } = new();
        }

        private List<TransaccionInventarioDTO> ListaTransacciones;
        public List<EstadosAjusteDTO> ListaEstadosAjuste;
        private readonly IInventarioService _inventarioService;
        private AjusteInventarioCrearDTO AjusteInventarioCrear;
        private List<ArticuloVentaDTO> ListaArticulosInventario;
        private readonly int IdUsuario;
        private readonly IArticuloService articuloService;
        private readonly List<DetalleAjusteMemoria> detallesAjuste;
        private int versionCarga;
        private bool ajusteCargadoDesdeBd;
        private bool guardandoAjuste;
        private readonly ListBox sugerenciasArticulos = new ListBox();
        private bool seleccionandoSugerencia;
        public Registro_Ajustes_Inventario(IInventarioService inventarioService, int IdUsuario, IArticuloService articuloService)
        {
            InitializeComponent();
            _inventarioService = inventarioService;
            this.IdUsuario = IdUsuario;
            this.articuloService = articuloService;
            ListaEstadosAjuste = new List<EstadosAjusteDTO>();
            ListaTransacciones = new List<TransaccionInventarioDTO>();
            this.ListaArticulosInventario = new List<ArticuloVentaDTO>();
            this.detallesAjuste = new List<DetalleAjusteMemoria>();
            this.dtpFinal.Value = DateTime.Now.AddDays(1);
            this.dtpInicio.ValueChanged += async (s, e) => await this.CargarAjustes();
            this.dtpFinal.ValueChanged += async (s, e) => await this.CargarAjustes();
            this.dgvAjustes.CellContentClick += async (s, e) => await this.AccionAjuste(e);
            this.btnBuscarArticulo.Click += async (s, e) => await this.AgregarArticuloDesdeBusqueda();
            this.dgvDetallesAjuste.CellContentClick += this.dgvDetallesAjuste_CellContentClick;
            this.dgvDetallesAjuste.CellEndEdit += this.dgvDetallesAjuste_CellEndEdit;
            this.btnCancelar.Click += btnCancelar_Click;

            ConfigurarSugerenciasArticulos();
        }

        private async Task<T> EjecutarConProgreso<T>(Func<Task<T>> peticion)
        {
            using var progreso = new ProgressBar();
            progreso.Show(this);
            try
            {
                return await peticion();
            }
            finally
            {
                progreso.Close();
            }
        }

        private void ConfigurarSugerenciasArticulos()
        {
            sugerenciasArticulos.Visible = false;
            sugerenciasArticulos.IntegralHeight = false;
            sugerenciasArticulos.TabStop = false;
            txtArticuloBusqueda.Parent.Controls.Add(sugerenciasArticulos);
            txtArticuloBusqueda.TextChanged += (sender, e) => ActualizarSugerenciasArticulos();
            txtArticuloBusqueda.Enter += (sender, e) => ActualizarSugerenciasArticulos();
            txtArticuloBusqueda.Leave += OcultarSugerenciasAlPerderFoco;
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

            var valores = ListaArticulosInventario
                .SelectMany(articulo => new[] { articulo.Nombre, articulo.Codigo, articulo.Lote })
                .Where(valor => !string.IsNullOrWhiteSpace(valor))
                .Distinct(StringComparer.OrdinalIgnoreCase);
            var coincidencias = BuscarArticulos.PorNombre(valores, txtArticuloBusqueda.Text, valor => valor);
            sugerenciasArticulos.BeginUpdate();
            try
            {
                sugerenciasArticulos.Items.Clear();
                sugerenciasArticulos.Items.AddRange(coincidencias.Cast<object>().ToArray());
                sugerenciasArticulos.SelectedIndex = -1;
                sugerenciasArticulos.SetBounds(
                    txtArticuloBusqueda.Left,
                    txtArticuloBusqueda.Bottom,
                    txtArticuloBusqueda.Width,
                    Math.Min(coincidencias.Count, 8) * sugerenciasArticulos.ItemHeight + 4);
                sugerenciasArticulos.Visible = txtArticuloBusqueda.Enabled && txtArticuloBusqueda.Focused && coincidencias.Count > 0;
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
                if (!IsDisposed && !txtArticuloBusqueda.Focused && !sugerenciasArticulos.Focused)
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
                txtArticuloBusqueda.Text = valor;
                txtArticuloBusqueda.SelectionStart = txtArticuloBusqueda.TextLength;
                sugerenciasArticulos.Visible = false;
                txtArticuloBusqueda.Focus();
            }
            finally
            {
                seleccionandoSugerencia = false;
            }
        }

        private async Task CargarAjustes()
        {
            if (dtpInicio.Value.Date > dtpFinal.Value.Date)
            {
                MessageBox.Show("La fecha inicial no puede ser mayor que la fecha final", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var version = ++versionCarga;
            try
            {
                var ajustes = await EjecutarConProgreso(() => _inventarioService.ListarAjusteInventarioFechas(DateOnly.FromDateTime(dtpInicio.Value), DateOnly.FromDateTime(dtpFinal.Value)));
                if (version != versionCarga)
                {
                    return;
                }

                ajustes ??= new List<AjusteInventarioDTO>();
                dgvAjustes.Rows.Clear();
                if (ajustes.Count == 0)
                {
                    MessageBox.Show("No se encontraron ajustes en el rango de fechas seleccionado", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                foreach (var ajuste in ajustes)
                {
                    dgvAjustes.Rows.Add(
                        ajuste.Id,
                        ajuste.IdTransaccion,
                        ajuste.transaccionInventarioDTO?.Nombre,
                        ajuste.UsuarioDTO != null ? $"{ajuste.UsuarioDTO.Nombres} {ajuste.UsuarioDTO.Apellidos}" : null,
                        ajuste.Motivo,
                        ajuste.FechaCreacion.ToString("dd/MM/yyyy"),
                        ajuste.IdEstado,
                        ajuste.EstadosAjusteDTO?.Nombre,
                        ajuste.FechaReversion?.ToString("dd/MM/yyyy"),
                        null,
                        null);
                }

                MessageBox.Show($"Se han cargado {ajustes.Count} ajustes", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (ApiException ex)
            {
                ApiErrorHandler.Mostrar(ex);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar los ajustes: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task AccionAjuste(DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
            {
                return;
            }

            if (dgvAjustes.Columns[e.ColumnIndex].Name != "Reversar")
            {
                return;
            }

            var idAjuste = Convert.ToInt32(dgvAjustes.Rows[e.RowIndex].Cells["IdAjsute"].Value);
            if (!ConfirmaAccion($"¿Desea reversar el ajuste con ID: {idAjuste}?"))
            {
                return;
            }

            dgvAjustes.Enabled = false;
            try
            {
                var reversado = await ReversarAjuste(idAjuste);
                if (!reversado)
                {
                    MessageBox.Show("No se pudo reversar el ajuste", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                await CargarAjustes();
            }
            catch (ApiException ex)
            {
                ApiErrorHandler.Mostrar(ex);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ocurrió un error al reversar el ajuste: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                dgvAjustes.Enabled = true;
            }
        }

        private async Task CargarAjusteCompleto(int idAjuste)
        {
            if (idAjuste <= 0)
            {
                return;
            }

            try
            {
                var ajuste = await EjecutarConProgreso(() => this._inventarioService.ListarAjusteInventarioCompleto(idAjuste));
                if (ajuste == null)
                {
                    MessageBox.Show("No se encontró el ajuste seleccionado", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                var articulosInventario = await EjecutarConProgreso(() => this._inventarioService.ListaArticulosInventario());
                var detallesCargados = new List<DetalleAjusteMemoria>();
                foreach (var detalle in ajuste.Detalles ?? new List<DetalleAjusteInventarioCompletoDTO>())
                {
                    var articulo = articulosInventario?.FirstOrDefault(item => item.IdLote == detalle.IdLote);
                    if (articulo == null)
                    {
                        throw new InvalidOperationException($"No se encontró información del lote {detalle.IdLote}.");
                    }

                    var detalleMemoria = new DetalleAjusteMemoria
                    {
                        IdArticulo = articulo.IdArticulo,
                        IdLote = articulo.IdLote,
                        Lote = articulo.NumeroLote ?? string.Empty,
                        Codigo = articulo.Codigo ?? string.Empty,
                        NombreArticulo = string.IsNullOrWhiteSpace(articulo.NombreArticulo)
                            ? articulo.NombreCompuesto
                            : articulo.NombreArticulo,
                        CostoUnitario = detalle.CostoUnitario,
                        Cantidad = detalle.Cantidad,
                        FechaExpiracion = articulo.FechaExpiracion,
                        Impuestos = await this.CargarImpuestosMemoria(articulo)
                    };

                    detallesCargados.Add(detalleMemoria);
                }

                this.LimpiarFormulario();
                this.txtIdAjuste.Text = ajuste.Id.ToString();
                this.txtMotivoAjuste.Text = ajuste.Motivo;
                this.dtpFechaCreacion.Value = ajuste.FechaCreacion;
                this.dtpFechaReversion.Value = ajuste.FechaReversion ?? DateTime.Now;
                this.cbxEstadoAjuste.SelectedValue = ajuste.IdEstado;
                this.cbxTransaccionAjuste.SelectedValue = ajuste.IdTransaccion;
                this.detallesAjuste.AddRange(detallesCargados);

                foreach (var detalle in detallesCargados)
                {
                    this.AgregarFila(detalle);
                }

                this.CalcularTotalesDesdeArticulo();
                this.ConfigurarModoConsulta(true);
            }
            catch (ApiException ex)
            {
                ApiErrorHandler.Mostrar(ex);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ocurrió un error al cargar el ajuste: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task CargarListas()
        {
            ListaEstadosAjuste = await EjecutarConProgreso(() => _inventarioService.ListaEstadosAjuste());
            ListaTransacciones = await EjecutarConProgreso(() => _inventarioService.ListaTransaccionesInventario());

            cbxEstadoAjuste.DataSource = ListaEstadosAjuste;
            cbxEstadoAjuste.DisplayMember = "Nombre";
            cbxEstadoAjuste.ValueMember = "Id";

            cbxTransaccionAjuste.DataSource = ListaTransacciones
                .Where(t => t.Nombre.Equals("Merma", StringComparison.OrdinalIgnoreCase)
                    || t.Nombre.Equals("Reversion Ajuste", StringComparison.OrdinalIgnoreCase)
                    || t.Nombre.Equals("Ajuste Entrada", StringComparison.OrdinalIgnoreCase)
                    || t.Nombre.Equals("Ajuste Salida", StringComparison.OrdinalIgnoreCase))
                .ToList();
            cbxTransaccionAjuste.DisplayMember = "Nombre";
            cbxTransaccionAjuste.ValueMember = "Id";
        }

        private async void btnGuardar_Click(object sender, EventArgs e)
        {
            if (this.guardandoAjuste)
            {
                return;
            }

            this.guardandoAjuste = true;
            this.btnGuardar.Enabled = false;
            try
            {
                await this.CrearAjuste();
            }
            finally
            {
                this.guardandoAjuste = false;
                if (!this.IsDisposed && !this.Disposing)
                {
                    this.btnGuardar.Enabled = !this.ajusteCargadoDesdeBd;
                }
            }
        }

        private async Task<int> CrearAjuste()
        {
            var resp = 0;
            if (this.ajusteCargadoDesdeBd)
            {
                return resp;
            }

            if (this.txtIdAjuste is null || this.txtIdAjuste.Text == "")
            {
                try
                {
                    var ajuste = this.CargarAjusteInventario();
                    if (ajuste == null)
                    {
                        return 0;
                    }

                    var confirmacion = MessageBox.Show(
                        this,
                        "Este ajuste afectará al inventario. ¿Está seguro de que desea continuar?",
                        "Confirmar ajuste de inventario",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning,
                        MessageBoxDefaultButton.Button2);
                    if (confirmacion != DialogResult.Yes)
                    {
                        return 0;
                    }

                    resp = await EjecutarConProgreso(() => this._inventarioService.CrearAjusteInventario(ajuste));
                    if (resp == 0)
                    {
                        MessageBox.Show("No se pudo crear el ajuste", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else
                    {
                        MessageBox.Show("Ajuste registrado correctamente.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.LimpiarFormulario();
                    }
                }
                catch (ApiException ex)
                {
                    ApiErrorHandler.Mostrar(ex);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ocurrió un error al crear el ajuste: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            return resp;
        }

        private AjusteInventarioCrearDTO? CargarAjusteInventario()
        {
            this.SincronizarDetallesDesdeGrilla();

            AjusteInventarioCrear = new AjusteInventarioCrearDTO();
            AjusteInventarioCrear.IdUsuarioCreador = this.IdUsuario;
            AjusteInventarioCrear.IdEstado = (int)this.cbxEstadoAjuste.SelectedValue;
            AjusteInventarioCrear.IdTransaccion = (int)this.cbxTransaccionAjuste.SelectedValue;
            AjusteInventarioCrear.Motivo = this.txtMotivoAjuste.Text.ToUpperInvariant();
            AjusteInventarioCrear.Detalles = this.detallesAjuste
                .Select(detalle => new DetalleAjusteInventarioCrearDTO
                {
                    IdLote = detalle.IdLote,
                    Cantidad = detalle.Cantidad,
                    CostoUnitario = detalle.CostoUnitario,
                    Estado = true
                })
                .ToList();

            var validator = new AjusteCrearValidator();
            ValidationResult result = validator.Validate(AjusteInventarioCrear);
            if (!result.IsValid)
            {
                RecorrerErrores(result);
                return null;
            }

            return AjusteInventarioCrear;
        }

        private void RecorrerErrores(ValidationResult result)
        {
            if (result.Errors.Count > 1)
            {
                MessageBox.Show("Error de Validación, hay campos obligatorios vacios!!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                foreach (var error in result.Errors)
                {
                    MessageBox.Show(error.ErrorMessage, $"Error de Validación, {error.PropertyName}", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private async Task<bool> ReversarAjuste(int IdAjuste)
        {
            if (IdAjuste == 0)
            {
                return false;
            }

            var resp = await EjecutarConProgreso(() => this._inventarioService.ReversarAjusteInventario(IdAjuste));
            return resp;
        }

        private bool ConfirmaAccion(string mensaje)
        {
            DialogResult respuesta = MessageBox.Show(
                mensaje,
                "Confirmar",
                MessageBoxButtons.OKCancel,
                MessageBoxIcon.Question);
            return respuesta == DialogResult.OK;
        }

        private void LimpiarFormulario()
        {
            this.txtIdAjuste.Text = "";
            this.txtMotivoAjuste.Text = "";
            this.cbxEstadoAjuste.SelectedIndex = 0;
            this.cbxTransaccionAjuste.SelectedIndex = 0;
            this.dgvDetallesAjuste.Rows.Clear();
            this.detallesAjuste.Clear();
            this.dgvImpuestos.Rows.Clear();
            this.txtTotales.Text = 0m.ToString("C2", CultureInfo.GetCultureInfo("en-US"));
            this.LimpiarBusquedaArticulo();
            this.ConfigurarModoConsulta(false);
        }

        private void ConfigurarModoConsulta(bool soloLectura)
        {
            this.ajusteCargadoDesdeBd = soloLectura;
            this.txtMotivoAjuste.ReadOnly = soloLectura;
            this.cbxEstadoAjuste.Enabled = !soloLectura;
            this.cbxTransaccionAjuste.Enabled = !soloLectura;
            this.dtpFechaCreacion.Enabled = !soloLectura;
            this.dtpFechaReversion.Enabled = !soloLectura;
            this.btnGuardar.Enabled = !soloLectura && !this.guardandoAjuste;
            this.dgvDetallesAjuste.ReadOnly = soloLectura;
            this.HabilitarBusqueda(!soloLectura);
        }

        private async void Registro_Ajustes_Inventario_Load(object sender, EventArgs e)
        {
            this.HabilitarBusqueda(false);

            try
            {
                await this.CargarListas();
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
                this.ListaArticulosInventario = await this.CargarListaArticulos();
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
            this.txtTotales.Text = 0m.ToString("C2", CultureInfo.GetCultureInfo("en-US"));
        }

        private async Task<List<ArticuloVentaDTO>> CargarListaArticulos()
        {
            var listaArticulos = await EjecutarConProgreso(() => this.articuloService.ListaDevolucionArticulos());
            if (listaArticulos is null || listaArticulos.Count == 0)
            {
                MessageBox.Show("No se encontraron artículos en el sistema", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                throw new Exception("No se encontraron artículos en el sistema");
            }

            return listaArticulos;
        }

        private void HabilitarBusqueda(bool habilitar)
        {
            this.txtArticuloBusqueda.Enabled = habilitar;
            this.btnBuscarArticulo.Enabled = habilitar;
            this.btnSeleccionArticulos.Enabled = habilitar;
            if (!habilitar)
            {
                sugerenciasArticulos.Visible = false;
            }
        }

        private async void txtArticuloBusqueda_KeyDown(object sender, KeyEventArgs e)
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

                if (!string.IsNullOrWhiteSpace(txtArticuloBusqueda.Text))
                {
                    await this.AgregarArticuloDesdeBusqueda();
                }
            }
        }

        private async Task AgregarArticuloDesdeBusqueda()
        {
            string consulta = this.txtArticuloBusqueda.Text.Trim();
            if (string.IsNullOrWhiteSpace(consulta))
            {
                MessageBox.Show("Ingrese un nombre, código, lote o ID de artículo.", "Dato requerido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var articulo = this.ListaArticulosInventario.FirstOrDefault(item =>
                string.Equals(item.Nombre, consulta, StringComparison.OrdinalIgnoreCase) ||
                string.Equals(item.Codigo, consulta, StringComparison.OrdinalIgnoreCase) ||
                string.Equals(item.Lote, consulta, StringComparison.OrdinalIgnoreCase));

            if (articulo == null && int.TryParse(consulta, out int idArticulo))
            {
                articulo = this.ListaArticulosInventario.FirstOrDefault(item => item.Id == idArticulo);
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
                var articuloInventarioList = await EjecutarConProgreso(() => this._inventarioService.ListaArticulosInventario(idArticulo: articuloBusqueda.Id));
                if (articuloInventarioList == null || articuloInventarioList.Count == 0)
                {
                    MessageBox.Show("El artículo no tiene inventario disponible.", "Artículo no disponible", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                ArticuloLoteInventarioDTO? articuloSeleccionado;
                if (articuloInventarioList.Count == 1)
                {
                    articuloSeleccionado = articuloInventarioList[0];
                }
                else
                {
                    using var selector = new ArticuloInventarioLote(articuloInventarioList);
                    selector.StartPosition = FormStartPosition.CenterParent;
                    if (selector.ShowDialog(this) != DialogResult.OK)
                    {
                        return;
                    }

                    articuloSeleccionado = selector.ArticuloSeleccionado;
                }

                if (articuloSeleccionado == null)
                {
                    return;
                }

                await this.AgregarDetalleSeleccionado(articuloSeleccionado);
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

        private async Task AgregarDetalleSeleccionado(ArticuloLoteInventarioDTO articuloSeleccionado)
        {
            var codigo = articuloSeleccionado.Codigo ?? string.Empty;
            var lote = articuloSeleccionado.NumeroLote ?? string.Empty;

            var existente = this.detallesAjuste.FirstOrDefault(detalle =>
                detalle.IdArticulo == articuloSeleccionado.IdArticulo &&
                detalle.IdLote == articuloSeleccionado.IdLote &&
                string.Equals(detalle.Codigo, codigo, StringComparison.OrdinalIgnoreCase));

            if (existente != null)
            {
                existente.Cantidad++;
                this.SincronizarFila(existente);
                this.CalcularTotalesDesdeArticulo();
                return;
            }

            var detalleNuevo = new DetalleAjusteMemoria
            {
                IdArticulo = articuloSeleccionado.IdArticulo,
                IdLote = articuloSeleccionado.IdLote,
                Lote = lote,
                Codigo = codigo,
                NombreArticulo = string.IsNullOrWhiteSpace(articuloSeleccionado.NombreArticulo)
                    ? articuloSeleccionado.NombreCompuesto
                    : articuloSeleccionado.NombreArticulo,
                CostoUnitario = articuloSeleccionado.PrecioCompra,
                Cantidad = 1,
                FechaExpiracion = articuloSeleccionado.FechaExpiracion,
                Impuestos = await this.CargarImpuestosMemoria(articuloSeleccionado)
            };

            this.detallesAjuste.Add(detalleNuevo);
            this.AgregarFila(detalleNuevo);
            this.CalcularTotalesDesdeArticulo();
        }

        private async Task<List<ImpuestoAjusteMemoria>> CargarImpuestosMemoria(ArticuloLoteInventarioDTO articuloSeleccionado)
        {
            var impuestosArticulo = await EjecutarConProgreso(() => this.articuloService.ListaImpuestosArticuloId(articuloSeleccionado.IdArticulo));
            var tiposPorId = (impuestosArticulo ?? new List<ImpuestoDTO>())
                .Where(item => item != null)
                .GroupBy(item => item.Id)
                .ToDictionary(grupo => grupo.Key, grupo => grupo.First().TipoImpuestoDTO);

            return (articuloSeleccionado.Impuestos ?? new List<DetalleImpuestoDTO>())
                .Select(item => new ImpuestoAjusteMemoria
                {
                    IdImpuesto = item.IdImpuesto,
                    Nombre = item.Nombre,
                    IdTipoCalculo = item.IdTipoCalculo,
                    Valor = item.Valor,
                    TipoImpuesto = this.ResolverTipoImpuesto(item, tiposPorId)
                })
                .ToList();
        }

        private TipoImpuestoDTO ResolverTipoImpuesto(DetalleImpuestoDTO impuesto, Dictionary<int, TipoImpuestoDTO> tiposPorId)
        {
            if (tiposPorId.TryGetValue(impuesto.IdImpuesto, out TipoImpuestoDTO? tipo) && tipo != null)
            {
                return tipo;
            }

            return new TipoImpuestoDTO
            {
                Id = impuesto.IdTipoCalculo,
                TipoCalculo = impuesto.IdTipoCalculo == 1 ? "PORCENTAJE" : "UNIDAD",
                Estado = true,
                EstadoVisual = true
            };
        }

        private void AgregarFila(DetalleAjusteMemoria detalle)
        {
            var valorCompra = this.CalcularValorCompra(detalle);
            this.dgvDetallesAjuste.Rows.Add(
                detalle.IdArticulo,
                detalle.Lote,
                detalle.Codigo,
                detalle.NombreArticulo,
                detalle.FechaExpiracion.HasValue ? detalle.FechaExpiracion.Value.ToString("dd/MM/yyyy") : "N/A",
                detalle.Cantidad,
                valorCompra,
                null);
        }

        private void SincronizarFila(DetalleAjusteMemoria detalle)
        {
            foreach (DataGridViewRow row in this.dgvDetallesAjuste.Rows)
            {
                if (row.IsNewRow)
                {
                    continue;
                }

                if (Convert.ToInt32(row.Cells["Id"].Value ?? 0) != detalle.IdArticulo)
                {
                    continue;
                }

                if (!string.Equals(row.Cells["Lote"].Value?.ToString(), detalle.Lote, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                if (!string.Equals(row.Cells["Codigo"].Value?.ToString(), detalle.Codigo, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                row.Cells["Cantidad"].Value = detalle.Cantidad;
                row.Cells["ValorCompra"].Value = this.CalcularValorCompra(detalle);
                return;
            }
        }

        private decimal CalcularValorCompra(DetalleAjusteMemoria detalle)
        {
            return detalle.CostoUnitario * detalle.Cantidad;
        }

        private void ActualizarValoresCompraEnGrilla()
        {
            foreach (DataGridViewRow row in this.dgvDetallesAjuste.Rows)
            {
                if (row.IsNewRow ||
                    !int.TryParse(row.Cells["Id"].Value?.ToString(), out int idArticulo))
                {
                    continue;
                }

                string lote = row.Cells["Lote"].Value?.ToString() ?? string.Empty;
                string codigo = row.Cells["Codigo"].Value?.ToString() ?? string.Empty;

                var detalle = this.detallesAjuste.FirstOrDefault(item =>
                    item.IdArticulo == idArticulo &&
                    string.Equals(item.Lote, lote, StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(item.Codigo, codigo, StringComparison.OrdinalIgnoreCase));

                if (detalle != null)
                {
                    row.Cells["ValorCompra"].Value = this.CalcularValorCompra(detalle);
                }
            }
        }

        private void SincronizarDetallesDesdeGrilla()
        {
            foreach (DataGridViewRow row in this.dgvDetallesAjuste.Rows)
            {
                if (row.IsNewRow ||
                    !int.TryParse(row.Cells["Id"].Value?.ToString(), out int idArticulo) ||
                    !int.TryParse(row.Cells["Cantidad"].Value?.ToString(), out int cantidad))
                {
                    continue;
                }

                string lote = row.Cells["Lote"].Value?.ToString() ?? string.Empty;
                string codigo = row.Cells["Codigo"].Value?.ToString() ?? string.Empty;

                var detalle = this.detallesAjuste.FirstOrDefault(item =>
                    item.IdArticulo == idArticulo &&
                    string.Equals(item.Lote, lote, StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(item.Codigo, codigo, StringComparison.OrdinalIgnoreCase));

                if (detalle != null && cantidad >= 0)
                {
                    detalle.Cantidad = cantidad;
                }
            }
        }

        private void CalcularTotalesDesdeArticulo()
        {
            this.SincronizarDetallesDesdeGrilla();
            this.ActualizarValoresCompraEnGrilla();
            decimal subtotal = 0m;
            var impuestos = new Dictionary<(int Id, string Nombre), decimal>();

            foreach (var detalle in this.detallesAjuste)
            {
                subtotal += detalle.CostoUnitario * detalle.Cantidad;

                foreach (var impuesto in detalle.Impuestos ?? new List<ImpuestoAjusteMemoria>())
                {
                    decimal valorImpuesto = CalcularImpuestos.Calcular(
                        impuesto.TipoImpuesto,
                        detalle.CostoUnitario,
                        detalle.Cantidad,
                        impuesto.Valor);

                    var clave = (impuesto.IdImpuesto, impuesto.Nombre ?? string.Empty);
                    impuestos[clave] = impuestos.TryGetValue(clave, out decimal acumulado)
                        ? acumulado + valorImpuesto
                        : valorImpuesto;
                }
            }

            this.dgvImpuestos.Rows.Clear();
            foreach (var impuesto in impuestos)
            {
                this.dgvImpuestos.Rows.Add(impuesto.Key.Nombre, impuesto.Value.ToString("N2", CultureInfo.InvariantCulture));
            }

            decimal totalGeneral = subtotal + impuestos.Values.Sum();
            this.txtTotales.Text = totalGeneral.ToString("C2", CultureInfo.GetCultureInfo("en-US"));
        }

        private void LimpiarBusquedaArticulo()
        {
            this.txtArticuloBusqueda.Clear();
            this.txtArticuloBusqueda.Focus();
        }

        private void dgvDetallesAjuste_CellContentClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
            {
                return;
            }

            if (this.dgvDetallesAjuste.Columns[e.ColumnIndex].Name != "Quitar")
            {
                return;
            }

            if (!int.TryParse(this.dgvDetallesAjuste.Rows[e.RowIndex].Cells["Id"].Value?.ToString(), out int idArticulo))
            {
                return;
            }

            string lote = this.dgvDetallesAjuste.Rows[e.RowIndex].Cells["Lote"].Value?.ToString() ?? string.Empty;
            string codigo = this.dgvDetallesAjuste.Rows[e.RowIndex].Cells["Codigo"].Value?.ToString() ?? string.Empty;

            var detalle = this.detallesAjuste.FirstOrDefault(item =>
                item.IdArticulo == idArticulo &&
                string.Equals(item.Lote, lote, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(item.Codigo, codigo, StringComparison.OrdinalIgnoreCase));

            if (detalle == null)
            {
                return;
            }

            this.detallesAjuste.Remove(detalle);
            this.dgvDetallesAjuste.Rows.RemoveAt(e.RowIndex);
            this.CalcularTotalesDesdeArticulo();
        }

        private void dgvDetallesAjuste_CellEndEdit(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
            {
                return;
            }

            if (this.dgvDetallesAjuste.Columns[e.ColumnIndex].Name != "Cantidad")
            {
                return;
            }

            var row = this.dgvDetallesAjuste.Rows[e.RowIndex];
            if (!int.TryParse(row.Cells["Cantidad"].Value?.ToString(), out int cantidad) || cantidad < 1)
            {
                row.Cells["Cantidad"].Value = 1;
            }

            this.CalcularTotalesDesdeArticulo();
        }

        private void btnCancelar_Click(object? sender, EventArgs e)
        {
            this.Close();
        }

        private async void dgvAjustes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 ||
                this.dgvAjustes.Columns[e.ColumnIndex].Name != "Ver")
            {
                return;
            }

            if (!int.TryParse(this.dgvAjustes.Rows[e.RowIndex].Cells["IdAjsute"].Value?.ToString(), out int idAjuste))
            {
                return;
            }

            await this.CargarAjusteCompleto(idAjuste);
        }

        private async void btnBuscar_Click(object sender, EventArgs e)
        {
            await this.CargarAjustes();
        }

        private async void btnRecargarArticulos_Click(object sender, EventArgs e)
        {
            var resp = ConfirmaAccion("Se recargarán los artículos, desea continuar?");

            if (resp != true)
            {
                return;
            }

            this.UseWaitCursor = true;
            try
            {
                this.ListaArticulosInventario = await this.CargarListaArticulos();
            }
            catch (ApiException ex)
            {
                this.ListaArticulosInventario = new List<ArticuloVentaDTO>();
                ApiErrorHandler.Mostrar(ex);
            }
            catch (Exception ex)
            {
                this.ListaArticulosInventario = new List<ArticuloVentaDTO>();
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

        private async void btnSeleccionArticulos_Click(object sender, EventArgs e)
        {
            using var selector = new SeleccionArticulo(this.articuloService, esVenta: false)
            {
                StartPosition = FormStartPosition.CenterParent
            };

            if (selector.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            this.Enabled = false;
            int agregados = 0;
            try
            {
                foreach (var seleccionado in selector.ArticulosSeleccionados)
                {
                    var inventario = await EjecutarConProgreso(() => this._inventarioService.ListaArticulosInventario(idArticulo: seleccionado.IdArticulo));
                    var coincidencias = (inventario ?? new List<ArticuloLoteInventarioDTO>())
                        .Where(articulo =>
                            articulo.IdArticulo == seleccionado.IdArticulo &&
                            string.Equals(articulo.NumeroLote ?? string.Empty, seleccionado.NumeroLote ?? string.Empty, StringComparison.OrdinalIgnoreCase) &&
                            string.Equals(articulo.Codigo ?? string.Empty, seleccionado.Codigo ?? string.Empty, StringComparison.OrdinalIgnoreCase))
                        .ToList();

                    if (coincidencias.Count != 1 || coincidencias[0].IdLote <= 0)
                    {
                        throw new InvalidOperationException(
                            $"No se pudo identificar un único lote válido para el artículo {seleccionado.IdArticulo}, lote '{seleccionado.NumeroLote}' y código '{seleccionado.Codigo}'.");
                    }

                    await this.AgregarDetalleSeleccionado(coincidencias[0]);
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

        private void btnCancelar_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnLimpiarFormulario_Click(object sender, EventArgs e)
        {
            this.LimpiarFormulario();
        }
    }
}
