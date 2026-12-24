using FluentValidation.Results;
using iText.Kernel.Pdf.Canvas.Wmf;
using System.ComponentModel;
using System.DirectoryServices;
using System.Globalization;
using System.IO.Compression;
using System.Xml;
using TiendaLaLojanita.Mapeos;
using TiendaLaLojanita.Models;
using TiendaLaLojanita.Models.DTO;
using TiendaLaLojanita.Models.Interfaces;
using TiendaLaLojanita.Utilidad;
using TiendaLaLojanita.Validaciones;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace TiendaLaLojanita.Views
{
    public partial class Registro_Articulos : Form, ISesionReceptor
    {
        private readonly IArticuloService articuloService;
        private readonly ITiposArticulosService tipoArticuloService;
        private readonly IImpuestoService impuestoService;
        private readonly IPorcentajeService porcentajeService;
        private readonly IUnidadService unidadService;
        private readonly IMapeosArticulos mapeos;
        private readonly IProcesarExcel procesarExcel;
        private List<MarcaDTO> listaMarcas;
        private List<TipoArticuloDTO> listaTipoArticulo;
        private List<ImpuestoDTO> listaimpuestos;
        private List<PorcentajeGananciaDTO> listaPorcentajeGanancias;
        private List<UnidadMedidaDTO> listaUnidades;
        private List<TipoImpuestoDTO> ListaTipoImpuestos;
        private readonly Dictionary<int, decimal> impuestosPorArticulo = new();
        private ArticuloDTO artActual;
        private ArticuloEdicionDTO artEditarActual;
        List<ArticuloDTO> listaArticulos;
        ProgressBar pro;
        private readonly IMarcaService marcaService;
        private bool normalizandoTextoDecimal;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public SesionDTO Sesion { get; set; }

        private int IdUsuario;

        public Registro_Articulos(IArticuloService articuloService, IMapeosArticulos mapeos, IProcesarExcel procesarExcel, IMarcaService marcaService,
            ITiposArticulosService tipoArticuloService, IImpuestoService impuestoService, IPorcentajeService porcentajeService, IUnidadService unidadService)
        {
            InitializeComponent();
            this.articuloService = articuloService;
            this.mapeos = mapeos;
            this.procesarExcel = procesarExcel;
            this.marcaService = marcaService;
            this.limpiarCombos();
            this.dtpFechaInicial.Value = DateTime.Now.AddDays(-7);
            this.dtpFechaFinal.Value = DateTime.Now;
            this.listaArticulos = new List<ArticuloDTO>();
            this.listaPorcentajeGanancias = new List<PorcentajeGananciaDTO>();
            this.listaUnidades = new List<UnidadMedidaDTO>();
            this.ListaTipoImpuestos = new List<TipoImpuestoDTO>();
            this.txtArticulo.TextChanged += txtArticulo_TextChanged;

            this.tipoArticuloService = tipoArticuloService;
            this.impuestoService = impuestoService;
            this.porcentajeService = porcentajeService;
            this.unidadService = unidadService;
            this.dtpFechaInicial.Value = DateTime.Now.AddDays(-7);
            // Suscribir TextChanged de los TextBox internos de los NumericUpDown para normalizar pegado
            try
            {
                // Asegurar que los NumericUpDown permitan solo 4 decimales
                this.nudValorCompra.DecimalPlaces = 4;
                this.nudValorVenta.DecimalPlaces = 4;
                this.nudUnidadValor.DecimalPlaces = 4;

                var tbCompra = this.nudValorCompra.Controls.OfType<TextBox>().FirstOrDefault();
                if (tbCompra != null) tbCompra.TextChanged += (s, e) => NormalizarTextoDecimal(this.nudValorCompra);

                var tbVenta = this.nudValorVenta.Controls.OfType<TextBox>().FirstOrDefault();
                if (tbVenta != null) tbVenta.TextChanged += (s, e) => NormalizarTextoDecimal(this.nudValorVenta);

                var tbUnidad = this.nudUnidadValor.Controls.OfType<TextBox>().FirstOrDefault();
                if (tbUnidad != null) tbUnidad.TextChanged += (s, e) => NormalizarTextoDecimal(this.nudUnidadValor);

                // Asegurar que los NumericUpDown muestren 0 al inicio (evita que el Text interno quede vacío)
                try
                {
                    if (this.nudValorCompra.Minimum <= 0 && this.nudValorCompra.Value == 0) this.nudValorCompra.Value = 0m;
                    if (this.nudValorVenta.Minimum <= 0 && this.nudValorVenta.Value == 0) this.nudValorVenta.Value = 0m;
                    if (this.nudUnidadValor.Minimum <= 0 && this.nudUnidadValor.Value == 0) this.nudUnidadValor.Value = 0m;
                }
                catch
                {
                    // Ignorar si no es posible asignar en tiempo de diseño
                }
            }
            catch
            {
                // Ignorar si no se pueden obtener los controles en tiempo de diseño
            }
            // Suscribir eventos para cálculo de valor de venta
            try
            {
                // Calcular sólo al presionar Enter o al perder el foco del control de compra
                this.nudValorCompra.KeyDown += nudValorCompra_KeyDown;
                this.nudValorCompra.Leave += nudValorCompra_Leave;

                // Recalcular si el usuario cambia la selección de impuesto o porcentaje (si ya hay valor de compra)
                // this.cbxImpuesto.SelectedIndexChanged += (s, e) => CalcularValorVentaSiListo();
                this.cbxPorcentajeGanancia.SelectedIndexChanged += (s, e) =>
                {
                    ActualizarEstadoValorVenta();
                    CalcularValorVentaSiListo();
                };

                ValidacionesDecimales.Aplicar(this.nudValorVenta);
                this.nudValorVenta.Leave += (s, e) => ValidarValorVentaManual();
            }
            catch
            {
                // Si no existen los controles en tiempo de diseño, ignorar
            }
        }
        private async void Registro_Articulos_Load(object sender, EventArgs e)
        {
            try
            {
                await cargarConfiguraciones();
                this.cbxEstado.SelectedIndex = 0;

                CargarCombos();

                IdUsuario = Sesion.Id;
            }
            catch (ApiException ex)
            {
                ApiErrorHandler.Mostrar(ex);

                // Opcional: cerrar el formulario si no puede
                // continuar sin las configuraciones.
                this.Close();
            }
        }
        private async Task cargarConfiguraciones()
        {
            this.listaimpuestos = await this.articuloService.ListaImpuestoArticulo();
            this.listaMarcas = await this.articuloService.ListaMarcaArticulo();
            this.listaTipoArticulo = await this.articuloService.ListaTipoArticulo();
            this.listaPorcentajeGanancias = await this.porcentajeService.ListarPorcentajes();
            this.ListaTipoImpuestos = await this.impuestoService.ListarTipoImpuestos();
            this.listaUnidades = await this.unidadService.ListarUnidades();
        }

        private void CargarCombos()
        {
            var porcentajesOrdenados = listaPorcentajeGanancias
                .OrderBy(porcentaje => !EsPorcentajeCero(porcentaje))
                .ToList();

            ConfigurarCombo(
                cbxPorcentajeGanancia,
                porcentajesOrdenados,
                "PorcentajeGanancia",
                porcentajesOrdenados.Select(x => x.PorcentajeGanancia));

            if (cbxPorcentajeGanancia.Items.Count > 0) cbxPorcentajeGanancia.SelectedIndex = 0;

            ConfigurarCombo(
                cbxImpuestos,
                listaimpuestos,
                "Nombre",
                listaimpuestos.Select(x => x.Nombre));

            ConfigurarCombo(
                cbxMarca,
                listaMarcas,
                "Nombre",
                listaMarcas.Select(x => x.Nombre));

            ConfigurarCombo(
                cbxUnidadesMedidaPeso,
                listaUnidades,
                "Nombre",
                listaUnidades.Select(x => x.Nombre));

            ConfigurarCombo(
                cbxTipoArticulo,
                listaTipoArticulo,
                "Nombre",
                listaTipoArticulo.Select(x => x.Nombre));

            lblFecha.Text = DateTime.Now.ToString("dd/MM/yyyy");
            lblUser.Text = Sesion.Usuario;
        }

        private void ConfigurarCombo<T>(
        ComboBox combo,
        object lista,
        string displayMember,
        IEnumerable<T> valores)
        {
            combo.DataSource = lista;
            combo.DisplayMember = displayMember;
            combo.ValueMember = "Id";

            combo.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            combo.AutoCompleteSource = AutoCompleteSource.CustomSource;

            var coleccion = new AutoCompleteStringCollection();

            foreach (var valor in valores)
            {
                if (valor != null)
                {
                    coleccion.Add(
                        valor.ToString()!.ToUpperInvariant());
                }
            }
            combo.AutoCompleteCustomSource = coleccion;
        }

        private void limpiarCombos()
        {
            this.listaMarcas = [];
            this.listaimpuestos = [];
            this.listaTipoArticulo = [];
            this.listaPorcentajeGanancias = [];
            this.listaUnidades = [];
        }
        private async void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtId?.Text))
                {
                    var idArticulo = await this.CrearArticulo();
                    if (idArticulo > 0)
                    {
                        MessageBox.Show($"Artículo creado con éxito con el id: {idArticulo}", "Exito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.artActual.Id = idArticulo;
                        ArticuloDTO artiTemp = this.CargarDatosRelacionados(this.artActual);
                        this.listaArticulos.Add(artiTemp);
                        this.artActual = new ArticuloDTO();
                        this.CargarTabla(this.listaArticulos);
                    }
                    return;
                }
                this.CargarEditarArticuloDTO();
                var editado = await this.EditarArticulo();
                if (editado)
                {
                    MessageBox.Show($"Artículo con el id: {artEditarActual.Id}, editado correctamente", "Exito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ArticuloDTO art = this.mapeos.MapeoArticuloEdionDtoAArticuloDto(artEditarActual);
                    art = this.CargarDatosRelacionados(art);
                    var impuestosArticulo = await this.articuloService.ListaImpuestosArticuloId(art.Id);
                    art.ArticulosImpuestosDTO = impuestosArticulo
                        .Select(impuesto => new ArticuloImpuestoMinDTO
                        {
                            Id = impuesto.Id,
                            IdImpuesto = impuesto.Id,
                            Estado = impuesto.Estado,
                            ImpuestoDTO = impuesto
                        })
                        .ToList();
                    for (int i = 0; i < this.listaArticulos.Count; i++)
                    {
                        DateTime fecha;
                        if (this.listaArticulos[i].Id == art.Id)
                        {
                            fecha = this.listaArticulos[i].FechaCreacion;
                            this.listaArticulos[i] = art;
                            this.listaArticulos[i].FechaCreacion = fecha;
                        }
                    }
                    this.CargarTabla(this.listaArticulos);
                    this.LimpiarFormulario();
                    this.artEditarActual = new ArticuloEdicionDTO();
                }
            }
            catch (ApiException ex)
            {
                ApiErrorHandler.Mostrar(ex);
            }
        }

        private ArticuloDTO CargarDatosRelacionados(ArticuloDTO art)
        {
            if (this.artEditarActual != null)
            {
                art.MarcaDTO = this.listaMarcas.FirstOrDefault(m => m.Id == artEditarActual.IdMarca);
                art.TipoArticuloDTO = this.listaTipoArticulo.FirstOrDefault(t => t.Id == artEditarActual.IdTipoArticulo);
                //art.ImpuestoArticuloDto = this.listaimpuestos.FirstOrDefault(i => i.Id == artEditarActual.IdImpuesto);
                art.PorcentajeDTO = this.listaPorcentajeGanancias.FirstOrDefault(p => p.Id == artEditarActual.IdPorcentajeGanancia);
                art.UnidadMedidaDto = this.listaUnidades.FirstOrDefault(u => u.Id == artEditarActual.IdUnidad);
            }
            else if (this.artActual != null)
            {
                art.MarcaDTO = this.listaMarcas.FirstOrDefault(m => m.Id == artActual.IdMarca);
                art.TipoArticuloDTO = this.listaTipoArticulo.FirstOrDefault(t => t.Id == artActual.IdTipoArticulo);
                //art.ImpuestoArticuloDto = this.listaimpuestos.FirstOrDefault(i => i.Id == artActual.IdImpuesto);
                art.PorcentajeDTO = this.listaPorcentajeGanancias.FirstOrDefault(p => p.Id == artActual.IdPorcentajeGanancia);
                art.UnidadMedidaDto = this.listaUnidades.FirstOrDefault(u => u.Id == artActual.IdUnidad);
            }
            return art;
        }
        private void CargarEditarArticuloDTO()
        {
            this.artEditarActual = new ArticuloEdicionDTO();
            this.artEditarActual.Id = Convert.ToInt32(txtId.Text);
            this.artEditarActual.Nombre = this.txtNombre.Text.ToUpper();
            this.artEditarActual.Descripcion = txtDescripcion.Text.ToUpper();
            this.artEditarActual.ValorCompra = Convert.ToDecimal(nudValorCompra.Value);
            this.artEditarActual.ValorVenta = Convert.ToDecimal(nudValorVenta.Value);
            this.artEditarActual.IdMarca = Convert.ToInt32(cbxMarca.SelectedValue);
            this.artEditarActual.IdTipoArticulo = Convert.ToInt32(cbxTipoArticulo.SelectedValue);
            this.artEditarActual.IdPorcentajeGanancia = Convert.ToInt32(cbxPorcentajeGanancia.SelectedValue);
            this.artEditarActual.IdUnidad = Convert.ToInt32(cbxUnidadesMedidaPeso.SelectedValue);
            this.artEditarActual.UnidadValor = Convert.ToDecimal(nudUnidadValor.Value);
            this.artEditarActual.FechaActualizacion = DateTime.Now;
            this.artEditarActual.Estado = cbxEstado.SelectedIndex == 0 ? true : false;
            this.artEditarActual.Papeleria = false;
            this.artEditarActual.Perecible = chkPerecible.Checked;
            this.artEditarActual.Impuestos = this.dgvImpuestosArticulos.Rows
                .Cast<DataGridViewRow>()
                .Where(r => r.Cells["IdImp"].Value != null)
                .Select(r => Convert.ToInt32(r.Cells["IdImp"].Value))
                .ToList();

        }
        private async Task<bool> EditarArticulo()
        {
            bool resultado = await this.articuloService.EditarArticulo(this.artEditarActual);
            return resultado;
        }

        private async Task<int> CrearArticulo()
        {
            ArticuloCreacionDTO articuloDto = new ArticuloCreacionDTO();
            articuloDto.Descripcion = txtDescripcion.Text.ToUpper();
            articuloDto.IdUsuarioCreador = IdUsuario;
            articuloDto.Nombre = this.txtNombre.Text.ToUpper();
            articuloDto.ValorCompra = Convert.ToDecimal(nudValorCompra.Value);
            articuloDto.ValorVenta = Convert.ToDecimal(nudValorVenta.Value);
            articuloDto.IdMarca = Convert.ToInt32(cbxMarca.SelectedValue);
            articuloDto.IdTipoArticulo = Convert.ToInt32(cbxTipoArticulo.SelectedValue);
            //articuloDto.IdImpuesto = Convert.ToInt32(cbxImpuesto.SelectedValue);
            articuloDto.IdPorcentajeGanancia = Convert.ToInt32(cbxPorcentajeGanancia.SelectedValue);
            articuloDto.IdUnidad = Convert.ToInt32(cbxUnidadesMedidaPeso.SelectedValue);
            articuloDto.Estado = (cbxEstado.SelectedIndex == 0);
            articuloDto.UnidadValor = Convert.ToDecimal(nudUnidadValor.Value);
            articuloDto.FechaCreacion = DateTime.Now;
            articuloDto.Papeleria = false;
            articuloDto.Perecible = chkPerecible.Checked;
            articuloDto.Impuestos = this.dgvImpuestosArticulos.Rows
                .Cast<DataGridViewRow>()
                .Where(r => r.Cells["IdImp"].Value != null)
                .Select(r => Convert.ToInt32(r.Cells["IdImp"].Value))
                .ToList();
            var validator = new ArticuloValidator();
            ValidationResult result = validator.Validate(articuloDto);
            if (!result.IsValid)
            {
                RecorrerErrores(result);
                return 0;
            }
            else
            {
                this.LimpiarFormulario();
                this.artActual = this.mapeos.MapeoArticuloCreacionDtoAArticuloDto(articuloDto);
                this.artActual.ArticulosImpuestosDTO = articuloDto.Impuestos
                    .Select(idImpuesto => this.listaimpuestos.FirstOrDefault(impuesto => impuesto.Id == idImpuesto))
                    .Where(impuesto => impuesto != null)
                    .Select(impuesto => new ArticuloImpuestoMinDTO
                    {
                        IdImpuesto = impuesto.Id,
                        Estado = impuesto.Estado,
                        ImpuestoDTO = impuesto
                    })
                    .ToList();
                return await this.articuloService.CrearArticulo(articuloDto);
            }
        }
        private void RecorrerErrores(ValidationResult result)
        {
            if (result.Errors.Count > 1)
            {
                MessageBox.Show($"Error de Validación, hay campos obligatorios vacios!!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                foreach (var error in result.Errors)
                {
                    MessageBox.Show(error.ErrorMessage, $"Error de Validación, {error.PropertyName}", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void LimpiarFormulario()
        {
            txtId.Clear();
            txtDescripcion.Clear();
            txtNombre.Clear();
            nudValorCompra.Value = 0;
            nudValorVenta.Minimum = 0;
            nudValorVenta.Value = 0;
            nudUnidadValor.Value = 0;
            chkPerecible.Checked = false;
            //if (cbxImpuesto.Items.Count > 0) cbxImpuesto.SelectedIndex = 0;
            if (cbxMarca.Items.Count > 0) cbxMarca.SelectedIndex = 0;
            if (cbxTipoArticulo.Items.Count > 0) cbxTipoArticulo.SelectedIndex = 0;
            if (cbxPorcentajeGanancia.Items.Count > 0) cbxPorcentajeGanancia.SelectedIndex = 0;
            if (cbxUnidadesMedidaPeso.Items.Count > 0) cbxUnidadesMedidaPeso.SelectedIndex = 0;
            this.cbxEstado.SelectedIndex = 0;
            this.dgvImpuestosArticulos.Rows.Clear();
        }

        private async Task<List<ArticuloDTO>> CargarListaArticulos(DateOnly fechaIni, DateOnly fechaFin)
        {
            this.listaArticulos =
            await this.articuloService.ListaArticulos(fechaIni, fechaFin);

            if (this.listaArticulos is null ||
                this.listaArticulos.Count == 0)
            {
                MessageBox.Show(
                    "No existen artículos registrados en ese rango de fechas. " +
                    "Intente cambiando el rango de fechas actual.",
                    "Sin resultados",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return new List<ArticuloDTO>();
            }

            return this.listaArticulos;
        }

        private async void btnBuscar_Click(object sender, EventArgs e)
        {
            this.dgvArticulos.AutoGenerateColumns = false;
            var fechaAnterior = DateOnly.FromDateTime(this.dtpFechaInicial.Value);
            var fechaFin = DateOnly.FromDateTime(this.dtpFechaFinal.Value);
            pro = new ProgressBar();
            pro.Show();
            var listArt = await this.CargarListaArticulos(fechaAnterior, fechaFin);
            pro.Hide();
            this.CargarTabla(listArt);
        }

        private void CalcularImpuestosPorArticulo(IEnumerable<ArticuloDTO> articulos)
        {
            this.impuestosPorArticulo.Clear();

            foreach (var articulo in articulos ?? Enumerable.Empty<ArticuloDTO>())
            {
                decimal totalImpuestos = (articulo.ArticulosImpuestosDTO ?? new List<ArticuloImpuestoMinDTO>())
                    .Where(impuesto => impuesto?.ImpuestoDTO != null)
                    .Sum(impuesto => CalcularImpuestos.Calcular(
                        impuesto.ImpuestoDTO.IdTipoCalculo,
                        articulo.ValorCompra,
                        1m,
                        impuesto.ImpuestoDTO.Valor,
                        this.ListaTipoImpuestos));

                this.impuestosPorArticulo[articulo.Id] = totalImpuestos;
            }
        }

        private void CargarTabla(List<ArticuloDTO> listArt)
        {
            this.dgvArticulos.Rows.Clear();
            if (listArt == null) return;

            this.CalcularImpuestosPorArticulo(listArt);

            foreach (var art in listArt)
            {
                // Seguridad ante propiedades null
                var nombre = art?.Nombre?.ToUpper() ?? string.Empty;
                var descripcion = art?.Descripcion?.ToUpper() ?? string.Empty;
                var perecible = art?.Perecible == true ? "PERECIBLE" : "NO PERECIBLE";

                var marcaId = art?.MarcaDTO?.Id ?? 0;
                var marcaNombre = art?.MarcaDTO?.Nombre?.ToUpper() ?? string.Empty;

                var tipoId = art?.TipoArticuloDTO?.Id ?? 0;
                var tipoNombre = art?.TipoArticuloDTO?.Nombre?.ToUpper() ?? string.Empty;


                var porcentajeId = art?.PorcentajeDTO?.Id ?? 0;
                var porcentajeStr = art?.PorcentajeDTO != null ? art.PorcentajeDTO.PorcentajeGanancia.ToString() : "SIN PORCENTAJE";

                var estado = art?.Estado == true ? "ACTIVO" : "INACTIVO";

                var fechaCreacion = art?.FechaCreacion.ToString("dd/MM/yyyy") ?? string.Empty;
                var fechaActualizacion = art?.FechaActualizacion?.ToString("dd/MM/yyyy") ?? string.Empty;

                var valorCompra = art != null ? art.ValorCompra.ToString("C2", new System.Globalization.CultureInfo("en-US")) : string.Empty;
                var totalImpuestos = art != null && this.impuestosPorArticulo.TryGetValue(art.Id, out var impuestos)
                    ? impuestos
                    : 0m;
                var valorImpuestos = totalImpuestos.ToString("C2", new System.Globalization.CultureInfo("en-US"));
                var precioFinalCompra = art != null
                    ? (art.ValorCompra + totalImpuestos).ToString("C2", new System.Globalization.CultureInfo("en-US"))
                    : string.Empty;
                var valorVenta = art != null ? art.ValorVenta.ToString("C2", new System.Globalization.CultureInfo("en-US")) : string.Empty;

                var unidad = art?.UnidadMedidaDto?.Nombre ?? "SIN UNIDAD DE MEDIDA";
                var unidadValor = art?.UnidadValor.HasValue == true ? art.UnidadValor.Value.ToString().ToUpper() : string.Empty;

                dgvArticulos.Rows.Add(
                    art?.Id ?? 0,
                    nombre,
                    descripcion,
                    perecible,
                    marcaId,
                    marcaNombre,
                    tipoId,
                    tipoNombre,
                    porcentajeId,
                    porcentajeStr,
                    estado,
                    fechaCreacion,
                    fechaActualizacion,
                    valorCompra,
                    valorImpuestos,
                    precioFinalCompra,
                    valorVenta,
                    unidad,
                    unidadValor
                );
            }
        }

        private void txtArticulo_TextChanged(object? sender, EventArgs e)
        {
            string texto = this.txtArticulo.Text.Trim();

            if (string.IsNullOrWhiteSpace(texto))
            {
                this.CargarTabla(this.listaArticulos);
                return;
            }

            var articulosFiltrados = this.listaArticulos.Where(articulo =>
                articulo.Id.ToString().Contains(texto, StringComparison.OrdinalIgnoreCase) ||
                articulo.Nombre?.Contains(texto, StringComparison.OrdinalIgnoreCase) == true ||
                articulo.Descripcion?.Contains(texto, StringComparison.OrdinalIgnoreCase) == true);

            this.CargarTabla(articulosFiltrados.ToList());
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.LimpiarFormulario();
        }

        private async void dgvArticulos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Ignorar clics en encabezados
            if (e.RowIndex < 0)
                return;
            // Validar columna
            if (e.ColumnIndex < 0)
                return;
            if (dgvArticulos.Columns[e.ColumnIndex].Name == "Editar")
            {
                int id = Convert.ToInt32(
                dgvArticulos.Rows[e.RowIndex]
                    .Cells["Id"]
                    .Value);
                this.CargarEditarArticulo(id);
                this.CargarImpuestosArticulo(id);
            }
        }

        private async void CargarImpuestosArticulo(int idArticulo)
        {
            var impuestosArticulo = await this.articuloService.ListaImpuestosArticuloId(idArticulo);
            this.dgvImpuestosArticulos.Rows.Clear();
            foreach (var impuesto in impuestosArticulo)
            {
                this.dgvImpuestosArticulos.Rows.Add(
                    impuesto.Id,
                    impuesto.Nombre?.ToUpper() ?? string.Empty,
                    this.ObtenerNombreTipoCalculo(impuesto.IdTipoCalculo),
                    impuesto.Valor,
                    impuesto.Estado == true ? "ACTIVO" : "INACTIVO"
                );
            }
        }

        private string ObtenerNombreTipoCalculo(int idTipoCalculo)
        {
            return this.ListaTipoImpuestos
                .FirstOrDefault(tipo => tipo.Id == idTipoCalculo)?.TipoCalculo
                ?? string.Empty;
        }

        private void CargarEditarArticulo(int idArticulo)
        {
            ArticuloDTO? articuloActual =
                this.listaArticulos.FirstOrDefault(
                    a => a.Id == idArticulo);

            if (articuloActual == null)
            {
                MessageBox.Show(
                    "No se encontró el artículo seleccionado.",
                    "Artículo no encontrado",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }
            this.txtNombre.Text = articuloActual.Nombre?.ToUpper() ?? string.Empty;
            this.txtDescripcion.Text = articuloActual.Descripcion?.ToUpper() ?? string.Empty;
            this.txtId.Text = articuloActual.Id.ToString();
            this.nudUnidadValor.Value = Convert.ToDecimal(articuloActual.UnidadValor);
            this.nudValorCompra.Value = Convert.ToDecimal(articuloActual.ValorCompra);
            this.dtpCreacion.Value = articuloActual.FechaCreacion;
            this.chkPerecible.Checked = articuloActual.Perecible ?? false;
            this.cbxEstado.SelectedIndex = articuloActual.Estado ? 0 : 1;
            //this.cbxImpuesto.SelectedValue = articuloActual.ImpuestoArticuloDto?.Id ?? 0;
            this.cbxMarca.SelectedValue = articuloActual.MarcaDTO?.Id ?? 0;
            this.cbxTipoArticulo.SelectedValue = articuloActual.TipoArticuloDTO?.Id ?? 0;
            this.cbxPorcentajeGanancia.SelectedValue = articuloActual.PorcentajeDTO?.Id ?? 0;
            this.cbxUnidadesMedidaPeso.SelectedValue = articuloActual.UnidadMedidaDto?.Id ?? 0;
            this.nudValorVenta.Value = Convert.ToDecimal(articuloActual.ValorVenta);
            this.ActualizarEstadoValorVenta();
        }

        private void nudValorCompra_KeyPress(object sender, KeyPressEventArgs e)
        {
            this.ControlAccesoTeclado(sender, e);
        }
        public void ControlAccesoTeclado(object sender, KeyPressEventArgs e)
        {
            // Usamos coma como separador decimal según requisito
            char separadorDecimal = ',';
            var control = sender as NumericUpDown;

            if (control == null)
            {
                e.Handled = true;
                return;
            }

            string textoActual = control.Text ?? string.Empty;

            // Si el usuario presiona punto, lo convertimos a coma
            if (e.KeyChar == '.')
            {
                e.KeyChar = separadorDecimal;
            }

            // Permitimos dígitos y la tecla de retroceso (para borrar)
            if (char.IsDigit(e.KeyChar) || e.KeyChar == (char)Keys.Back)
            {
                e.Handled = false;
                return;
            }

            // Permitimos el separador decimal (coma) solo si no existe ya en el texto
            if (e.KeyChar == separadorDecimal)
            {
                if (textoActual.Contains(separadorDecimal))
                {
                    e.Handled = true; // ya existe separador
                }
                else
                {
                    e.Handled = false; // permitir primera coma
                }
                return;
            }

            // Cualquier otra tecla la bloqueamos
            e.Handled = true;
        }

        private void NormalizarTextoDecimal(NumericUpDown control)
        {
            if (control == null || normalizandoTextoDecimal) return;

            var tb = control.Controls.OfType<TextBox>().FirstOrDefault();
            if (tb == null) return;

            normalizandoTextoDecimal = true;
            try
            {
                string texto = tb.Text ?? string.Empty;
                if (texto == string.Empty) return;

                // Reemplazar puntos por comas
                string normalizado = texto.Replace('.', ',');

                // Si hay más de una coma, conservar solo la primera
                int primeraComa = normalizado.IndexOf(',');
                if (primeraComa >= 0)
                {
                    string antes = normalizado.Substring(0, primeraComa + 1);
                    string despues = normalizado.Substring(primeraComa + 1).Replace(",", string.Empty);
                    normalizado = antes + despues;
                }

                // Si comienza con coma, anteponer 0
                if (normalizado.StartsWith(",")) normalizado = "0" + normalizado;

                // Intentar parsear usando cultura es-ES para la coma
                if (decimal.TryParse(normalizado, System.Globalization.NumberStyles.Number, CultureInfo.GetCultureInfo("es-ES"), out decimal valor))
                {
                    // Ajustar al rango permitido
                    if (valor < control.Minimum) valor = control.Minimum;
                    if (valor > control.Maximum) valor = control.Maximum;
                    // Asignar valor al control (esto actualizará también el Text interno)
                    control.Value = valor;
                }

                // Escribir sólo si el texto realmente cambió; así se evita otro TextChanged innecesario.
                if (tb.Text != normalizado) tb.Text = normalizado;
                tb.SelectionStart = tb.Text.Length;
            }
            finally
            {
                normalizandoTextoDecimal = false;
            }
        }

        // Eventos y lógica para el cálculo del valor de venta
        private void nudValorCompra_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                ActualizarEstadoValorVenta();
                CalcularValorVentaSiListo();
            }
        }

        private void nudValorCompra_Leave(object sender, EventArgs e)
        {
            ActualizarEstadoValorVenta();
            CalcularValorVentaSiListo();
        }

        private bool EsPorcentajeCero()
        {
            return cbxPorcentajeGanancia.SelectedItem is PorcentajeGananciaDTO porcentaje &&
                EsPorcentajeCero(porcentaje);
        }

        private static bool EsPorcentajeCero(PorcentajeGananciaDTO porcentaje)
        {
            return string.Equals(
                porcentaje.PorcentajeGanancia?.Trim(),
                "0 %",
                StringComparison.OrdinalIgnoreCase);
        }

        private void ActualizarEstadoValorVenta()
        {
            bool manual = EsPorcentajeCero();
            nudValorVenta.Enabled = manual;
        }

        private void ValidarValorVentaManual()
        {
            if (!EsPorcentajeCero()) return;

            ActualizarEstadoValorVenta();
            if (nudValorVenta.Value < nudValorVenta.Minimum) nudValorVenta.Value = nudValorVenta.Minimum;
        }

        private void CalcularValorVentaSiListo()
        {
            // Si falta impuesto o porcentaje no hacemos nada y dejamos el valor actual
            if (dgvImpuestosArticulos.Columns == null || cbxPorcentajeGanancia.SelectedValue == null) return;

            DataGridViewRow fila = this.dgvImpuestosArticulos.Rows.Cast<DataGridViewRow>().
                Where(r => !r.IsNewRow).
                FirstOrDefault(r => string.Equals(
                    Convert.ToString(r.Cells["TipoCalculo"]?.Value),
                    "PORCENTAJE",
                    StringComparison.OrdinalIgnoreCase));

            if (fila == null) return;

            object valorIdImpuesto = fila.Cells["IdImp"]?.Value;
            if (valorIdImpuesto == null ||
                !int.TryParse(Convert.ToString(valorIdImpuesto), out int idImpuesto) || idImpuesto <= 0) return;

            if (!int.TryParse(Convert.ToString(cbxPorcentajeGanancia.SelectedValue), out int idPorcentaje) || idPorcentaje <= 0 || EsPorcentajeCero()) return;
            if (nudValorCompra.Value <= 0m) return;

            CalcularValorVenta(idImpuesto, idPorcentaje);
        }

        private void CalcularValorVenta(int idImpuesto, int idPorcentaje)
        {
            try
            {
                decimal valorCompra = nudValorCompra.Value;

                var impuestoObj = listaimpuestos?.FirstOrDefault(x => x.Id == idImpuesto);
                var porcentajeObj = listaPorcentajeGanancias?.FirstOrDefault(x => x.Id == idPorcentaje);

                decimal valorImpuesto = impuestoObj?.Valor ?? 0m;
                decimal valorPorcentaje = porcentajeObj?.Valor ?? 0m;

                // Los valores de impuesto y porcentaje ya vienen en formato decimal (por ejemplo 0.12),
                // por lo que no es necesario normalizarlos.
                //decimal valorImpuestoCompra = valorCompra;

                decimal valorImpuestoCompra = valorCompra * valorImpuesto;
                decimal valorCompraFinal = valorCompra + valorImpuestoCompra;
                decimal valorPorcentajeAplicado = valorCompraFinal * valorPorcentaje;
                decimal valorVenta = valorCompraFinal + valorPorcentajeAplicado;

                valorVenta = Math.Round(valorVenta, 2);
                if (valorVenta > nudValorVenta.Maximum) valorVenta = nudValorVenta.Maximum;
                if (valorVenta < nudValorVenta.Minimum) valorVenta = nudValorVenta.Minimum;

                nudValorVenta.Value = valorVenta;
            }
            catch
            {
                // Comportamiento silencioso: no modificamos nudValorVenta
            }
        }

        /// <summary>
        /// Calcula y asigna el ValorVenta para cada artículo que viene desde el Excel
        /// usando las listas cargadas de impuestos y porcentajes.
        /// </summary>
        /// <param name="articulos">Lista de artículos leídos desde Excel</param>
       /* private void calcularvalorVentaarticulosExcel(List<ArticuloCreacionDTO> articulos)
        {
            if (articulos == null || articulos.Count == 0) return;

            foreach (var art in articulos)
            {
                try
                {
                    decimal impuesto = 0m;
                    var imp = 0;//this.listaimpuestos?.FirstOrDefault(x => x.Id == art.IdImpuesto);
                    //if (imp != null) impuesto = imp.ValorImpuesto;
                    var impuestoObj = this.listaimpuestos?.Where(x => art.Impuestos.Contains(x.Id)).ToList();
                    var impIva = impuestoObj?.FirstOrDefault(tp => tp.IdTipoCalculo.ToUpper() == "PORCENTAJE");
                    if (impIva != null) impuesto = 0;
                    impuesto = impIva?.Valor ?? 0m;
                    decimal valorImpuesto = art.ValorCompra * impuesto;
                    decimal valorCompraFin = art.ValorCompra + valorImpuesto;

                    decimal porcentaje = 0m;
                    if (art.IdPorcentajeGanancia.HasValue)
                    {
                        var por = this.listaPorcentajeGanancias?.FirstOrDefault(x => x.Id == art.IdPorcentajeGanancia.Value);
                        if (por != null) porcentaje = por.Valor;
                    }

                    decimal valorPorcentaje = valorCompraFin * porcentaje;
                    decimal valorVenta = valorCompraFin + valorPorcentaje;

                    // Mantener consistencia con el cálculo de la UI: redondeo a 2 decimales
                    art.ValorVenta = Math.Round(valorVenta, 2);
                }
                catch
                {
                    // Ignorar errores en cálculo de un artículo concreto y dejar ValorVenta por defecto
                }
            }
        }*/

        private void nudValorVenta_KeyPress(object sender, KeyPressEventArgs e)
        {
            this.ControlAccesoTeclado(sender, e);
        }

        private void nudUnidadValor_KeyPress(object sender, KeyPressEventArgs e)
        {
            this.ControlAccesoTeclado(sender, e);
        }

        private async void btnAbrirArchivo_Click(object sender, EventArgs e)
        {
            if (ofdArticulos.ShowDialog() != DialogResult.OK)
                return;

            lblArchivo.Text = ofdArticulos.FileName;
            try
            {
                // Leer Excel
                var (sheet, sharedStrings) =
                    this.procesarExcel.LeerExcel(ofdArticulos.FileName);

                var articulosExcel =
                    this.procesarExcel.LeerShetArticulo(
                        sheet,
                        sharedStrings,
                        this.IdUsuario);

                if (articulosExcel == null || !articulosExcel.Any())
                {
                    MessageBox.Show(
                        "El archivo seleccionado no contiene artículos para importar.",
                        "Archivo vacío",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                using var articulosConfiguracion = new ArticulosConfiguracion(
                    articulosExcel,
                    this.listaMarcas,
                    this.listaTipoArticulo,
                    this.listaPorcentajeGanancias,
                    this.listaUnidades,
                    this.listaimpuestos,
                    this.articuloService,
                    this.IdUsuario);

                articulosConfiguracion.StartPosition = FormStartPosition.CenterScreen;
                articulosConfiguracion.ShowDialog(this);

                if (articulosConfiguracion.ArticulosGuardados)
                {
                    var fechaAnterior = DateOnly.FromDateTime(this.dtpFechaInicial.Value);
                    var fechaFin = DateOnly.FromDateTime(this.dtpFechaFinal.Value);
                    var articulosActualizados = await this.CargarListaArticulos(fechaAnterior, fechaFin);
                    this.CargarTabla(articulosActualizados);

                    MessageBox.Show(
                        "Artículos registrados correctamente.",
                        "Proceso completado",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            catch (ApiException ex)
            {
                ApiErrorHandler.Mostrar(ex);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Ocurrió un error al procesar el archivo Excel.\n\n{ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async Task RegistrarArticulosExcel(List<ArticuloCreacionDTO> articulosExcel)
        {
            pro = new ProgressBar();
            pro.Show();
            try
            {
                bool resp =
                    await this.EnviarArticulosBd(articulosExcel);

                if (resp)
                {
                    MessageBox.Show(
                        "Artículos registrados correctamente.",
                        "Proceso completado",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    return;
                }

                MessageBox.Show(
                    "No fue posible registrar los artículos.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            finally
            {
                pro?.Hide();
                pro?.Dispose();
                pro = null;
            }
        }

        private async Task<bool> EnviarArticulosBd(List<ArticuloCreacionDTO> articulos)
        {
            return await articuloService.CrearArticuloLista(articulos);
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

        private void btnAgregarDatosConfiguraciones_Click(object sender, EventArgs e)
        {
            IMarcaService marcaService = this.marcaService;
            ITiposArticulosService tipoArticuloService = this.tipoArticuloService;
            IImpuestoService impuestoService = this.impuestoService;
            IPorcentajeService porcentajeService = this.porcentajeService;
            IUnidadService unidadService = this.unidadService;
            DatosConfiguraciones datConf = new DatosConfiguraciones(marcaService, tipoArticuloService, impuestoService, porcentajeService, unidadService);
            datConf.StartPosition = FormStartPosition.CenterScreen;
            datConf.ShowDialog();
        }

        private async void btnRecargarDatosConfiguraciones_Click(object sender, EventArgs e)
        {
            pro = new ProgressBar();
            pro.Show();
            try
            {
                await this.cargarConfiguraciones();
                CargarCombos();
                MessageBox.Show(
                    "Datos de configuración recargados correctamente.",
                    "Aviso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (ApiException ex)
            {
                ApiErrorHandler.Mostrar(ex);
            }
            finally
            {
                pro.Hide();
                pro.Dispose();
                pro = null;
            }
        }

        private void dgvCodsArticulos_KeyPress(object sender, KeyPressEventArgs e)
        {
            var control = sender as NumericUpDown;
            string textoActual = control.Text;
            // Permitimos dígitos, el separador decimal y la tecla de retroceso (para borrar)
            if (char.IsDigit(e.KeyChar) || e.KeyChar == (char)Keys.Back || char.IsLetter(e.KeyChar))
            {
                // Permitimos la tecla
                e.Handled = true;
            }
        }

        private void cbxPorcentajeGanancia_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cbxImpuestos_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void CargarTablaImpuesto(ImpuestoDTO impuesto)
        {
            if (this.ComprobartImpuesto(impuesto.Id))
            {
                return;
            }

            dgvImpuestosArticulos.Rows.Add(
                impuesto.Id,
                impuesto.Nombre,
                this.ObtenerNombreTipoCalculo(impuesto.IdTipoCalculo),
                impuesto.Valor,
                impuesto.Estado == true ? "ACTIVO" : "INACTIVO"
            );
        }

        private void dgvImpuestosArticulos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;
            // Validar columna
            if (e.ColumnIndex < 0)
                return;
            if (dgvImpuestosArticulos.Columns[e.ColumnIndex].Name == "QuitarImp")
            {
                dgvImpuestosArticulos.Rows.RemoveAt(e.RowIndex);
            }
        }

        private bool ComprobartImpuesto(int idImpuesto)
        {
            var existe = this.dgvImpuestosArticulos.Rows.Cast<DataGridViewRow>()
                .Any(row => Convert.ToInt32(row.Cells["IdImp"].Value) == idImpuesto);

            return existe;
        }

        private void btnAgregarImpuesto_Click(object sender, EventArgs e)
        {
            if (this.cbxImpuestos.SelectedIndex < 0 ||
           this.cbxImpuestos.SelectedValue is not int valor)
            {
                return;
            }

            ImpuestoDTO? impuesto =
                this.listaimpuestos.FirstOrDefault(imp => imp.Id == valor);

            if (impuesto != null)
            {
                this.CargarTablaImpuesto(impuesto);
            }

        }
    }
}
