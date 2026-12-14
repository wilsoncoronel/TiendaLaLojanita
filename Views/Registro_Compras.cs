using FluentValidation;
using FluentValidation.Results;
using iText.Kernel.Geom;
using iText.Kernel.Pdf;
using iText.Layout.Element;
using iText.Layout.Properties;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using TiendaLaLojanita.Mapeos;
using TiendaLaLojanita.Models.DTO;
using TiendaLaLojanita.Models.Interfaces;
using TiendaLaLojanita.Utilidad;
using TiendaLaLojanita.Validaciones;
using iText.Kernel.Geom;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;
using System.Reflection.Metadata;

namespace TiendaLaLojanita.Views
{
    public partial class Registro_Compras : Form, ISesionReceptor
    {
        private sealed record SugerenciaArticulo(ArticuloCompraDTO Articulo, string Texto);

        private readonly IProveedorService proveedorService;
        private readonly IArticuloService articuloService;
        private readonly ICompraService compraService;
        private readonly IInventarioService inventarioService;
        private readonly ICreditoProveedorService creditoProveedorService;
        private readonly IImpuestoService impuestoService;
        private DateTimePicker dateTimePicker;
        private List<ArticuloCompraDTO> listaArticulos;
        private List<ArticuloDTO> listaArticulosDetalle;
        private List<ArticuloInventarioDTO> listaArticulosInventario;
        private int contador = 0;
        private int contadorIdTemporal = 0;
        private decimal imp = 0;
        private int cant = 1;
        private int IdProveedor = 0;
        private List<EstadoCompraDTO> ListaEstados;
        private Dictionary<int, List<ImpuestoCalculadoDTO>> listaImpuestos;
        private List<TransaccionInventarioDTO> ListaTransacciones;
        private decimal TotalGeneral = 0m;
        private List<ArticuloCompraDTO> listaTemp;
        private List<ImpuestoFinalDTO> listaImpuestosFinales = new List<ImpuestoFinalDTO>();
        private List<TipoImpuestoDTO> ListaTipoImpuestoDTO;
        private List<DetalleImpuestoCreacionDTO> listaDetalleImpuestos;
        private List<CreditoProveedorListaDTO> listaCreditosProveedor = new();
        private int? idCreditoSeleccionado;
        private decimal valorCreditoSeleccionado;
        private bool cargandoProveedor;
        private bool mostrandoCreditosProveedor;
        private readonly ListBox sugerenciasArticulos = new ListBox();
        private bool seleccionandoSugerencia;

        private ProgressBar prog;
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public SesionDTO Sesion { get; set; }
        public Registro_Compras(IProveedorService proveedorService, IArticuloService articuloService, ICompraService compraService,
            IInventarioService inventarioService, ICreditoProveedorService creditoProveedorService, IImpuestoService impuestoService)
        {
            InitializeComponent();
            this.proveedorService = proveedorService;
            this.articuloService = articuloService;
            this.compraService = compraService;
            this.inventarioService = inventarioService;
            this.creditoProveedorService = creditoProveedorService;
            this.impuestoService = impuestoService;
            this.listaArticulos = new List<ArticuloCompraDTO>();
            this.listaArticulosDetalle = new List<ArticuloDTO>();
            this.listaArticulosInventario = new List<ArticuloInventarioDTO>();
            this.ListaTransacciones = new List<TransaccionInventarioDTO>();
            this.listaDetalleImpuestos = new List<DetalleImpuestoCreacionDTO>();
            this.ListaTipoImpuestoDTO = new List<TipoImpuestoDTO>();
            listaImpuestos = new Dictionary<int, List<ImpuestoCalculadoDTO>>();
            ConfigurarSugerenciasArticulos();
            this.dtpFechaFinal.Value = DateTime.Now.AddDays(1);
        }

        // KeyPress handler para la columna Lote: solo letras A-Z y dígitos 0-9. Convierte letras a mayúsculas al teclear.
        private void textBox_KeyPressLote(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar))
            {
                e.Handled = false;
                return;
            }

            if (char.IsLetter(e.KeyChar))
            {
                e.KeyChar = char.ToUpperInvariant(e.KeyChar);
                e.Handled = false;
                return;
            }

            if (char.IsDigit(e.KeyChar))
            {
                e.Handled = false;
                return;
            }

