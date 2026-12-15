using System.ComponentModel;
using TiendaLaLojanita.Models.DTO;
using TiendaLaLojanita.Models.Interfaces;
using TiendaLaLojanita.Utilidad;

namespace TiendaLaLojanita.Views
{
    public partial class DashBoard : Form, ISesionReceptor
    {
        private readonly IAlertasInventarioService _alertasService;
        private readonly Button _btnActualizar = new();
        private readonly Label _lblEstado = new();
        private readonly Label _lblStockVacio = new();
        private readonly Label _lblProximosVacio = new();
        private readonly Label _lblCaducadosVacio = new();
        private bool _cargando;
        private bool _hayDatos;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public SesionDTO Sesion { get; set; }

        public DashBoard(IAlertasInventarioService alertasService)
        {
            _alertasService = alertasService;
            InitializeComponent();
            ConfigurarInterfaz();
            Load += DashBoard_Load;
        }

        private async void DashBoard_Load(object? sender, EventArgs e)
        {
            lblFechaIngreso.Text = DateTime.Now.ToString("dd/MM/yyyy");
            lblUsuario.Text = Sesion.Usuario;
            await ActualizarResumen();
        }

        private void ConfigurarInterfaz()
        {
            lblStock.Text = "—";
            lblArticulosPorCaducar.Text = "—";
            lblArticuloCaducados.Text = "—";
            label4.Text = "Lotes próximos a caducar";

            panel2.Dock = DockStyle.Fill;

            _btnActualizar.Text = "Actualizar";
            _btnActualizar.AutoSize = true;
            _btnActualizar.Click += async (_, _) => await ActualizarResumen();
            _lblEstado.AutoSize = true;
            _lblEstado.Margin = new Padding(12, 8, 0, 0);
            _lblEstado.Text = "Alertas aún no consultadas.";

            var acciones = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                WrapContents = false
            };
            acciones.Controls.Add(_btnActualizar);
            acciones.Controls.Add(_lblEstado);

            ConfigurarStock();
            ConfigurarCaducidad(dgvArticulosProximosCaducar);
            ConfigurarCaducidad(dgvArticulosCaducados);
            groupBox3.ForeColor = Color.DarkRed;
            PrepararGrupo(groupBox1, dgvArticulosStockBajo, _lblStockVacio);
            PrepararGrupo(groupBox2, dgvArticulosProximosCaducar, _lblProximosVacio);
            PrepararGrupo(groupBox3, dgvArticulosCaducados, _lblCaducadosVacio);

