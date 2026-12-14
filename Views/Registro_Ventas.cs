using FluentValidation.Results;
using iText.Commons.Actions;
using iText.Kernel.Geom;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;
using SistemaTienda.DTO;
using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using TiendaLaLojanita.Mapeos;
using TiendaLaLojanita.Models.DTO;
using TiendaLaLojanita.Models.Interfaces;
using TiendaLaLojanita.Utilidad;
using TiendaLaLojanita.Validaciones;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace TiendaLaLojanita.Views
{
    public partial class Registro_Ventas : Form, ISesionReceptor
    {
        private int idCliente = 0;
        private readonly IClienteService clienteService;
        private readonly IArticuloService articuloService;
        private readonly IVentaService _ventaService;
        private readonly IInventarioService inventarioService;
        private readonly IProveedorService proveedorService;
        private readonly IImpuestoService impuestoService;
        private readonly IProcesarExcel procesarExcel;
        private List<ArticuloVentaDTO> listaArticulos;
        private List<Dictionary<string, List<ImpuestoCalculadoDTO>>> listaImpuestos;
        private decimal imp = 0;
        private int contador = 0;
        private int cant = 1;
        private decimal TotalGeneral = 0m;
        private List<EstadoVentaDTO> ListaEstados;
        private List<TransaccionInventarioDTO> ListaTransacciones;
        private readonly ListBox sugerenciasArticulos = new ListBox();
        private bool seleccionandoSugerencia;
        
        ProgressBar pro;
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public SesionDTO Sesion { get; set; }
        private readonly IPagoVentaService pagoService;
        public Registro_Ventas(IClienteService clienteService, IArticuloService articuloService, IVentaService ventaService, IInventarioService inventarioService, IProveedorService proveedorService, IPagoVentaService pagoService, IImpuestoService impuestoService, IProcesarExcel procesarExcel)
        {
            InitializeComponent();
            ConfigurarColumnasDetallesVenta();
            this.clienteService = clienteService;
            this.articuloService = articuloService;
            this._ventaService = ventaService;
            this.inventarioService = inventarioService;
            this.proveedorService = proveedorService;
            this.pagoService = pagoService;
            this.impuestoService = impuestoService;
            this.procesarExcel = procesarExcel;
            this.listaArticulos = new List<ArticuloVentaDTO>();
            this.ListaTransacciones = new List<TransaccionInventarioDTO>();
            listaImpuestos = new List<Dictionary<string, List<ImpuestoCalculadoDTO>>>();
            ConfigurarSugerenciasArticulos();
            this.dtpFechaFin.Value = DateTime.Now.AddDays(1);
        }

        private void ConfigurarColumnasDetallesVenta()
        {
            if (this.dgvDetallesVenta.Columns.Count > 0)
            {
                if (!this.dgvDetallesVenta.Columns.Contains("Codigo"))
                {
                    this.dgvDetallesVenta.Columns.Add(new DataGridViewTextBoxColumn
                    {
                        Name = "Codigo",
                        HeaderText = "Código",
                        Visible = false
                    });
                }

                if (!this.dgvDetallesVenta.Columns.Contains("Lote"))
                {
                    this.dgvDetallesVenta.Columns.Add(new DataGridViewTextBoxColumn
                    {
                        Name = "Lote",
                        HeaderText = "Lote",
                        Visible = false
                    });
                }

                return;
            }

            this.dgvDetallesVenta.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Id",
                HeaderText = "Id",
                Visible = false
            });
            this.dgvDetallesVenta.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "IdVentaDet",
                HeaderText = "Id venta",
                Visible = false
            });
            this.dgvDetallesVenta.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "IdArticulo",
                HeaderText = "Id artículo",
                Visible = false
            });
            this.dgvDetallesVenta.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Articulo",
                HeaderText = "Artículo"
            });
            this.dgvDetallesVenta.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Descripcion",
                HeaderText = "Descripción"
            });
            this.dgvDetallesVenta.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Cantidad",
                HeaderText = "Cantidad"
            });
            this.dgvDetallesVenta.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ValorCompra",
                HeaderText = "Valor compra"
            });
            this.dgvDetallesVenta.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ValorVenta",
                HeaderText = "Valor venta"
            });
            this.dgvDetallesVenta.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ValorTotal",
                HeaderText = "Valor total"
            });
            this.dgvDetallesVenta.Columns.Add(new DataGridViewImageColumn
            {
                Name = "Eliminar",
                HeaderText = "Eliminar"
            });
            this.dgvDetallesVenta.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Codigo",
                HeaderText = "Código",
                Visible = false
            });
            this.dgvDetallesVenta.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Lote",
                HeaderText = "Lote",
                Visible = false
            });
        }

        private async void Registro_Ventas_Load(object sender, EventArgs e)
        {
            this.listaArticulos = await this.CargarListaArticulos();
            this.lblUsuario.Text = $"Usuario: {Sesion?.Usuario}";
            this.lblFechaIngreso.Text = $"Fecha Ingreso: {DateTime.Now.ToString("g")}";
            this.ListaTransacciones = await this.inventarioService.ListaTransaccionesInventario();
            this.CargarDatosInciales();
            ActualizarSugerenciasArticulos();
        }
        private async void CargarDatosInciales()
        {
            this.ListaEstados = await this._ventaService.ListarEstadosVenta();
            this.CargarCombos();
        }

        private void CargarCombos()
        {
            this.cbxEstadosVenta.DataSource = this.ListaEstados;
            this.cbxEstadosVenta.DisplayMember = "Nombre";
            this.cbxEstadosVenta.ValueMember = "Id";
        }
        private void btnBuscarCliente_Click(object sender, EventArgs e)
        {
            this.CargarCliente(this.txtIdentificaconCliente.Text);
        }

        private async Task CargarCliente(string identificacion)
        {
            if (string.IsNullOrWhiteSpace(identificacion))
            {
                MessageBox.Show(
                    "Debe ingresar una identificación válida.",
                    "Dato requerido",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            try
            {
                pro = new ProgressBar();
                pro.Show();

                ClienteDTO cliente = await this.clienteService.ObtenerClienteCI(
                    identificacion.Trim());

                if (cliente is null)
                {
                    MessageBox.Show(
                        "No se encontró ningún cliente con la identificación ingresada.",
                        "Cliente no encontrado",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    return;
                }

                this.txtNombreCliente.Text = cliente.Nombres ?? string.Empty;
                this.txtTelefono.Text = cliente.Telefono ?? string.Empty;
                this.txtEmail.Text = cliente.Mail ?? string.Empty;

                this.txtDireccionCliente.Text =
                    $"Dirección: {cliente.DireccionDto?.Descripcion ?? string.Empty}, " +
                    $"Ciudad: {cliente.DireccionDto?.Ciudad?.Nombre ?? string.Empty}";

                this.idCliente = cliente.Id;
            }
            catch (ApiException ex)
            {
                ApiErrorHandler.Mostrar(ex);
                this.txtIdentificaconCliente.Clear();
            }
            finally
            {
                pro?.Hide();
                pro?.Dispose();
                pro = null;
            }
        }

        private async void txtIdentificaconCliente_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter)
                return;

            e.SuppressKeyPress = true;

            string identificacion = this.txtIdentificaconCliente.Text.Trim();

            await CargarCliente(identificacion);
        }

        private void ConfigurarSugerenciasArticulos()
        {
            sugerenciasArticulos.Visible = false;
            sugerenciasArticulos.IntegralHeight = false;
            sugerenciasArticulos.TabStop = false;
            sugerenciasArticulos.DisplayMember = nameof(ArticuloVentaDTO.Nombre);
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

            var coincidencias = BuscarArticulos.PorNombre(
                listaArticulos, txtArticuloBusqueda.Text, articulo => articulo.Nombre);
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
            if (sugerenciasArticulos.SelectedItem is not ArticuloVentaDTO articulo)
            {
                return;
            }

            seleccionandoSugerencia = true;
            try
            {
                txtArticuloBusqueda.Text = articulo.Nombre;
                txtArticuloBusqueda.SelectionStart = txtArticuloBusqueda.TextLength;
                sugerenciasArticulos.Visible = false;
                txtArticuloBusqueda.Focus();
            }
            finally
            {
                seleccionandoSugerencia = false;
            }
        }

        private async Task BusquedaArticulo()
        {
            string query =
                this.txtArticuloBusqueda?.Text?.Trim() ?? string.Empty;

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

                // =====================================================
                // 1. BUSCAR EN LA LISTA LOCAL
                // =====================================================

                articuloActual = this.listaArticulos.FirstOrDefault(art =>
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

                // 2. SI NO SE ENCUENTRA, BUSCAR POR ID

                if (articuloActual == null &&
                    int.TryParse(query, out int idArticulo))
                {
                    articuloActual =
                        this.listaArticulos.FirstOrDefault(
                            art => art.Id == idArticulo);
                }

                // =====================================================
                // 3. CONSULTAR INVENTARIO
                // =====================================================

                if (articuloActual != null)
                {
                    articuloInventario =
                        await this.articuloService
                            .ObtenerArticuloInventarioId(
                                articuloActual.Id);
                }

                // =====================================================
                // 4. VALIDAR RESULTADO
                // =====================================================

                if (articuloInventario == null ||
                    articuloInventario.IdArticulo == 0)
                {
                    MessageBox.Show(
                        "No se encontró ningún artículo con el nombre, código o lote ingresado.",
                        "Artículo no encontrado",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    this.txtArticuloBusqueda.Clear();

                    return;
                }

                // =====================================================
                // 5. COMPROBAR SI YA EXISTE EN EL DATAGRIDVIEW
                // =====================================================

                bool resp =
                    this.ComprobarArticuloDgv(
                        articuloInventario);

                if (resp)
                {
                    foreach (DataGridViewRow row in
                             this.dgvDetallesVenta.Rows)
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

                this.txtArticuloBusqueda.Clear();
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

                this.txtArticuloBusqueda.Clear();
            }
        }

        private void CargarDataGrid(ArticuloInventarioDTO articuloActual, decimal? valorVenta = null)
        {
            ConfigurarColumnasDetallesVenta();

            decimal precioVenta = valorVenta ?? articuloActual.Articulo.ValorVenta;

            int index = this.dgvDetallesVenta.Rows.Add();

            DataGridViewRow fila = this.dgvDetallesVenta.Rows[index];
            fila.Cells["Id"].Value = contador;
            fila.Cells["IdVentaDet"].Value = 0;
            fila.Cells["IdArticulo"].Value = articuloActual.Articulo.Id;
            fila.Cells["Articulo"].Value = articuloActual.Articulo.Nombre;
            fila.Cells["Descripcion"].Value = articuloActual.Articulo.Descripcion;
            fila.Cells["Cantidad"].Value = cant;
            fila.Cells["ValorCompra"].Value = articuloActual.Articulo.ValorCompra;
            fila.Cells["ValorVenta"].Value = precioVenta;
            fila.Cells["ValorTotal"].Value = precioVenta * cant;
            fila.Cells["Codigo"].Value = articuloActual.Codigo;
            fila.Cells["Lote"].Value = articuloActual.NumeroLote;
            contador++;
            this.CalcularTotales();
        }

        private void LimpiarValores()
        {
            this.imp = 0;
            this.txtArticuloBusqueda.Text = "";
        }
        private void CalcularTotales()
        {
            this.TotalGeneral = 0;
            //this.dgvTotales.Rows.Clear();
            foreach (DataGridViewRow row in dgvDetallesVenta.Rows)
            {
                this.TotalGeneral += Convert.ToDecimal(row.Cells["ValorTotal"].Value);
            }

            this.txtTotal.Text = this.TotalGeneral.ToString();
            this.TotalGeneral = 0m;
        }

        /*private void ActualizarCantidad(int idArticulo, decimal cantidad, decimal valorVenta)
        {
            foreach (var c in this.listaImpuestos)
            {
                foreach (var imp in c)
                {
                    imp.Value.Where(x => x.IdArticulo == idArticulo).ToList().ForEach(x =>
                    {
                        x.Cantidad = cantidad;
                        x.ValorVenta = valorVenta;
                    });
                }
            }
        }*/

        private bool ComprobarArticuloDgv(ArticuloInventarioDTO articuloInventario)
        {
            foreach (DataGridViewRow row in dgvDetallesVenta.Rows)
            {
                if (row.Cells["IdArticulo"].Value != null && Convert.ToInt32(row.Cells["IdArticulo"].Value) == articuloInventario.IdArticulo && row.Cells["Lote"].Value != null && row.Cells["Lote"].Value.ToString() == articuloInventario.NumeroLote && row.Cells["Codigo"].Value.ToString() == articuloInventario.Codigo)
                {
                    return true;
                    break;
                }
            }
            return false;
        }

        private async Task<List<ArticuloVentaDTO>> CargarListaArticulos()
        {
            List<ArticuloVentaDTO> listaArticulos;
            listaArticulos = await this.articuloService.ListaVentaArticulos();
            if (listaArticulos is null || listaArticulos.Count == 0)
            {
                MessageBox.Show("No se encontraron artículos en el sistema", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                throw new Exception("No se encontraron artículos en el sistema");
            }
            return listaArticulos;
        }

        private async void GenerarReporteVenta(int idVenta)
        {
            DialogResult respuesta = MessageBox.Show(
                    $"Quiere generar el PDF de la venta?",
                    "Confirmar",
                    MessageBoxButtons.OKCancel,
                    MessageBoxIcon.Question
                );
            if (respuesta == DialogResult.OK)
            {
                pro = new ProgressBar();
                Show();
                var ventaActual = new VentaDTO();
                ventaActual = await this.CargarVentaActual(idVenta);
                Hide();
                MessageBox.Show($"Reporte Generado!!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.ImprimirVenta(ventaActual);
            }
        }

        private void ImprimirVenta(VentaDTO ventaActual)
        {
            SaveFileDialog guardar = new SaveFileDialog();
            guardar.FileName = $"Venta_{ventaActual.Id}_{ventaActual.Cliente.Nombres}_{DateTime.Now.ToString("yyyyMMdd_HHmmss")}.pdf";

            // El recurso repote_venta está guardado como byte[] en Resources -> convertir a string usando UTF8


            if (guardar.ShowDialog() == DialogResult.OK)
            {
                using (FileStream stream = new FileStream(guardar.FileName, FileMode.Create))
                {

                    using (PdfWriter writer = new PdfWriter(stream))
                    using (PdfDocument pdf = new PdfDocument(writer))
                    using (Document doc = new Document(pdf, PageSize.A4))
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
                        rightCell.Add(new Paragraph($"Venta: {ventaActual.Id}").SetFontSize(12));
                        rightCell.Add(new Paragraph($"RUC/CI: 1700000000000").SetFontSize(12));
                        rightCell.SetBorder(iText.Layout.Borders.Border.NO_BORDER);
                        rightCell.SetTextAlignment(TextAlignment.RIGHT);

                        headerTable.AddCell(leftCell);
                        headerTable.AddCell(rightCell);

                        doc.Add(headerTable);

                        //Datos CLiente
                        doc.Add(new Paragraph($"--------------------------------------------------------------------------------------------------------------------")).SetTextAlignment(TextAlignment.LEFT);
                        doc.Add(new Paragraph($"Cliente: {ventaActual.Cliente.Nombres} {ventaActual.Cliente.Apellidos}")).SetTextAlignment(TextAlignment.LEFT);
                        doc.Add(new Paragraph($"Direccion: {ventaActual.Cliente.DireccionDto.Descripcion}"));
                        doc.Add(new Paragraph($"Telefono: {ventaActual.Cliente.Telefono}"));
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
                        decimal totalVenta = 0m;
                        int contador = 1;
                        foreach (var detalle in ventaActual.DetalleVenta)
                        {
                            decimal totalDetalle = detalle.Cantidad * detalle.ValorVenta;
                            totalVenta += totalDetalle;
                            tabla.AddCell(Convert.ToString(contador));
                            tabla.AddCell(detalle.Articulo.Nombre);
                            tabla.AddCell(detalle.Cantidad.ToString());
                            tabla.AddCell(detalle.ValorVenta.ToString("C"));
                            tabla.AddCell(totalDetalle.ToString("C"));
                            contador++;
                        }

                        doc.Add(tabla);
                        doc.Add(new Paragraph("\n"));

                        // Crear tabla de totales (dos columnas) y alinearla a la derecha
                        Table totalsTable = new Table(UnitValue.CreatePercentArray(new float[] { 70f, 30f }))
                            .SetWidth(UnitValue.CreatePercentValue(40));
                        totalsTable.SetHorizontalAlignment(iText.Layout.Properties.HorizontalAlignment.RIGHT);

                        totalsTable.AddCell(new Cell().Add(new Paragraph("Total")).SetBorder(iText.Layout.Borders.Border.NO_BORDER));
                        totalsTable.AddCell(new Cell().Add(new Paragraph(totalVenta.ToString("C"))).SetBorder(iText.Layout.Borders.Border.NO_BORDER).SetTextAlignment(TextAlignment.RIGHT));

                        doc.Add(totalsTable);

                        // Pie de página
                        doc.Add(new Paragraph("\nGracias por su compra.")
                            .SetTextAlignment(TextAlignment.CENTER)
                            .SetFontSize(10));
                    }
                }
            }
        }

        private async Task<VentaDTO> CargarVentaActual(int idVenta)
        {
            VentaDTO ventaActual = new VentaDTO();
            ventaActual = await this._ventaService.ObtenerVenta(idVenta);
            return ventaActual;
        }
        private async Task<int> CrearVenta(decimal totalVenta, PagoVentaCreacionDTO pagoVenta)
        {
            try
            {
                int idVenta = 0;
                VentaCreacionDTO ventaCreacionDTO = new VentaCreacionDTO();
                ventaCreacionDTO.IdCliente = this.idCliente; // Reemplazar con el ID real del proveedor
                ventaCreacionDTO.TotalVenta = totalVenta;
                ventaCreacionDTO.IdEstado = Convert.ToInt32(this.cbxEstadosVenta.SelectedValue); // Estado "Pendiente" por defecto
                ventaCreacionDTO.EstadoVisual = true; // Estado visual "Activo" por defecto
                ventaCreacionDTO.UsuarioCreadorId = this.Sesion.Id; // Reemplazar con el ID real del usuario creador
                ventaCreacionDTO.PagoVenta = pagoVenta;
                ventaCreacionDTO.FechaCompra = dtpVenta.Value;
                ventaCreacionDTO.DetalleVentaCreacionDto = new List<DetalleVentaCreacionDTO>();
                ventaCreacionDTO.IdTransaccion = this.ListaTransacciones.FirstOrDefault(t => t.Nombre.ToUpper() == "VENTA").Id;
                foreach (DataGridViewRow row in dgvDetallesVenta.Rows)
                {
                    if (row.IsNewRow) continue; // Saltar la fila nueva
                    DetalleVentaCreacionDTO detalle = new DetalleVentaCreacionDTO
                    {

                        IdArticulo = Convert.ToInt32(row.Cells["IdArticulo"].Value),
                        Cantidad = Convert.ToInt32(row.Cells["Cantidad"].Value),
                        ValorCompra = Convert.ToDecimal(row.Cells["ValorCompra"].Value),
                        ValorVenta = Convert.ToDecimal(row.Cells["ValorVenta"].Value),
                        ValotTotal = Convert.ToDecimal(row.Cells["ValorTotal"].Value),
                        Descripcion = row.Cells["Descripcion"].Value?.ToString().ToUpper(),

                    };
                    ventaCreacionDTO.DetalleVentaCreacionDto.Add(detalle);
                }
                var validator = new VentaValidator();
                ValidationResult result = validator.Validate(ventaCreacionDTO);

                if (!result.IsValid)
                {
                    string errores = string.Join("\n", result.Errors.Select(e => e.ErrorMessage));
                    MessageBox.Show($"Errores de validación:\n{errores}", "Error de Validación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    idVenta = await this._ventaService.RegistrarVenta(ventaCreacionDTO);
                    return idVenta;
                }
                return idVenta;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        private async void dtpFechaInicio_ValueChanged(object sender, EventArgs e)
        {
            VerificacionFechas(sender, e);
        }

        private async void VerificacionFechas(object sender, EventArgs e)
        {
            try
            {
                // Verificar existencia de los controles
                if (this.dtpFechaInicio == null || this.dtpFechaFin == null)
                    return;

                DateTimePicker picker = sender as DateTimePicker;
                if (picker == null || (picker.ShowCheckBox && !picker.Checked))
                    return;

                // Validar rango de fechas
                if (dtpFechaInicio.Value > dtpFechaFin.Value)
                {
                    MessageBox.Show("La fecha de inicio no puede ser mayor que la fecha de fin.",
                                    "Rango de fechas inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Obtener y mostrar las ventas filtradas
                pro = new ProgressBar();
                pro.Show();
                List<VentaMinDTO> listaVentas = await this.listarVentasCreadas();
                pro.Hide();
                this.CargarTablaVentasCreadas(listaVentas);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al verificar fechas: " + ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private async void CargarTablaVentasCreadas(List<VentaMinDTO> listaVentas)
        {
            this.dgvVentas.Rows.Clear();
            foreach (var venta in listaVentas)
            {
                int index = this.dgvVentas.Rows.Add(new object[]
                {
                    venta.Id,
                    venta.FechaVenta.ToString("dd/MM/yyyy"),
                    venta.ClienteMinDTO.Id,
                    venta.ClienteMinDTO.Nombres,
                    venta.FechaModificacion?.ToString("dd/MM/yyyy"),
                    venta.EstadoVentaDTO.Id,
                    venta.EstadoVentaDTO.Nombre,
                    venta.Documento,
                    venta.UsuarioMinDTO.Nombres,
                });
            }
        }

        private async Task<List<VentaMinDTO>> listarVentasCreadas()
        {
            DateOnly fechaIni = DateOnly.FromDateTime(this.dtpFechaInicio.Value);
            DateOnly fechaFin = DateOnly.FromDateTime(this.dtpFechaFin.Value);

            List<VentaMinDTO> listaVentas = await this._ventaService.ListarVenta(fechaIni, fechaFin);

            return listaVentas;
        }

        private async void dtpFechaFin_ValueChanged(object sender, EventArgs e)
        {
            VerificacionFechas(sender, e);
        }


        private async void ObtenerVenta(int idVenta)
        {
            pro = new ProgressBar();
            pro.Show();
            var venta = await this._ventaService.ObtenerVenta(idVenta);
            this.idCliente = venta.IdCliente;
            this.txtIdentificaconCliente.Text = venta.Cliente.Identificacion;
            this.txtIdVenta.Text = Convert.ToString(venta.Id);
            this.txtNombreCliente.Text = venta.Cliente.Nombres;
            this.txtTelefono.Text = venta.Cliente.Telefono;
            this.txtDireccionCliente.Text = $"Dirección: {venta.Cliente.DireccionDto.Descripcion}, Ciudad:{venta.Cliente.DireccionDto.Ciudad.Nombre}";
            this.txtDocumento.Text = venta.Documento;
            this.cbxEstadosVenta.SelectedValue = venta.IdEstado;
            this.ConfigurarColumnasDetallesVenta();
            this.dgvDetallesVenta.Rows.Clear();
            this.listaImpuestos.Clear();
            ArticuloDTO articuloActual = new ArticuloDTO();
            foreach (var detalle in venta.DetalleVenta)
            {
                int index = this.dgvDetallesVenta.Rows.Add(new object[] {
                    detalle.Id,
                    detalle.IdVenta,
                    detalle.Articulo.Id,
                    detalle.Articulo.Nombre,
                    detalle.Descripcion,
                    detalle.Cantidad,
                    detalle.ValorCompra,
                    detalle.ValorVenta,
                    detalle.Cantidad * detalle.ValorVenta,
                });

            }
            this.CalcularTotales();
            pro.Hide();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.LimpiarFormulario();
        }

        private void LimpiarFormulario()
        {
            this.txtIdVenta.Text = "";
            this.txtIdentificaconCliente.Text = "";
            this.txtEmail.Text = "";
            this.txtDocumento.Text = "";
            this.txtDireccionCliente.Text = "";
            this.txtNombreCliente.Text = "";
            this.txtTelefono.Text = "";
            this.dgvDetallesVenta.Rows.Clear();
            this.contador = 0;
            this.TotalGeneral = 0m;
            this.listaImpuestos.Clear();
            if (this.dgvTotales != null)
            {
                this.dgvTotales.Rows.Clear();
            }
            this.txtTotal.Text = "0";
        }

        private void EliminarImpuestoPorId(int id)
        {
            // Recorremos cada diccionario (por cada tipo de impuesto)
            /*foreach (var dic in listaImpuestos)
            {
                // Obtenemos la clave (nombre del impuesto)
                string nombreImpuesto = dic.Keys.First();

                // Eliminamos todos los ImpuestoCalculadoDTO con ese ID
                dic[nombreImpuesto].RemoveAll(x => x.Id == id);
            }

            // También puedes eliminar el diccionario si la lista quedó vacía
            listaImpuestos.RemoveAll(dic => dic.Values.First().Count == 0);*/
        }

        private void btnAgregarCliente_Click(object sender, EventArgs e)
        {
            IClienteService clienteService = this.clienteService;
            IMapeosClientes mapeos = new MapeosClientes();
            IProveedorService proveedorService = this.proveedorService;
            Cliente clienteForm = new Cliente(clienteService, mapeos, proveedorService);
            clienteForm.StartPosition = FormStartPosition.CenterScreen;
            clienteForm.ShowDialog();
        }

        private void btnSeleccionArticulos_Click(object sender, EventArgs e)
        {
            using var seleccionArticulo = new SeleccionArticulo(this.articuloService, esVenta: true)
            {
                StartPosition = FormStartPosition.CenterScreen
            };

            if (seleccionArticulo.ShowDialog(this) == DialogResult.OK)
            {
                AgregarArticulosSeleccionados(seleccionArticulo.ArticulosSeleccionados);
            }
        }

        private void AgregarArticulosSeleccionados(IEnumerable<ArticuloInventarioDTO> articulosSeleccionados)
        {
            foreach (var articulo in articulosSeleccionados ?? Enumerable.Empty<ArticuloInventarioDTO>())
            {
                DataGridViewRow filaExistente = dgvDetallesVenta.Rows
                    .Cast<DataGridViewRow>()
                    .FirstOrDefault(row =>
                        Convert.ToInt32(row.Cells["IdArticulo"].Value ?? 0) == articulo.IdArticulo &&
                        string.Equals(
                            Convert.ToString(row.Cells["Lote"].Value),
                            articulo.NumeroLote,
                            StringComparison.Ordinal) &&
                        string.Equals(
                            Convert.ToString(row.Cells["Codigo"].Value),
                            articulo.Codigo,
                            StringComparison.Ordinal));

                if (filaExistente != null)
                {
                    int cantidad = Convert.ToInt32(filaExistente.Cells["Cantidad"].Value ?? 0) + 1;
                    filaExistente.Cells["Cantidad"].Value = cantidad;
                    filaExistente.Cells["ValorTotal"].Value = cantidad * Convert.ToDecimal(filaExistente.Cells["ValorVenta"].Value ?? 0m);
                }
                else
                {
                    CargarDataGrid(articulo, articulo.CostoUnitario);
                }
            }

            CalcularTotales();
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

        private async void btnRecargarConfiguraciones_Click(object sender, EventArgs e)
        {
            this.CargarDatosInciales();
            this.listaArticulos = new List<ArticuloVentaDTO>();
            this.listaArticulos = await this.CargarListaArticulos();
            ActualizarSugerenciasArticulos();
        }

        private void dgvVentas_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                int id = 0;
                if (e.RowIndex < 0 || e.ColumnIndex < 0)
                {
                    MessageBox.Show($"Celda no valida!!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                else if (dgvVentas.Columns[e.ColumnIndex].Name == "Editar")
                {
                    id = Convert.ToInt32(dgvVentas.Rows[e.RowIndex].Cells["IdVenta"].Value);
                    this.ObtenerVenta(id);
                }
                else if (dgvVentas.Columns[e.ColumnIndex].Name == "Imprimir")
                {
                    id = Convert.ToInt32(dgvVentas.Rows[e.RowIndex].Cells["IdVenta"].Value);
                    this.GenerarReporteVenta(id);
                }
                else if (dgvVentas.Columns[e.ColumnIndex].Name == "Reversar")
                {
                    id = Convert.ToInt32(dgvVentas.Rows[e.RowIndex].Cells["IdVenta"].Value);
                    var documento = dgvVentas.Rows[e.RowIndex].Cells["Documento"].Value.ToString();
                    this.ReversarCompra(id, documento);
                }
                else if (dgvVentas.Columns[e.ColumnIndex].Name == "VerPago")
                {
                    id = Convert.ToInt32(dgvVentas.Rows[e.RowIndex].Cells["IdVenta"].Value);
                    this.AbrirPago(id);
                }
            }
            catch
            {
                throw;
            }
        }

        private async Task ReversarCompra(int idVenta, string documento)
        {
            var resp = await this._ventaService.ReversarVenta(idVenta, documento);
            if (resp)
            {
                MessageBox.Show($"Venta reversada correctamente!!", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show($"Error al reversar la venta!!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AbrirPago(int idVenta)
        {
            Pagos pagoForm = new Pagos(idVenta, this._ventaService, this.pagoService, this.clienteService, this.procesarExcel);
            pagoForm.StartPosition = FormStartPosition.CenterScreen;
            pagoForm.ShowDialog();
        }

        private void dgvDetallesVenta_EditingControlShowing_1(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (e.Control is TextBox textBox)
            {
                textBox.KeyPress -= textBox_KeyPress;
                textBox.KeyPress -= textBox_KeyPressPunto;
                switch (dgvDetallesVenta.Columns[dgvDetallesVenta.CurrentCell.ColumnIndex].Name)
                {
                    case "ValorVenta":
                        textBox.KeyPress += textBox_KeyPress; // solo números y decimal
                        break;

                    case "Cantidad":
                        textBox.KeyPress += textBox_KeyPressPunto; // solo números enteros
                        break;

                    case "Descripcion":
                        break;
                    default:
                        // Para cualquier otra columna, también permitimos texto libre
                        break;
                }
            }
        }

        private void dgvDetallesVenta_CellValueChanged_1(object sender, DataGridViewCellEventArgs e)
        {
            decimal cantida;
            decimal valorVenta;
            if (dgvDetallesVenta.Columns[e.ColumnIndex].Name == "Cantidad" || dgvDetallesVenta.Columns[e.ColumnIndex].Name == "ValorVenta")
            {

                DataGridViewRow fila = dgvDetallesVenta.Rows[e.RowIndex];
                if (decimal.TryParse(fila.Cells["Cantidad"].Value?.ToString(), out cantida) && decimal.TryParse(fila.Cells["ValorVenta"].Value?.ToString(), out valorVenta))
                {
                    fila.Cells["ValorTotal"].Value = cantida * valorVenta;
                    //this.ActualizarCantidad(Convert.ToInt32(fila.Cells["IdArticulo"].Value), Convert.ToDecimal(fila.Cells["Cantidad"].Value), Convert.ToDecimal(fila.Cells["ValorVenta"].Value));
                    this.CalcularTotales();
                }
            }
            this.imp = 0;
        }


        private void txtArticuloBusqueda_KeyDown(object sender, KeyEventArgs e)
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
                    this.BusquedaArticulo();
                }
            }
        }


        private void dgvDetallesVenta_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                int id = 0;
                if (e.ColumnIndex < 0 || e.ColumnIndex >= dgvDetallesVenta.Columns.Count)
                {
                    MessageBox.Show($"Celda no valida!!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else if (dgvDetallesVenta.Columns[e.ColumnIndex].Name == "Eliminar")
                {
                    if (e.RowIndex >= 0 && e.RowIndex < dgvDetallesVenta.Rows.Count)
                    {
                        EliminarImpuestoPorId(Convert.ToInt32(dgvDetallesVenta.Rows[e.RowIndex].Cells["Id"].Value));
                        dgvDetallesVenta.Rows.RemoveAt(e.RowIndex);
                        this.CalcularTotales();
                    }
                }
            }
            catch
            {
                throw;
            }
        }

        private async void btnInventario_Click(object sender, EventArgs e)
        {
            pro = new ProgressBar();
            pro.Show();
            var listaExistencias = await this.ProcesarExistencias();
            pro.Hide();
            this.CargarVentanaExistencias(listaExistencias);

        }

        private void CargarVentanaExistencias(List<InventarioLoteDTO> listaExistencias)
        {
            Existencias existenciaForm = new Existencias(listaExistencias);
            existenciaForm.StartPosition = FormStartPosition.CenterScreen;
            existenciaForm.ShowDialog();
        }

        private async Task<List<InventarioLoteDTO>> ProcesarExistencias()
        {

            var ListaExistenciasArticulos = await this.inventarioService.ExistenciasInventario(true);
            return ListaExistenciasArticulos;
        }

        public void Show()
        {
            pro = new ProgressBar();
            pro.Show();
        }
        public void Hide()
        {
            if (pro != null) pro.Close();
        }

        private void txtPago_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true; // Evita el sonido "ding"
                if (!string.IsNullOrWhiteSpace(this.txtPago.Text))
                {
                    this.CalcularCambio();
                }
            }
        }

        private void CalcularCambio()
        {
            this.txtTotal.Text = string.IsNullOrWhiteSpace(this.txtTotal.Text) ? "0" : this.txtTotal.Text;
            var valorSinTrans = Convert.ToDecimal(this.txtTotal.Text) - Convert.ToDecimal(this.txtPago.Text);
            if (valorSinTrans < 0)
            {
                valorSinTrans = valorSinTrans * -1;
            }
            this.txtCambio.Text = Convert.ToString(valorSinTrans);
        }

        private async void btnRecargarArticulos_Click_1(object sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show(
                    $"Se recargarán los articulos de venta, Desea continuar?",
                    "Confirmación",
                    MessageBoxButtons.OKCancel,
                    MessageBoxIcon.Question
                );
            if (respuesta == DialogResult.OK)
            {
                pro = new ProgressBar();
                Show();
                this.listaArticulos = new List<ArticuloVentaDTO>();
                this.listaArticulos = await this.CargarListaArticulos();
                ActualizarSugerenciasArticulos();
                Hide();
                MessageBox.Show($"Artículos recargados!!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private async void btnGuardar_Click_1(object sender, EventArgs e)
        {
            var resp = 0;
            var respEditar = false;
            if (this.txtIdVenta is null || this.txtIdVenta.Text == "")
            {
                if (!decimal.TryParse(this.txtTotal.Text, out decimal totalVenta))
                {
                    MessageBox.Show("No se pudo determinar el total de la venta", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var pagoVenta = this.CargarPagoVenta(totalVenta);
                if (pagoVenta is null)
                {
                    return;
                }

                resp = await this.CrearVenta(totalVenta, pagoVenta);
                if (resp == 0) MessageBox.Show("No se pudo crear la venta", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                else
                {
                    int idVenta = resp;
                    MessageBox.Show($"Venta creada con éxito con el ID: {idVenta}", "Exito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.GenerarReporteVenta(idVenta);
                }
                this.LimpiarValores();
                this.LimpiarFormulario();
            }
            else
            {
                respEditar = await this.CargarEditarVenta();
            }
        }

        private PagoVentaCreacionDTO? CargarPagoVenta(decimal totalVenta)
        {
            using Registro_Pago_Venta pago = new Registro_Pago_Venta(totalVenta)
            {
                StartPosition = FormStartPosition.CenterScreen
            };

            return pago.ShowDialog(this) == DialogResult.OK
                ? pago.PagoVenta
                : null;
        }

        private async Task<bool> CargarEditarVenta()
        {
            /*var ventaEditar = new VentaEditarDTO
            {
                Id = Convert.ToInt32(this.txtIdVenta.Text),
                IdCliente = this.idCliente,
                Documento = this.txtDocumento.Text.Trim(),
                FechaCompra = this.dtpVenta.Value,
                FechaCreacion = this.dtpCreacion.Value,
                IdEstado = Convert.ToInt32(this.cbxEstadosVenta.SelectedValue),
                EstadoVisual = true,
                UsuarioCreadorId = this.Sesion?.Id ?? 0,
                DetalleVentaEditarDto = new List<DetalleVentaEditarDTO>()
            };

            foreach (DataGridViewRow fila in this.dgvDetallesVenta.Rows)
            {
                if (fila.IsNewRow)
                    continue;

                ventaEditar.DetalleVentaEditarDto.Add(new DetalleVentaEditarDTO
                {
                    Id = Convert.ToInt32(fila.Cells["Id"].Value),
                    IdVenta = ventaEditar.Id,
                    ArticuloId = Convert.ToInt32(fila.Cells["IdArticulo"].Value),
                    Descripcion = Convert.ToString(fila.Cells["Descripcion"].Value) ?? string.Empty,
                    Cantidad = Convert.ToInt32(fila.Cells["Cantidad"].Value),
                    ValorCompra = Convert.ToDecimal(fila.Cells["ValorCompra"].Value),
                    ValorVenta = Convert.ToDecimal(fila.Cells["ValorVenta"].Value),
                    ValorTotal = Convert.ToDecimal(fila.Cells["ValorTotal"].Value),
                });
            }

            this.CalcularTotales();

            if (decimal.TryParse(this.txtTotal.Text, out decimal total))
                ventaEditar.Total = (double)total;

            ventaEditar.SubTotal = ventaEditar.DetalleVentaEditarDto.Sum(d => (double)(d.ValorVenta * d.Cantidad));
            ventaEditar.ValorIva = ventaEditar.Total - ventaEditar.SubTotal;
            var validator = new VentaEditarValidator();
            ValidationResult result = validator.Validate(ventaEditar);

            if (!result.IsValid)
            {
                string errores = string.Join("\n", result.Errors.Select(e => e.ErrorMessage));
                MessageBox.Show($"Errores de validación:\n{errores}", "Error de Validación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            var respEdit = await this._ventaService.EditarVenta(ventaEditar);
            return respEdit;*/
            MessageBox.Show($"Edicion no habilitada", "No permitido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return true;
        }

        private void btnPagos_Click(object sender, EventArgs e)
        {
            Pagos pagoForm = new Pagos(0, this._ventaService, this.pagoService, this.clienteService, this.procesarExcel);
            pagoForm.ConfigurarModoConsulta();
            pagoForm.StartPosition = FormStartPosition.CenterScreen;
            pagoForm.ShowDialog(this);

        }

        private void btnReportes_Click(object sender, EventArgs e)
        {
            Reportes_Ventas reporteForm = new Reportes_Ventas(this.inventarioService, this.impuestoService, this.procesarExcel);
            reporteForm.StartPosition = FormStartPosition.CenterScreen;
            reporteForm.ShowDialog(this);
        }

        private void btnBusquedaArticulo_Click(object sender, EventArgs e)
        {
            this.BusquedaArticulo();
        }

        private async void btnBuscarVenta_Click(object sender, EventArgs e)
        {
            pro = new ProgressBar();
            pro.Show();
            await this.listarVentasCreadas();
            pro.Hide();
            List<VentaMinDTO> listaVentas = await this.listarVentasCreadas();
            this.CargarTablaVentasCreadas(listaVentas);
        }
    }
}