            // Bloquear cualquier otro carácter (espacios, signos, acentos, etc.)
            e.Handled = true;
        }

        // Leave handler para forzar mayúsculas en texto pegado
        private void TextBox_Leave_ToUpper(object? sender, EventArgs e)
        {
            if (sender is TextBox txt && txt.Text != null)
            {
                txt.Text = txt.Text.ToUpperInvariant();
            }
        }

        private async void CargarDatosInciales()
        {
            this.ListaEstados = await this.compraService.ListarEstadosCompra();
            this.ListaTransacciones = await this.inventarioService.ListaTransaccionesInventario();
            this.ListaTipoImpuestoDTO = await this.impuestoService.ListarTipoImpuestos();
            this.CargarCombos();
        }
        private void CargarCombos()
        {
            this.cbxEstadoCompra.DataSource = this.ListaEstados;
            this.cbxEstadoCompra.DisplayMember = "Nombre";
            this.cbxEstadoCompra.ValueMember = "Id";
        }

        private async void Registro_Compras_Load(object sender, EventArgs e)
        {
            this.lblUsuario.Text = $"Usuario: {Sesion?.Usuario}";
            this.lblFechaIngreso.Text = $"Fecha Ingreso: {DateTime.Now.ToString("g")}";
            this.listaArticulos = await this.CargarListaArticulos();
            await this.CargarDatosBusquedaArticulos();
            this.CargarDatosInciales();
            ActualizarSugerenciasArticulos();
        }

        private async void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                var resp = 0;
                var respEditar = false;
                if (this.txtIdCompra is null || this.txtIdCompra.Text == "")
                {
                    resp = await this.CrearCompra();
                    if (resp <= 0)
                    {
                        MessageBox.Show("No se pudo crear la compra", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    int idCompra = resp;
                    this.LimpiarFormulario();
                    bool imprimir = this.ConfirmaAccion($"Compra creada con exito con el ID: {idCompra}, desea imprimir la compra?");
                    if (imprimir)
                    {
                        var compra = await this.compraService.ObtenerCompra(idCompra);
                        this.ImprimirCompra(compra);
                    }
                }
                else
                {
                    respEditar = await this.EditarCompra();
                    if (respEditar == false) MessageBox.Show("No se pudo editar la compra", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    else MessageBox.Show($"Compra editada con exito!!", "Exito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                this.LimpiarValores();
            }
            catch (ApiException ex)
            {
                ApiErrorHandler.Mostrar(ex);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Ocurrió un error inesperado al guardar la compra.\n\n{ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void SeleccionarNotaCredito()
        {
            if (this.mostrandoCreditosProveedor)
            {
                return;
            }

            if (this.IdProveedor <= 0)
            {
                MessageBox.Show("Debe seleccionar un proveedor antes de consultar sus créditos.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (this.listaCreditosProveedor.Count == 0)
            {
                MessageBox.Show("El proveedor seleccionado no tiene notas de crédito disponibles.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            this.mostrandoCreditosProveedor = true;
            try
            {
                using var ventanaNotasCredito = new NotasCredito(this.listaCreditosProveedor);
                if (ventanaNotasCredito.ShowDialog(this) == DialogResult.OK &&
                    ventanaNotasCredito.NotaSeleccionada is CreditoProveedorListaDTO notaSeleccionada)
                {
                    if (!TieneTotalCompraCalculado())
                    {
                        MessageBox.Show(
                            "No se puede aplicar el crédito porque la compra no tiene detalles o todavía no tiene un total calculado.",
                            "Información",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                        return;
                    }

                    // Validar que el crédito no haya sido seleccionado previamente
                    if (this.ValidarCreditoDuplicado(notaSeleccionada.Id))
                    {
                        MessageBox.Show(
                            $"La nota de crédito con ID {notaSeleccionada.Id} ya ha sido seleccionada. No puede aplicar la misma nota de crédito dos veces.",
                            "Nota ya aplicada",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        return;
                    }

                    this.idCreditoSeleccionado = notaSeleccionada.Id;
                    this.valorCreditoSeleccionado = notaSeleccionada.ValorDisponible;
                    this.CalcularTotales();
                }
            }
            finally
            {
                this.mostrandoCreditosProveedor = false;
            }
        }

        private bool TieneTotalCompraCalculado()
        {
            bool tieneDetalles = this.dgvDetalleCompra.Rows
                .Cast<DataGridViewRow>()
                .Any(row => !row.IsNewRow);

            return tieneDetalles && this.TotalGeneral > 0m;
        }

        private bool ValidarCreditoDuplicado(int idCreditoNuevo)
        {
            return this.idCreditoSeleccionado.HasValue && this.idCreditoSeleccionado.Value == idCreditoNuevo;
        }

        private async Task<bool> EditarCompra()
        {
            try
            {
                bool resp = false;
                CompraEditarDTO compraEditarDTO = new CompraEditarDTO();
                compraEditarDTO.Id = Convert.ToInt32(this.txtIdCompra.Text);
                compraEditarDTO.IdProveedor = this.IdProveedor; // Reemplazar con el ID real del proveedor
                compraEditarDTO.Documento = this.txtDocumento.Text;
                compraEditarDTO.FechaCompra = this.dtpCompra.Value;
                compraEditarDTO.IdEstado = Convert.ToInt32(this.cbxEstadoCompra.SelectedValue); // Estado "Pendiente" por defecto
                compraEditarDTO.EstadoVisual = true; // Estado visual "Activo" por defecto
                compraEditarDTO.IdUsuarioCreador = this.Sesion.Id; // Reemplazar con el ID real del usuario creador
                compraEditarDTO.DetalleComprasEditarDto = new List<DetalleCompraEditarDTO>();
                compraEditarDTO.IdTransaccion = this.ListaTransacciones.FirstOrDefault(t => t.Nombre.ToUpper() == "COMPRA").Id; ;
                foreach (DataGridViewRow row in dgvDetalleCompra.Rows)
                {
                    if (row.IsNewRow) continue; // Saltar la fila nueva
                    DetalleCompraEditarDTO detalle = new DetalleCompraEditarDTO
                    {
                        Id = Convert.ToInt32(row.Cells["Id"].Value),
                        NumeroLote = row.Cells["Lote"].Value?.ToString(),
                        Codigo = row.Cells["Codigo"].Value?.ToString(),
                        ArticuloId = Convert.ToInt32(row.Cells["IdArticulo"].Value),
                        Cantidad = Convert.ToDecimal(row.Cells["Cantidad"].Value),
                        ValorCompra = Convert.ToDecimal(row.Cells["ValorCompra"].Value),
                        ValorVenta = Convert.ToDecimal(row.Cells["ValorVenta"].Value),
                        Impuestos = ObtenerImpuestosParaArticulo(Convert.ToInt32(row.Cells["IdArticulo"].Value)),
                        ValorTotal = Convert.ToDecimal(row.Cells["ValorTotal"].Value),
                        Descripcion = row.Cells["Descripcion"].Value?.ToString(),
                        FechaCaducidad = row.Cells["FechaExpiracion"].Value != null
                            ? DateOnly.FromDateTime(Convert.ToDateTime(row.Cells["FechaExpiracion"].Value))
                            : null
                    };
                    compraEditarDTO.DetalleComprasEditarDto.Add(detalle);
                }
                var validator = new CompraEdicionValidator();
                ValidationResult result = validator.Validate(compraEditarDTO);
                if (!result.IsValid)
                {
                    string errores = string.Join("\n", result.Errors.Select(e => e.ErrorMessage));
                    MessageBox.Show($"Errores de validación:\n{errores}", "Error de Validación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    resp = await this.compraService.EditarCompra(compraEditarDTO);
                    return resp;
                }
                return resp;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private List<DetalleImpuestoCreacionDTO> ObtenerImpuestosParaArticulo(int idArticulo)
        {
            if (this.listaDetalleImpuestos == null)
            {
                return new List<DetalleImpuestoCreacionDTO>();
            }
            return this.listaDetalleImpuestos
                .Where(impuesto => impuesto.IdArticulo == idArticulo)
                .ToList();
        }


        private async Task<int> CrearCompra()
        {
            int idCompra = 0;
            CompraCreacionDTO compraCreacionDTO = new CompraCreacionDTO();
            compraCreacionDTO.IdProveedor = this.IdProveedor; // Reemplazar con el ID real del proveedor
            if (txtDocumento.Text == "")
            {
                var resp = ConfirmaAccion("El campo Documento esta vacio, si no ingresa el documento el sistema generara uno automáticamente, desea continuar?");
                if (!resp)
                {
                    return 0;
                }

                compraCreacionDTO.Documento = "";
            }
            else
            {
                compraCreacionDTO.Documento = this.txtDocumento.Text;
            }
            compraCreacionDTO.FechaCompra = this.dtpCompra.Value;
            compraCreacionDTO.IdEstado = Convert.ToInt32(this.cbxEstadoCompra.SelectedValue); // Estado "Pendiente" por defecto
            compraCreacionDTO.EstadoVisual = true; // Estado visual "Activo" por defecto
            compraCreacionDTO.IdUsuarioCreador = this.Sesion.Id; // Reemplazar con el ID real del usuario creador
            compraCreacionDTO.IdCredito = this.idCreditoSeleccionado;
            compraCreacionDTO.DetalleComprasCreacionDto = new List<DetalleCompraCreacionDTO>();
            var transaccionCompra = this.ListaTransacciones.FirstOrDefault(t =>
                string.Equals(t.Nombre, "COMPRA", StringComparison.OrdinalIgnoreCase));
            if (transaccionCompra is null)
            {
                MessageBox.Show(
                    "No se encontró configurada la transacción de compra.",
                    "Configuración incompleta",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return 0;
            }

            compraCreacionDTO.IdTransaccion = transaccionCompra.Id;
            foreach (DataGridViewRow row in dgvDetalleCompra.Rows)
            {
                if (row.IsNewRow) continue; // Saltar la fila nueva
                DetalleCompraCreacionDTO detalle = new DetalleCompraCreacionDTO
                {
                    NumeroLote = row.Cells["Lote"].Value?.ToString(),
                    Codigo = row.Cells["Codigo"].Value?.ToString(),
                    IdArticulo = Convert.ToInt32(row.Cells["IdArticulo"].Value),
                    Cantidad = Convert.ToDecimal(row.Cells["Cantidad"].Value),
                    ValorCompra = Convert.ToDecimal(row.Cells["ValorCompra"].Value),
                    ValorVenta = Convert.ToDecimal(row.Cells["ValorVenta"].Value),
                    Impuestos = ObtenerImpuestosParaArticulo(Convert.ToInt32(row.Cells["IdArticulo"].Value)),
                    ValorTotal = Convert.ToDecimal(row.Cells["ValorTotal"].Value),
                    Descripcion = row.Cells["Descripcion"].Value?.ToString(),
                    FechaExpiracion = row.Cells["FechaExpiracion"].Value != null ? DateOnly.FromDateTime(Convert.ToDateTime(row.Cells["FechaExpiracion"].Value)) : null
                };
                compraCreacionDTO.DetalleComprasCreacionDto.Add(detalle);
            }
            var validator = new CompraValidator();
            ValidationResult result = validator.Validate(compraCreacionDTO);

            if (!result.IsValid)
            {
                string errores = string.Join("\n", result.Errors.Select(e => e.ErrorMessage));
                MessageBox.Show($"Errores de validación:\n{errores}", "Error de Validación", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                idCompra = await this.compraService.RegistrarCompra(compraCreacionDTO);
                return idCompra;
            }
            return idCompra;
        }

        private async void btbBuscarProveedor_Click(object sender, EventArgs e)
        {
            await this.CargarProveedor(this.txtIdentificacionProveedor.Text);
        }
        private async Task<List<ArticuloCompraDTO>> CargarListaArticulos()
        {
            List<ArticuloCompraDTO> listaArticulos = new List<ArticuloCompraDTO>();
            listaArticulos = await this.articuloService.ListaCompraArticulos();
            if (listaArticulos is null || listaArticulos.Count == 0)
            {
                MessageBox.Show("No se encontraron artículos en el sistema", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return listaArticulos;
        }

        private async Task CargarListaArticulosInventario()
        {
            try
            {
                this.listaArticulosInventario =
                    await this.articuloService.ListarTodosArticulos(esVenta: false)
                    ?? new List<ArticuloInventarioDTO>();
            }
            catch (ApiException ex)
            {
                this.listaArticulosInventario.Clear();
                ApiErrorHandler.Mostrar(ex);
            }
            catch (Exception ex)
            {
                this.listaArticulosInventario.Clear();
                MessageBox.Show(
                    $"No se pudieron cargar los datos de lotes para la búsqueda avanzada.\n\n{ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async Task CargarDatosBusquedaArticulos()
        {
            await this.CargarListaArticulosInventario();

            try
            {
                this.listaArticulosDetalle = await this.articuloService.ListaArticulos(
                    new DateOnly(1753, 1, 1),
                    DateOnly.MaxValue)
                    ?? new List<ArticuloDTO>();
            }
            catch (ApiException ex)
            {
                this.listaArticulosDetalle.Clear();
                ApiErrorHandler.Mostrar(ex);
            }
            catch (Exception ex)
            {
                this.listaArticulosDetalle.Clear();
                MessageBox.Show(
                    $"No se pudieron cargar las marcas y unidades para la búsqueda avanzada.\n\n{ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        private async Task CargarProveedor(string identificacion)
        {
            if (this.cargandoProveedor)
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(identificacion))
            {
                this.IdProveedor = 0;
                this.LimpiarCreditosProveedor();
                MessageBox.Show(
                    "Debe ingresar una identificación válida.",
                    "Dato requerido",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            this.cargandoProveedor = true;

            prog = new ProgressBar();

            try
            {
                prog.Show();
                ProveedorDTO proveedor =
                    await proveedorService.ObtenerProveedorCI(
                        identificacion.Trim(),
                        false);

                if (proveedor is null)
                {
                    this.IdProveedor = 0;
                    this.LimpiarCreditosProveedor();
                    MessageBox.Show(
                        "No se encontró ningún proveedor con la identificación ingresada.",
                        "Proveedor no encontrado",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }

                this.LimpiarCreditosProveedor();
                IdProveedor = proveedor.Id;
                txtRazonSocial.Text =
                    proveedor.RazonSocial ?? string.Empty;
                txtTelefono.Text =
                    proveedor.Telefono ?? string.Empty;
                txtDireccion.Text =
                    $"{proveedor.DireccionDto?.Descripcion ?? string.Empty} " +
                    $"{proveedor.DireccionDto?.Ciudad?.Nombre ?? string.Empty}"
                    .Trim();

                this.listaCreditosProveedor = await this.creditoProveedorService.ListarCreditosProveedor(proveedor.Id)
                    ?? new List<CreditoProveedorListaDTO>();
                var listaFiltrada = this.listaCreditosProveedor.Where(cre => cre.Estado).ToList();
                if (listaFiltrada.Count > 0)
                {
                    MessageBox.Show(
                        "El proveedor tiene notas de crédito disponibles.",
                        "Información",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            catch (ApiException ex)
            {
                ApiErrorHandler.Mostrar(ex);
                txtIdentificacionProveedor.Clear();
                this.LimpiarCreditosProveedor();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Ocurrió un error inesperado al buscar el proveedor.\n\n{ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                txtIdentificacionProveedor.Clear();
                this.LimpiarCreditosProveedor();
            }
            finally
            {
                prog?.Hide();
                prog?.Dispose();
                prog = null;
                this.cargandoProveedor = false;
            }
        }

        private void ConfigurarSugerenciasArticulos()
        {
            sugerenciasArticulos.Visible = false;
            sugerenciasArticulos.IntegralHeight = false;
            sugerenciasArticulos.TabStop = false;
            sugerenciasArticulos.DisplayMember = nameof(SugerenciaArticulo.Texto);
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

            var coincidencias = ObtenerSugerenciasArticulos(txtArticuloBusqueda.Text);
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
                sugerenciasArticulos.Visible = txtArticuloBusqueda.Focused && coincidencias.Count > 0;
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

        private List<SugerenciaArticulo> ObtenerSugerenciasArticulos(string consulta)
        {
            var articulosPorNombre = BuscarArticulos.PorCampos(
                this.listaArticulos,
                consulta,
                articulo => new[] { articulo.Nombre, articulo.Id.ToString(CultureInfo.InvariantCulture) });
            var articulosPorInventario = BuscarArticulos.PorCampos(
                this.listaArticulosInventario,
                consulta,
                ObtenerCamposBusquedaInventario);
            var articulosPorDetalle = BuscarArticulos.PorCampos(
                this.listaArticulosDetalle,
                consulta,
                ObtenerCamposBusquedaArticulo);

            var idsCoincidentes = new HashSet<int>(articulosPorNombre.Select(articulo => articulo.Id));
            foreach (var articuloInventario in articulosPorInventario)
            {
                idsCoincidentes.Add(articuloInventario.IdArticulo);
            }
            foreach (var articuloDetalle in articulosPorDetalle)
            {
                idsCoincidentes.Add(articuloDetalle.Id);
            }

            return this.listaArticulos
                .Where(articulo => idsCoincidentes.Contains(articulo.Id))
                .GroupBy(articulo => articulo.Id)
                .Select(grupo =>
                {
                    var articulo = grupo.First();
                    var inventario = articulosPorInventario.FirstOrDefault(
                        item => item.IdArticulo == articulo.Id)
                        ?? this.listaArticulosInventario.FirstOrDefault(
                            item => item.IdArticulo == articulo.Id);
                    var detalle = articulosPorDetalle.FirstOrDefault(
                        item => item.Id == articulo.Id);

                    return new SugerenciaArticulo(
                        articulo,
                        CrearTextoSugerencia(articulo, detalle, inventario));
                })
                .ToList();
        }

        private static IEnumerable<string?> ObtenerCamposBusquedaArticulo(ArticuloDTO articulo)
        {
            string? unidadNombre = articulo.UnidadMedidaDto?.Nombre;
            string? unidadValor = articulo.UnidadValor?.ToString(CultureInfo.CurrentCulture);
            return new[]
            {
                articulo.Nombre,
                articulo.MarcaDTO?.Nombre,
                unidadNombre,
                unidadValor,
                string.IsNullOrWhiteSpace(unidadNombre) || string.IsNullOrWhiteSpace(unidadValor)
                    ? null
                    : $"{unidadValor} {unidadNombre}"
            };
        }

        private static IEnumerable<string?> ObtenerCamposBusquedaInventario(ArticuloInventarioDTO articulo)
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

        private static string CrearTextoSugerencia(
            ArticuloCompraDTO articulo,
            ArticuloDTO? detalle,
            ArticuloInventarioDTO? inventario)
        {
            var partes = new List<string> { articulo.Nombre };
            string? marca = detalle?.MarcaDTO?.Nombre ?? inventario?.Articulo?.MarcaDTO?.Nombre;
            string? unidadNombre = detalle?.UnidadMedidaDto?.Nombre ?? inventario?.Articulo?.UnidadMedidaDto?.Nombre;
            string? unidadValor =
                detalle?.UnidadValor?.ToString(CultureInfo.CurrentCulture) ??
                inventario?.Articulo?.UnidadValor?.ToString(CultureInfo.CurrentCulture);

            if (!string.IsNullOrWhiteSpace(marca))
            {
                partes.Add(marca);
            }

            string unidad = $"{unidadValor} {unidadNombre}".Trim();
            if (!string.IsNullOrWhiteSpace(unidad))
            {
                partes.Add(unidad);
            }

            if (!string.IsNullOrWhiteSpace(inventario?.Codigo))
            {
                partes.Add($"Código: {inventario.Codigo}");
            }

            if (!string.IsNullOrWhiteSpace(inventario?.NumeroLote))
            {
                partes.Add($"Lote: {inventario.NumeroLote}");
            }

            if (inventario?.FechaExpiracion is DateOnly fechaExpiracion)
            {
                partes.Add($"Caducidad: {fechaExpiracion.ToString("dd/MM/yyyy", CultureInfo.CurrentCulture)}");
            }

            return string.Join(" | ", partes);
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
            if (sugerenciasArticulos.SelectedItem is not SugerenciaArticulo sugerencia)
            {
                return;
            }

            seleccionandoSugerencia = true;
            try
            {
                txtArticuloBusqueda.Text = sugerencia.Articulo.Nombre;
                txtArticuloBusqueda.SelectionStart = txtArticuloBusqueda.TextLength;
                sugerenciasArticulos.Visible = false;
                txtArticuloBusqueda.Focus();
            }
            finally
            {
                seleccionandoSugerencia = false;
            }
        }


        private async void BusquedaArticulo()
        {
            // Usar Trim() en la entrada para ignorar espacios en blanco al inicio/final
            string query = this.txtArticuloBusqueda?.Text?.Trim() ?? string.Empty;
            ArticuloCompraDTO? articuloActual = this.listaArticulos.FirstOrDefault(
                articulo =>
                    string.Equals(articulo.Nombre, query, StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(articulo.Id.ToString(CultureInfo.InvariantCulture), query, StringComparison.Ordinal));

            if (articuloActual is null)
            {
                var coincidencias = ObtenerSugerenciasArticulos(query)
                    .Select(sugerencia => sugerencia.Articulo)
                    .GroupBy(articulo => articulo.Id)
                    .Select(grupo => grupo.First())
                    .ToList();

                if (coincidencias.Count == 1)
                {
                    articuloActual = coincidencias[0];
                }
                else if (coincidencias.Count > 1)
                {
                    ActualizarSugerenciasArticulos();
                    MessageBox.Show(
                        "Se encontraron varios artículos. Seleccione el artículo correcto en la lista de sugerencias.",
                        "Búsqueda ambigua",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    txtArticuloBusqueda.Focus();
                    ActualizarSugerenciasArticulos();
                    return;
                }
            }

            if (articuloActual == null)
            {
                MessageBox.Show("No se encontró ningún artículo con los datos ingresados.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            // Finalmente, intentar buscar por nombre (comparación exacta, insensible a mayúsculas)
            var articuloCompra = await this.articuloService.ObtenerArticuloId(articuloActual.Id);
            if (articuloCompra is null || articuloCompra.Id == 0)
            {
                MessageBox.Show("No se encontró ningun artículo con el nombre o id ingresado!!!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.txtArticuloBusqueda.Text = "";
            }
            else
            {
                bool resp = this.ComprobarArticuloDgv(articuloCompra);
                if (resp)
                {
                    foreach (DataGridViewRow row in dgvDetalleCompra.Rows)
                    {
                        if (row.Cells["IdArticulo"].Value != null && Convert.ToInt32(row.Cells["IdArticulo"].Value) == articuloActual.Id)
                        {
                            row.Cells["Cantidad"].Value = Convert.ToDecimal(row.Cells["Cantidad"].Value) + 1;
                            this.ActualizarCantidad(articuloActual.Id, Convert.ToDecimal(row.Cells["Cantidad"].Value), Convert.ToDecimal(row.Cells["ValorCompra"].Value));
                            this.RecalcularImpuestosDetalle(articuloCompra);
                            this.CalcularTotales();
                        }
                    }
                    this.LimpiarValores();
                }
                else
                {
                    this.CargarListaImpuestosDetalles(articuloCompra);
                    this.CargarDataGrid(articuloCompra);
                    this.LimpiarValores();
                }
            }
        }

        private void RecalcularImpuestosDetalle(ArticuloDTO articuloCompra)
        {
            this.listaDetalleImpuestos.RemoveAll(imp => imp.IdArticulo == articuloCompra.Id);
            this.CargarListaImpuestosDetalles(articuloCompra);
        }

        private void CargarListaImpuestosDetalles(ArticuloDTO articuloCompra)
        {

            this.listaDetalleImpuestos.AddRange(
                articuloCompra.ArticulosImpuestosDTO
                    .Where(imp => !this.listaDetalleImpuestos.Any(x =>
                        x.IdArticulo == articuloCompra.Id &&
                        x.Nombre == imp.ImpuestoDTO.Nombre))
                    .Select(imp => new DetalleImpuestoCreacionDTO
                    {
                        IdArticulo = articuloCompra.Id,
                        IdImpuesto = imp.ImpuestoDTO.Id,
                        Nombre = imp.ImpuestoDTO.Nombre,
                        IdTipoCalculo = imp.ImpuestoDTO.IdTipoCalculo,
                        Valor = imp.ImpuestoDTO.Valor,
                    })
            );
        }

        private void ActualizarCantidad(int idArticulo, decimal cantidad, decimal valorCompra)
        {
            if (!this.listaImpuestos.TryGetValue(idArticulo, out var impuestos))
            {
                return;
            }

            foreach (var impuesto in impuestos)
            {
                impuesto.Cantidad = cantidad;
                impuesto.ValorCompra = valorCompra;

                impuesto.ValorImpuesto = CalcularImpuestos.Calcular(
                    impuesto.IdTipoCalculo,
                    valorCompra,
                    cantidad,
                    impuesto.ValorConfigurado,
                    this.ListaTipoImpuestoDTO);
            }
        }
        private void CargarDataGrid(ArticuloDTO articuloActual)
        {
            foreach (var imp in articuloActual.ArticulosImpuestosDTO)
            {
                var impuesto = new ImpuestoCalculadoDTO
                {
                    IdArticulo = articuloActual.Id,
                    IdImpuesto = imp.ImpuestoDTO.Id,
                    NombreImpuesto = imp.ImpuestoDTO.Nombre,
                    IdTipoCalculo = imp.ImpuestoDTO.IdTipoCalculo,
                    ValorCompra = articuloActual.ValorCompra,
                    ValorVenta = articuloActual.ValorVenta,
                    ValorConfigurado = imp.ImpuestoDTO.Valor,
                    Cantidad = cant
                };

                impuesto.ValorImpuesto = CalcularImpuestos.Calcular(
                    impuesto.IdTipoCalculo,
                    impuesto.ValorCompra,
                    impuesto.Cantidad,
                    impuesto.ValorConfigurado,
                    this.ListaTipoImpuestoDTO);

                if (!listaImpuestos.TryGetValue(articuloActual.Id, out var articuloImpuestos))
                {
                    articuloImpuestos = new List<ImpuestoCalculadoDTO>();
                    listaImpuestos[articuloActual.Id] = articuloImpuestos;
                }
                articuloImpuestos.Add(impuesto);
            }
            int index = this.dgvDetalleCompra.Rows.Add(new object[] {
                this.SiguienteIdDetalleTemporal(),
                0,
                articuloActual.Id,
                "",
                "",
                articuloActual.Nombre,
                articuloActual.Descripcion,
                cant,
                articuloActual.ValorCompra,
                articuloActual.ValorVenta,
                0,
                articuloActual.Perecible == true ? Convert.ToString(DateTime.Now) : null
            });

            DataGridViewRow fila = this.dgvDetalleCompra.Rows[index];
            fila.Tag = articuloActual;
            fila.Cells["FechaExpiracion"].ReadOnly = articuloActual.Perecible != true;
            decimal valorImpuesto = 0;
            fila.Cells[9].Value = valorImpuesto;
            fila.Cells[10].Value = articuloActual.ValorCompra * cant + valorImpuesto;
            this.CalcularTotales();
        }

        private int SiguienteIdDetalleTemporal()
        {
            return string.IsNullOrWhiteSpace(this.txtIdCompra.Text)
                ? ++this.contador
                : --this.contadorIdTemporal;
        }

        private void LimpiarValores()
        {
            this.imp = 0;
            this.txtArticuloBusqueda.Text = "";
        }

        private void CalcularTotales()
        {
            decimal totImpuestosLocal = 0m;
            decimal totalValorCompraLocal = 0m;

            // Limpiar información anterior
            this.dgvTotales.Rows.Clear();
            this.listaImpuestosFinales.Clear();

            // ==========================================================
            // 1. RECORRER LOS ARTÍCULOS
            // ==========================================================

            foreach (DataGridViewRow fila in this.dgvDetalleCompra.Rows)
            {
                if (fila.IsNewRow)
                {
                    continue;
                }

                decimal cantidadFila = Convert.ToDecimal(fila.Cells["Cantidad"].Value);
                decimal valorCompraFila = Convert.ToDecimal(fila.Cells["ValorCompra"].Value);

                totalValorCompraLocal += valorCompraFila * cantidadFila;
            }

            foreach (var item in this.listaImpuestos)
            {
                int idArticulo = item.Key;

                List<ImpuestoCalculadoDTO> impuestos = item.Value;

                if (impuestos == null || impuestos.Count == 0)
                {
                    continue;
                }

                foreach (var impuesto in impuestos)
                {
                    impuesto.ValorImpuesto = CalcularImpuestos.Calcular(
                        impuesto.IdTipoCalculo,
                        impuesto.ValorCompra,
                        impuesto.Cantidad,
                        impuesto.ValorConfigurado,
                        this.ListaTipoImpuestoDTO);
                }

                // ======================================================
                // 3. AGRUPAR LOS IMPUESTOS DEL ARTÍCULO
                // ======================================================

                var gruposImpuestos = impuestos
                    .GroupBy(x => new
                    {
                        x.IdImpuesto,
                        x.NombreImpuesto
                    });

                foreach (var grupo in gruposImpuestos)
                {
                    // ==================================================
                    // 4. CALCULAR EL IMPUESTO DEL ARTÍCULO
                    // ==================================================

                    decimal impuestoTotal = grupo.Sum(x => x.ValorImpuesto);

                    // ==================================================
                    // 5. GUARDAR EL IMPUESTO FINAL
                    // ==================================================

                    this.listaImpuestosFinales.Add(
                        new ImpuestoFinalDTO
                        {
                            IdArticulo = idArticulo,

                            IdImpuesto = grupo.Key.IdImpuesto,

                            NombreImpuesto = grupo.Key.NombreImpuesto,

                            ValorImpuestoTotal = impuestoTotal
                        });

                    // Acumulado general de impuestos
                    totImpuestosLocal += impuestoTotal;
                }
            }

            // ==========================================================
            // 6. AGRUPAR LOS IMPUESTOS PARA MOSTRAR EL RESUMEN
            // ==========================================================

            var resumenImpuestos = this.listaImpuestosFinales
                .GroupBy(x => new
                {
                    x.IdImpuesto,
                    x.NombreImpuesto
                })
                .Select(grupo => new
                {
                    IdImpuesto = grupo.Key.IdImpuesto,

                    NombreImpuesto = grupo.Key.NombreImpuesto,

                    ValorImpuestoTotal =
                        grupo.Sum(x => x.ValorImpuestoTotal)
                })
                .ToList();

            // ==========================================================
            // 7. MOSTRAR LOS IMPUESTOS EN EL DATAGRID
            // ==========================================================

            foreach (var impuesto in resumenImpuestos)
            {
                this.dgvTotales.Rows.Add(
                    new object[]
                    {
                impuesto.NombreImpuesto,
                impuesto.ValorImpuestoTotal
                    });
            }

            // ==========================================================
            // 8. CALCULAR TOTAL GENERAL
            // ==========================================================

            decimal totalGeneralLocal =
                totalValorCompraLocal +
                totImpuestosLocal;

            totalGeneralLocal = Math.Max(0m, totalGeneralLocal - this.valorCreditoSeleccionado);

            // ==========================================================
            // 9. MOSTRAR TOTAL
            // ==========================================================

            this.lblTotal.Text =
                totalGeneralLocal.ToString(
                    "C2",
                    new CultureInfo("en-US"));

            // ==========================================================
            // 10. SINCRONIZAR PROPIEDAD
            // ==========================================================

            this.TotalGeneral = totalGeneralLocal;
        }
        private void EliminarImpuestoPorId(int id)
        {
            this.listaImpuestos.Remove(id);

        }
        private bool ComprobarArticuloDgv(ArticuloDTO articuloInventario)
        {
            foreach (DataGridViewRow row in dgvDetalleCompra.Rows)
            {
                if (row.Cells["IdArticulo"].Value != null && Convert.ToInt32(row.Cells["IdArticulo"].Value) == articuloInventario.Id)
                {
                    return true;
                    break;
                }
            }
            return false;
        }
        private void textBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Obtenemos el separador decimal del sistema
            TextBox txt = sender as TextBox;

            // Si el usuario escribe punto, lo convertimos en coma
            if (e.KeyChar == '.')
            {
                e.KeyChar = ',';
            }

            // Permitimos números
            if (char.IsDigit(e.KeyChar))
            {
                e.Handled = false;
            }
            // Permitimos una sola coma
            else if (e.KeyChar == ',' && !txt.Text.Contains(","))
            {
                e.Handled = false;
            }
            // Permitimos borrar
            else if (e.KeyChar == (char)Keys.Back)
            {
                e.Handled = false;
            }
            else
            {
                e.Handled = true;
            }
        }

        private void textBox_KeyPressPunto(object sender, KeyPressEventArgs e)
        {
            // Permitimos dígitos, y la tecla de retroceso (para borrar)
            TextBox txt = sender as TextBox;
            if (e.KeyChar == '.')
            {
                e.KeyChar = ',';
            }
            // Permitir números
            if (char.IsDigit(e.KeyChar))
            {
                e.Handled = false;
            }
            // Permitir Backspace
            else if (e.KeyChar == (char)Keys.Back)
            {
                e.Handled = false;
            }
            // Permitir una sola coma
            else if (e.KeyChar == ',' && !txt.Text.Contains(","))
            {
                e.Handled = false;
            }
            else
            {
                e.Handled = true;
            }
        }

        private async void txtIdentificacionProveedor_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter)
                return;

            e.SuppressKeyPress = true;
            e.Handled = true;

            await CargarProveedor(txtIdentificacionProveedor.Text.Trim());
        }

        private void txtArticuloBusqueda_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true; // Evita el sonido "ding"
                if (!string.IsNullOrWhiteSpace(txtArticuloBusqueda.Text))
                {
                    this.BusquedaArticulo();
                }
            }
        }


        /*------------------------------------------------------Compras creadas--------------------------------------------------*/
        private async void btnBuscarCompra_Click(object sender, EventArgs e)
        {
            prog = new ProgressBar();
            prog.Show();
            await this.listarComprasCreadas();
            prog.Hide();
            List<CompraMinDTO> listaCompras = await this.listarComprasCreadas();
            this.CargarTablaComprasCreadas(listaCompras);
        }

        private async void CargarTablaComprasCreadas(List<CompraMinDTO> listaCompras)
        {
            this.dgvCompras.Rows.Clear();
            foreach (var compra in listaCompras)
            {
                int index = this.dgvCompras.Rows.Add(new object[]
                {
                    compra.Id,
                    compra.FechaCompra.ToString("dd/MM/yyyy"),
                    compra.ProveedorMinDto.Id,
                    compra.ProveedorMinDto.RazonSocial,
                    compra.EstadoCompra.Id,
                    compra.EstadoCompra.Nombre,
                    compra.Documento,
                    compra.UsuarioCreadorMinDTO.Id,
                    compra.UsuarioCreadorMinDTO.Nombres,
                });
            }
        }
        private async Task<List<CompraMinDTO>> listarComprasCreadas()
        {
            DateOnly fechaIni = DateOnly.FromDateTime(this.dtpFechaInicial.Value);
            DateOnly fechaFin = DateOnly.FromDateTime(this.dtpFechaFinal.Value);

            List<CompraMinDTO> listaCompras = await this.compraService.ListarCompras(fechaIni, fechaFin);

            return listaCompras;
        }

        private async void dgvCompras_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            if (!int.TryParse(
                this.dgvCompras.Rows[e.RowIndex]
                    .Cells["IdComp"]
                    .Value?.ToString(),
                out int id))
            {
                MessageBox.Show(
                    "No se pudo obtener el identificador de la compra.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            try
            {
                string columna = this.dgvCompras.Columns[e.ColumnIndex].Name;

                switch (columna)
                {
                    case "Editar":

                        this.listaImpuestos.Clear();
                        this.lblTotal.Text = "0,00";
                        this.listaDetalleImpuestos.Clear();
                        this.listaImpuestosFinales.Clear();

                        this.dgvDetalleCompra.Rows.Clear();
                        this.dgvTotales.Rows.Clear();

                        await this.ObtenerCompra(id);

                        break;

                    case "Reversar":

                        if (!this.ConfirmaAccion(
                            $"¿Está seguro de que desea reversar la compra con ID: {id}?"))
                        {
                            return;
                        }

                        this.prog = new ProgressBar();
                        this.prog.Show();

                        try
                        {
                            bool resp = await this.compraService.ReversarCompra(id);

                            if (resp)
                            {
                                MessageBox.Show(
                                    "La compra fue reversada correctamente.",
                                    "Operación exitosa",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Information);
                            }
                        }
                        finally
                        {
                            this.prog?.Hide();
                            this.prog?.Dispose();
                            this.prog = null;
                        }

                        break;

                    case "Imprimir":

                        this.ObtenerCompraimpresion(id);
                        break;
                }
            }
            catch (ApiException ex)
            {
                ApiErrorHandler.Mostrar(ex);
            }
        }

        private async Task ObtenerCompraimpresion(int idCompra)
        {
            this.prog = new ProgressBar();
            try
            {
                this.prog.Show();
                var compra = await this.compraService.ObtenerCompra(idCompra);

                if (compra != null)
                {
                    this.ImprimirCompra(compra);
                }
            }
            finally
            {
                if (this.prog != null)
                {
                    this.prog.Hide();
                    this.prog.Dispose();
                    this.prog = null;
                }
            }
        }
        private List<ImpuestoFinalDTO> CalcularImpuestosParaImpresion(DetalleCompraDTO detalle)
        {
            return (detalle.Impuestos ?? new List<DetalleImpuestoCreacionDTO>())
                .Select(impuesto => new ImpuestoFinalDTO
                {
                    IdArticulo = detalle.ArticuloDTO.Id,
                    IdImpuesto = impuesto.IdImpuesto,
                    NombreImpuesto = impuesto.Nombre,
                    ValorImpuestoTotal = CalcularImpuestos.Calcular(
                        impuesto.IdTipoCalculo,
                        detalle.ValorCompra,
                        detalle.Cantidad,
                        impuesto.Valor,
                        this.ListaTipoImpuestoDTO)
                })
                .ToList();
        }

        private List<ImpuestoFinalDTO> ObtenerResumenImpuestosParaImpresion(CompraDTO compra)
        {
            return (compra.DetalleCompras ?? new List<DetalleCompraDTO>())
                .SelectMany(CalcularImpuestosParaImpresion)
                .GroupBy(impuesto => new
                {
                    impuesto.IdImpuesto,
                    impuesto.NombreImpuesto
                })
                .Select(grupo => new ImpuestoFinalDTO
                {
                    IdImpuesto = grupo.Key.IdImpuesto,
                    NombreImpuesto = grupo.Key.NombreImpuesto,
                    ValorImpuestoTotal = grupo.Sum(impuesto => impuesto.ValorImpuestoTotal)
                })
                .ToList();
        }

        private void ImprimirCompra(CompraDTO compraActual)
        {
            SaveFileDialog guardar = new SaveFileDialog();
            guardar.FileName = $"Compra_{compraActual.Id}_{compraActual.ProveedorDto.RazonSocial}_{DateTime.Now.ToString("yyyyMMdd_HHmmss")}.pdf";

            // El recurso reporte_compra está guardado como byte[] en Resources -> convertir a string usando UTF8


            if (guardar.ShowDialog() == DialogResult.OK)
            {
                using (FileStream stream = new FileStream(guardar.FileName, FileMode.Create))
                {

                    using (PdfWriter writer = new PdfWriter(stream))
                    using (PdfDocument pdf = new PdfDocument(writer))
                    using (iText.Layout.Document doc = new iText.Layout.Document(pdf, PageSize.A4))
                    {
                        // Ajustar márgenes si se desea ocupar todo el ancho de la hoja
                        doc.SetMargins(10f, 10f, 10f, 10f);
                        //Encabezado
                        doc.Add(new Paragraph("______________________________________FACTURA______________________________________"))
                            .SetTextAlignment(TextAlignment.CENTER)
                            .SetFontSize(12);
                        // Encabezado: Datos tienda (izquierda) y Datos SRI (derecha) en el mismo nivel
                        // Crear la tabla del encabezado con anchos relativos usando CreatePercentArray
                        Table headerTable = new Table(UnitValue.CreatePercentArray(new float[] { 50f, 50f }))
                            .SetWidth(UnitValue.CreatePercentValue(100));

                        Cell leftCell = new Cell();
                        leftCell.Add(new Paragraph("Tabacundo barrio 18 de Septiembre").SetFontSize(12));
                        leftCell.Add(new Paragraph("Pedro Moncayo - Ecuador").SetFontSize(12));
                        leftCell.Add(new Paragraph($"Fecha: {DateTime.Now.ToString("dd/MM/yyyy")}"));
                        leftCell.SetBorder(iText.Layout.Borders.Border.NO_BORDER);
                        leftCell.SetTextAlignment(TextAlignment.LEFT);

                        Cell rightCell = new Cell();
                        rightCell.Add(new Paragraph($"Compra: {compraActual.Id}").SetFontSize(12));
                        rightCell.Add(new Paragraph($"RUC/CI: 1700000000000").SetFontSize(12));
                        rightCell.SetBorder(iText.Layout.Borders.Border.NO_BORDER);
                        rightCell.SetTextAlignment(TextAlignment.RIGHT);

                        headerTable.AddCell(leftCell);
                        headerTable.AddCell(rightCell);

                        doc.Add(headerTable);

                        //Datos CLiente
                        doc.Add(new Paragraph($"--------------------------------------------------------------------------------------------------------------------")).SetTextAlignment(TextAlignment.LEFT);
                        doc.Add(new Paragraph($"Cliente: {compraActual.ProveedorDto.RazonSocial}")).SetTextAlignment(TextAlignment.LEFT);
                        doc.Add(new Paragraph($"Direccion: {compraActual.ProveedorDto.DireccionDto.Descripcion}"));
                        doc.Add(new Paragraph($"Telefono: {compraActual.ProveedorDto.Telefono}"));
                        doc.Add(new Paragraph("\n"));

                        //Tabla de productos
                        // Definir anchos relativos por columna usando constructor con percent array
                        // Evitar el uso de SetWidths (crea problemas en algunas versiones), usar el constructor y establecer el ancho total
                        Table tabla = new Table(UnitValue.CreatePercentArray(new float[] { 10f, 50f, 10f, 15f, 15f }))
                            .SetWidth(UnitValue.CreatePercentValue(100));
                        // Mantener centrada si aplica visualmente (aunque al 100% ocupará todo el ancho disponible)
                        tabla.SetHorizontalAlignment(iText.Layout.Properties.HorizontalAlignment.CENTER);
                        tabla.AddHeaderCell("Nro.");
                        tabla.AddHeaderCell("Producto");
                        tabla.AddHeaderCell("Cantidad");
                        tabla.AddHeaderCell("Precio Unitario");
                        tabla.AddHeaderCell("Total");
                        decimal subtotalCompra = 0m;
                        int contador = 1;
                        foreach (var detalle in compraActual.DetalleCompras ?? new List<DetalleCompraDTO>())
                        {
                            decimal subtotalDetalle = detalle.Cantidad * detalle.ValorCompra;
                            subtotalCompra += subtotalDetalle;
                            tabla.AddCell(Convert.ToString(contador));
                            tabla.AddCell(detalle.ArticuloDTO.Nombre);
                            tabla.AddCell(detalle.Cantidad.ToString());
                            tabla.AddCell(detalle.ValorCompra.ToString("C"));
                            tabla.AddCell(subtotalDetalle.ToString("C"));
                            contador++;
                        }

                        doc.Add(tabla);
                        doc.Add(new Paragraph("\n"));

                        var resumenImpuestos = this.ObtenerResumenImpuestosParaImpresion(compraActual);
                        decimal totalImpuestos = resumenImpuestos.Sum(impuesto => impuesto.ValorImpuestoTotal);
                        decimal totalCompra = subtotalCompra + totalImpuestos;

                        // Crear tabla de totales (dos columnas) y alinearla a la derecha
                        Table totalsTable = new Table(UnitValue.CreatePercentArray(new float[] { 70f, 30f }))
                            .SetWidth(UnitValue.CreatePercentValue(40));
                        totalsTable.SetHorizontalAlignment(iText.Layout.Properties.HorizontalAlignment.RIGHT);

                        totalsTable.AddCell(new Cell().Add(new Paragraph("Subtotal")).SetBorder(iText.Layout.Borders.Border.NO_BORDER));
                        totalsTable.AddCell(new Cell().Add(new Paragraph(subtotalCompra.ToString("C"))).SetBorder(iText.Layout.Borders.Border.NO_BORDER).SetTextAlignment(TextAlignment.RIGHT));

                        foreach (var impuesto in resumenImpuestos)
                        {
                            totalsTable.AddCell(new Cell()
                                .Add(new Paragraph(impuesto.NombreImpuesto))
                                .SetBorder(iText.Layout.Borders.Border.NO_BORDER));
                            totalsTable.AddCell(new Cell()
                                .Add(new Paragraph(impuesto.ValorImpuestoTotal.ToString("C")))
                                .SetBorder(iText.Layout.Borders.Border.NO_BORDER)
                                .SetTextAlignment(TextAlignment.RIGHT));
                        }

                        totalsTable.AddCell(new Cell().Add(new Paragraph("Total")).SetBorder(iText.Layout.Borders.Border.NO_BORDER));
                        totalsTable.AddCell(new Cell().Add(new Paragraph(totalCompra.ToString("C"))).SetBorder(iText.Layout.Borders.Border.NO_BORDER).SetTextAlignment(TextAlignment.RIGHT));

                        // Filas por cada impuesto agrupado
                        doc.Add(totalsTable);

                    }
                }
            }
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
        private async Task ObtenerCompra(int idCompra)
        {
            this.prog = new ProgressBar();
            this.prog.Show();
            var compra = await this.compraService.ObtenerCompra(idCompra);
            this.IdProveedor = compra.IdProveedor;
            this.txtIdentificacionProveedor.Text = compra.ProveedorDto.Identificacion;
            this.txtIdCompra.Text = Convert.ToString(compra.Id);
            this.txtRazonSocial.Text = compra.ProveedorDto.RazonSocial;
            this.txtTelefono.Text = compra.ProveedorDto.Telefono;
            this.txtDireccion.Text = $"{compra.ProveedorDto.DireccionDto.Descripcion} {compra.ProveedorDto.DireccionDto.Ciudad.Nombre}";
            this.txtDocumento.Text = compra.Documento;
            this.dtpCompra.Value = compra.FechaCompra;
            this.cbxEstadoCompra.SelectedValue = compra.IdEstado;
            this.dgvDetalleCompra.Rows.Clear();
            this.contadorIdTemporal = 0;
            //ArticuloDTO articuloActual = new ArticuloDTO();
            foreach (var detalle in compra.DetalleCompras)
            {
                int index = this.dgvDetalleCompra.Rows.Add(new object[] {
                    detalle.Id,
                    detalle.IdCompra,
                    detalle.ArticuloDTO.Id,
                    detalle.Codigo?? "",
                    detalle.Lote?? "",
                    detalle.ArticuloDTO.Nombre,
                    detalle.Descripcion,
                    detalle.Cantidad,
                    detalle.ValorCompra,
                    detalle.ValorVenta,
                    detalle.ValorTotal,
                    detalle.FechaCaducidad?.ToString("dd/MM/yyyy") ?? ""
                });

                foreach (var impuesto in detalle.Impuestos)
                {
                    var existe = this.listaDetalleImpuestos
                     .Any(imp =>
                         imp.IdArticulo == impuesto.IdArticulo &&
                         imp.Nombre == impuesto.Nombre);
                    if (!existe)
                    {
                        this.listaDetalleImpuestos.Add(
                        new DetalleImpuestoCreacionDTO
                        {
                            IdArticulo = detalle.ArticuloDTO.Id,
                            IdImpuesto = impuesto.IdImpuesto,
                            Nombre = impuesto.Nombre,
                            IdTipoCalculo = impuesto.IdTipoCalculo,
                            Valor = impuesto.Valor
                        });
                    }

                }
                this.CargarListaImpuestos(detalle);
            }
            this.CalcularTotales();

            this.prog.Hide();
            MessageBox.Show(
            $"Compra cargada correctamente!!",
            "Info",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);

        }
        private void CargarListaImpuestos(DetalleCompraDTO detalle)
        {
            int idArticulo = detalle.ArticuloDTO.Id;

            var impuestos = detalle.Impuestos.Select(imp => new ImpuestoCalculadoDTO
            {
                IdArticulo = idArticulo,
                IdImpuesto = imp.IdImpuesto,
                NombreImpuesto = imp.Nombre,
                IdTipoCalculo = imp.IdTipoCalculo,
                ValorCompra = detalle.ValorCompra,
                ValorVenta = detalle.ValorVenta,
                ValorConfigurado = imp.Valor,
                Cantidad = detalle.Cantidad
            }).ToList();

            foreach (var impuesto in impuestos)
            {
                impuesto.ValorImpuesto = CalcularImpuestos.Calcular(
                    impuesto.IdTipoCalculo,
                    impuesto.ValorCompra,
                    impuesto.Cantidad,
                    impuesto.ValorConfigurado,
                    this.ListaTipoImpuestoDTO);
            }

            if (this.listaImpuestos.TryGetValue(idArticulo, out var impuestosExistentes))
            {
                impuestosExistentes.AddRange(impuestos);
            }
            else
            {
                this.listaImpuestos[idArticulo] = impuestos;
            }
        }

        private void btnBuscar_Click_1(object sender, EventArgs e)
        {
            this.BusquedaArticulo();
        }

        private void dgvDetalleCompra_CellValueChanged_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || dgvDetalleCompra.Rows[e.RowIndex].IsNewRow)
            {
                return;
            }

            decimal cantida;
            decimal valorCompra;
            if (dgvDetalleCompra.Columns[e.ColumnIndex].Name == "Cantidad" || dgvDetalleCompra.Columns[e.ColumnIndex].Name == "ValorCompra")
            {
                DataGridViewRow fila = dgvDetalleCompra.Rows[e.RowIndex];
                if (decimal.TryParse(fila.Cells["Cantidad"].Value?.ToString(), out cantida) && decimal.TryParse(fila.Cells["ValorCompra"].Value?.ToString(), out valorCompra))
                {
                    int idArticulo = Convert.ToInt32(fila.Cells["IdArticulo"].Value);
                    this.ActualizarCantidad(idArticulo, cantida, valorCompra);
                    fila.Cells["ValorTotal"].Value = cantida * valorCompra;
                    this.CalcularTotales();
                }
            }
            this.imp = 0;
        }

        private void dgvDetalleCompra_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0 || e.ColumnIndex < 0)
                {
                    return;
                }
                if (dgvDetalleCompra.Columns[e.ColumnIndex].Name == "FechaExpiracion")
                {
                    if (dgvDetalleCompra.Rows[e.RowIndex].Tag is not ArticuloDTO articulo || articulo.Perecible != true)
                    {
                        return;
                    }

                    dateTimePicker = new DateTimePicker();

                    dgvDetalleCompra.Controls.Add(dateTimePicker);

                    dateTimePicker.Format = DateTimePickerFormat.Short;

                    System.Drawing.Rectangle rectangle =
                        dgvDetalleCompra.GetCellDisplayRectangle(
                            e.ColumnIndex,
                            e.RowIndex,
                            true);

                    dateTimePicker.Size =
                        new Size(
                            rectangle.Width,
                            rectangle.Height);

                    dateTimePicker.Location =
                        new System.Drawing.Point(
                            rectangle.X,
                            rectangle.Y);

                    dateTimePicker.CloseUp +=
                        new EventHandler(dateTimePicker_CloseUp);

                    dateTimePicker.TextChanged +=
                        new EventHandler(dateTimePicker_OnTextChange);

                    dateTimePicker.Visible = true;

                    return;
                }

                if (dgvDetalleCompra.Columns[e.ColumnIndex].Name == "Eliminar")
                {
                    int idArticulo = Convert.ToInt32(
                        dgvDetalleCompra
                            .Rows[e.RowIndex]
                            .Cells["IdArticulo"].Value);

                    EliminarArticuloCompra(
                        idArticulo,
                        e.RowIndex);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
            $"No se pudo realizar la operación.\n\n{ex.Message}",
            "Error",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error);
            }
        }
        private void EliminarArticuloCompra(
            int idArticulo,
            int rowIndex)
        {
            if (!this.listaImpuestos.ContainsKey(idArticulo))
            {
                MessageBox.Show(
                    "No se encontró la información del artículo.",
                    "Información",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }
            this.listaImpuestos.Remove(idArticulo);
            this.dgvDetalleCompra.Rows.RemoveAt(rowIndex);
            this.CalcularTotales();
        }
        private void dateTimePicker_OnTextChange(object? sender, EventArgs e)
        {
            dgvDetalleCompra.CurrentCell.Value = dateTimePicker.Text.ToString();
        }

        private void dateTimePicker_CloseUp(object? sender, EventArgs e)
        {
            dateTimePicker.Visible = false;
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Tab && txtArticuloBusqueda.Focused && dgvDetalleCompra.CanFocus)
            {
                var fila = dgvDetalleCompra.Rows.Cast<DataGridViewRow>()
                    .FirstOrDefault(row => row.Visible && !row.IsNewRow);
                var celda = fila?.Cells.Cast<DataGridViewCell>()
                    .Where(cell => cell.Visible && !cell.ReadOnly && cell is DataGridViewTextBoxCell)
                    .OrderBy(cell => cell.OwningColumn.DisplayIndex)
                    .FirstOrDefault();

                if (celda != null)
                {
                    sugerenciasArticulos.Visible = false;
                    dgvDetalleCompra.CurrentCell = celda;
                    dgvDetalleCompra.Focus();
                    dgvDetalleCompra.BeginEdit(true);
                    return true;
                }
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void txtArticuloBusqueda_KeyDown_1(object sender, KeyEventArgs e)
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
                e.SuppressKeyPress = true; // Evita el sonido "ding"
                if (sugerenciasArticulos.Visible && sugerenciasArticulos.SelectedIndex >= 0)
                {
                    SeleccionarSugerenciaArticulo();
                    return;
                }

                if (!string.IsNullOrWhiteSpace(txtArticuloBusqueda.Text))
                {
                    this.BusquedaArticulo();
                }
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.LimpiarFormulario();
        }
        private void LimpiarFormulario()
        {
            this.txtIdCompra.Text = "";
            this.txtDocumento.Text = "";
            this.txtDireccion.Text = "";
            this.txtDocumento.Text = "";
            this.txtRazonSocial.Text = "";
            this.txtTelefono.Text = "";
            this.txtIdentificacionProveedor.Text = "";
            this.IdProveedor = 0;
            this.LimpiarCreditosProveedor();
            this.dgvDetalleCompra.Rows.Clear();
            this.dgvDetalleCompra.Refresh();
            this.contador = 0;
            this.contadorIdTemporal = 0;
            this.TotalGeneral = 0m;
            this.idCreditoSeleccionado = null;
            this.valorCreditoSeleccionado = 0m;
            this.listaImpuestos.Clear();
            this.dgvTotales.Rows.Clear();
            this.lblTotal.Text = "";
            this.TotalGeneral = 0m;
        }

        private void btnProveedor_Click(object sender, EventArgs e)
        {
            IProveedorService proveedorService = this.proveedorService;
            IMapeoProveedor mapeos = new MapeoProveedor();
            Proveedor prov = new Proveedor(proveedorService, mapeos);
            prov.StartPosition = FormStartPosition.CenterScreen;
            prov.ShowDialog();
        }

        private async void btnRecargarArticulos_Click(object sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show(
                    $"Se recargarán los articulos de compra, Desea continuar?",
                    "Confirmación",
                    MessageBoxButtons.OKCancel,
                    MessageBoxIcon.Question
                );
            if (respuesta == DialogResult.OK)
            {
                prog = new ProgressBar();
                prog.Show();
                this.listaArticulos = new List<ArticuloCompraDTO>();
                this.listaArticulos = await this.CargarListaArticulos();
                await this.CargarDatosBusquedaArticulos();
                this.listaTemp = new List<ArticuloCompraDTO>();
                this.listaTemp = this.listaArticulos.ToList();
                this.ActualizarSugerenciasArticulos();
                prog.Hide();
                MessageBox.Show($"Artículos recargados!!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }


        private void dgvDetalleCompra_EditingControlShowing_1(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (e.Control is TextBox editor)
            {
                // El editor se reutiliza entre columnas: limpiar manejadores previos
                editor.KeyPress -= ValidacionesDecimales.KeyPressDecimal;
                editor.KeyPress -= textBox_KeyPress;
            }

            switch (dgvDetalleCompra.Columns[dgvDetalleCompra.CurrentCell.ColumnIndex].Name)
            {
                case "Cantidad":
                    if (e.Control is TextBox txtCantidad)
                    {
                        txtCantidad.KeyPress += ValidacionesDecimales.KeyPressDecimal;
                    }
                    break;
                case "ValorCompra":
                    if (e.Control is TextBox)
                    {
                        TextBox textBox = e.Control as TextBox;
                        textBox.KeyPress += new KeyPressEventHandler(textBox_KeyPress);
                    }
                    break;
                case "Lote":
                    if (e.Control is TextBox)
                    {
                        TextBox textBox = e.Control as TextBox;
                        // Remover handlers anteriores para evitar duplicados
                        textBox.KeyPress -= new KeyPressEventHandler(textBox_KeyPress);
                        textBox.KeyPress -= new KeyPressEventHandler(textBox_KeyPressPunto);
                        textBox.KeyPress -= new KeyPressEventHandler(textBox_KeyPressLote);
                        textBox.Leave -= new EventHandler(TextBox_Leave_ToUpper);

                        // Asociar handler que permite solo letras y dígitos y fuerza mayúsculas al teclear
                        textBox.KeyPress += new KeyPressEventHandler(textBox_KeyPressLote);
                        // Asociar Leave para convertir cualquier texto (p.ej. pegado) a mayúsculas
                        textBox.Leave += new EventHandler(TextBox_Leave_ToUpper);
                    }
                    break;
            }
        }

        private void btnCreditosProveedor_Click(object sender, EventArgs e)
        {
            this.SeleccionarNotaCredito();
        }

        private void LimpiarCreditosProveedor()
        {
            bool teniaCredito = this.idCreditoSeleccionado.HasValue || this.valorCreditoSeleccionado != 0m;
            this.listaCreditosProveedor.Clear();
            this.idCreditoSeleccionado = null;
            this.valorCreditoSeleccionado = 0m;

            if (teniaCredito)
            {
                this.CalcularTotales();
            }
        }

        private void cargarArticlosSeleccionados(List<ArticuloInventarioDTO> articulosSeleccionados)
        {
            if (articulosSeleccionados is null || articulosSeleccionados.Count == 0)
            {
                return;
            }

            var articulosDuplicados = new List<string>();
            foreach (var articuloInventario in articulosSeleccionados)
            {
                var articulo = articuloInventario.Articulo;
                bool yaExiste = dgvDetalleCompra.Rows.Cast<DataGridViewRow>()
                    .Where(row => !row.IsNewRow)
                    .Any(row =>
                        Convert.ToInt32(row.Cells["IdArticulo"].Value ?? 0) == articuloInventario.IdArticulo &&
                        string.Equals(row.Cells["Lote"].Value?.ToString() ?? string.Empty, articuloInventario.NumeroLote, StringComparison.OrdinalIgnoreCase) &&
                        string.Equals(row.Cells["Codigo"].Value?.ToString() ?? string.Empty, articuloInventario.Codigo, StringComparison.OrdinalIgnoreCase));

                if (yaExiste)
                {
                    articulosDuplicados.Add(articulo.Nombre);
                    continue;
                }

                CargarListaImpuestosDetalles(articulo);
                var impuestosArticulo = new List<ImpuestoCalculadoDTO>();
                foreach (var impuestoDto in articulo.ArticulosImpuestosDTO)
                {
                    var impuesto = new ImpuestoCalculadoDTO
                    {
                        IdArticulo = articulo.Id,
                        IdImpuesto = impuestoDto.ImpuestoDTO.Id,
                        NombreImpuesto = impuestoDto.ImpuestoDTO.Nombre,
                        IdTipoCalculo = impuestoDto.ImpuestoDTO.IdTipoCalculo,
                        ValorCompra = articuloInventario.CostoUnitario,
                        ValorVenta = articulo.ValorVenta,
                        ValorConfigurado = impuestoDto.ImpuestoDTO.Valor,
                        Cantidad = 1
                    };

                    impuesto.ValorImpuesto = CalcularImpuestos.Calcular(
                        impuesto.IdTipoCalculo,
                        impuesto.ValorCompra,
                        impuesto.Cantidad,
                        impuesto.ValorConfigurado,
                        ListaTipoImpuestoDTO);
                    impuestosArticulo.Add(impuesto);
                }

                listaImpuestos[articulo.Id] = impuestosArticulo;
                decimal totalImpuestos = impuestosArticulo.Sum(impuesto => impuesto.ValorImpuesto);
                dgvDetalleCompra.Rows.Add(
                    this.SiguienteIdDetalleTemporal(),
                    0,
                    articulo.Id,
                    articuloInventario.NumeroLote,
                    articuloInventario.Codigo,
                    articulo.Nombre,
                    articulo.Descripcion,
                    1,
                    articuloInventario.CostoUnitario,
                    articulo.ValorVenta,
                    articuloInventario.CostoUnitario + totalImpuestos,
                    articuloInventario.FechaExpiracion?.ToString("dd/MM/yyyy") ?? string.Empty);
            }

            CalcularTotales();

            if (articulosDuplicados.Count > 0)
            {
                MessageBox.Show(
                    $"Los siguientes artículos ya estaban agregados y no se duplicaron:\n{string.Join("\n", articulosDuplicados)}",
                    "Artículos repetidos",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

        private void btnSeleccionArticulos_Click(object sender, EventArgs e)
        {
            using SeleccionArticulo articulosSeleccion = new SeleccionArticulo(articuloService);
            articulosSeleccion.StartPosition = FormStartPosition.CenterScreen;
            if (articulosSeleccion.ShowDialog() == DialogResult.OK)
            {
                cargarArticlosSeleccionados(articulosSeleccion.ArticulosSeleccionados);
            }
        }
    }
}