            var encabezado = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1
            };
            encabezado.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            encabezado.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 210));
            gbUsuario.Dock = DockStyle.Fill;
            encabezado.Controls.Add(panel2, 0, 0);
            encabezado.Controls.Add(gbUsuario, 1, 0);

            var distribucion = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 5,
                Padding = new Padding(12),
                AutoScroll = true,
                AutoScrollMinSize = new Size(960, 600)
            };
            distribucion.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            distribucion.RowStyles.Add(new RowStyle(SizeType.Absolute, 146));
            distribucion.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
            for (int i = 0; i < 3; i++)
                distribucion.RowStyles.Add(new RowStyle(SizeType.Percent, 100F / 3F));

            panel1.Controls.Clear();
            distribucion.Controls.Add(encabezado, 0, 0);
            distribucion.Controls.Add(acciones, 0, 1);
            distribucion.Controls.Add(groupBox1, 0, 2);
            distribucion.Controls.Add(groupBox2, 0, 3);
            distribucion.Controls.Add(groupBox3, 0, 4);
            panel1.Controls.Add(distribucion);
            panel1.Dock = DockStyle.Fill;
        }

        private void ConfigurarStock()
        {
            ConfigurarGrid(dgvArticulosStockBajo);
            AgregarColumna(dgvArticulosStockBajo, nameof(AlertaStockDTO.NombreArticulo), "Artículo");
            AgregarColumna(dgvArticulosStockBajo, nameof(AlertaStockDTO.StockDisponible), "Stock disponible");
            AgregarColumna(dgvArticulosStockBajo, nameof(AlertaStockDTO.StockMinimo), "Stock mínimo");
        }

        private static void ConfigurarCaducidad(DataGridView grid)
        {
            ConfigurarGrid(grid);
            AgregarColumna(grid, nameof(AlertaCaducidadDTO.NombreArticulo), "Artículo");
            AgregarColumna(grid, nameof(AlertaCaducidadDTO.IdLote), "Id lote");
            AgregarColumna(grid, nameof(AlertaCaducidadDTO.NumeroLote), "Número de lote");
            AgregarColumna(grid, nameof(AlertaCaducidadDTO.CantidadDisponible), "Cantidad disponible");
            AgregarColumna(grid, nameof(AlertaCaducidadDTO.FechaExpiracion), "Fecha de expiración", "dd/MM/yyyy");
            AgregarColumna(grid, nameof(AlertaCaducidadDTO.DiasRestantes), "Días restantes");
        }

        private static void ConfigurarGrid(DataGridView grid)
        {
            grid.AutoGenerateColumns = false;
            grid.Columns.Clear();
            grid.Dock = DockStyle.Fill;
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.RowHeadersVisible = false;
        }

        private static void AgregarColumna(DataGridView grid, string propiedad, string titulo, string? formato = null)
        {
            var columna = new DataGridViewTextBoxColumn
            {
                Name = propiedad,
                DataPropertyName = propiedad,
                HeaderText = titulo,
                MinimumWidth = 80
            };
            if (formato != null)
                columna.DefaultCellStyle.Format = formato;
            grid.Columns.Add(columna);
        }

        private static void PrepararGrupo(GroupBox grupo, DataGridView grid, Label estadoVacio)
        {
            grupo.Dock = DockStyle.Fill;
            estadoVacio.AutoSize = true;
            estadoVacio.Text = "Sin datos cargados.";
            var contenido = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2 };
            contenido.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            contenido.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            contenido.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            grupo.Controls.Clear();
            contenido.Controls.Add(grid, 0, 0);
            contenido.Controls.Add(estadoVacio, 0, 1);
            grupo.Controls.Add(contenido);
        }

        private async Task ActualizarResumen()
        {
            if (_cargando) return;

            _cargando = true;
            _btnActualizar.Enabled = false;
            _lblEstado.Text = "Cargando alertas de inventario...";
            Cursor = Cursors.WaitCursor;
            try
            {
                var resumen = await _alertasService.ObtenerResumen();
                if (IsDisposed || Disposing) return;

                dgvArticulosStockBajo.DataSource = resumen.StockBajo;
                dgvArticulosProximosCaducar.DataSource = resumen.ProximosACaducar;
                dgvArticulosCaducados.DataSource = resumen.Caducados;
                lblStock.Text = resumen.TotalStockBajo.ToString();
                lblArticulosPorCaducar.Text = resumen.TotalProximosACaducar.ToString();
                lblArticuloCaducados.Text = resumen.TotalCaducados.ToString();
                _lblStockVacio.Text = resumen.StockBajo.Count == 0 ? "No hay artículos con stock bajo." : string.Empty;
                _lblProximosVacio.Text = resumen.ProximosACaducar.Count == 0 ? "No hay lotes próximos a caducar." : string.Empty;
                _lblCaducadosVacio.Text = resumen.Caducados.Count == 0 ? "No hay lotes caducados." : string.Empty;
                _hayDatos = true;
                _lblEstado.Text = "Alertas actualizadas.";
            }
            catch (ApiException ex)
            {
                if (IsDisposed || Disposing) return;
                _lblEstado.Text = _hayDatos
                    ? "No se pudieron actualizar las alertas. Se muestran los datos anteriores."
                    : "No se pudieron cargar las alertas.";
                ApiErrorHandler.Mostrar(ex);
            }
            finally
            {
                _cargando = false;
                if (!IsDisposed && !Disposing)
                {
                    _btnActualizar.Enabled = true;
                    Cursor = Cursors.Default;
                }
            }
        }

        private void DashBoard_Load_1(object sender, EventArgs e)
        {

        }
    }
}
