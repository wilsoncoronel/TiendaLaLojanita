using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using TiendaLaLojanita.Models.DTO;
using TiendaLaLojanita.Models.Interfaces;
using TiendaLaLojanita.Utilidad;

namespace TiendaLaLojanita.Views
{
    public partial class FrmPrincipal : Form
    {

        private List<PermisosRolDTO> PermisosRol;
        private readonly IServiceProvider serviceProvider;
        private SesionDTO sesion;
        private readonly Dictionary<string, Form> formulariosAbiertos = new();
        private Panel panelAviso = null!;
        private Label textoAviso = null!;
        private Button cerrarAviso = null!;
        private System.Windows.Forms.Timer temporizadorAviso = null!;
        private bool alertasConsultadas;

        public FrmPrincipal(List<PermisosRolDTO> permisosRol, IServiceProvider serviceProvider, SesionDTO sesion)
        {
            InitializeComponent();
            PermisosRol = permisosRol;
            this.serviceProvider = serviceProvider;
            this.CargarListaPermisosTabControl();
            this.WindowState = FormWindowState.Maximized;
            this.sesion = sesion;
            ConfigurarAviso();
            Shown += FrmPrincipal_Shown;
        }

        private void ConfigurarAviso()
        {
            components ??= new Container();
            temporizadorAviso = new System.Windows.Forms.Timer(components) { Interval = 10000 };
            temporizadorAviso.Tick += (_, _) => OcultarAviso();

            panelAviso = new Panel
            {
                BackColor = Color.FromArgb(45, 54, 49),
                Visible = false,
                AccessibleName = "Aviso de inventario"
            };
            textoAviso = new Label
            {
                AutoSize = true,
                ForeColor = Color.White,
                Margin = new Padding(0, 0, 12, 0)
            };
            cerrarAviso = new Button
            {
                Text = "Cerrar aviso",
                AutoSize = true,
                AccessibleName = "Cerrar aviso de inventario"
            };
            cerrarAviso.Click += (_, _) => OcultarAviso();
            var contenido = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(12)
            };
            contenido.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            contenido.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            contenido.Controls.Add(textoAviso, 0, 0);
            contenido.Controls.Add(cerrarAviso, 1, 0);
            panelAviso.Controls.Add(contenido);
            Controls.Add(panelAviso);
            Resize += (_, _) => PosicionarAviso();
        }

        private async void FrmPrincipal_Shown(object? sender, EventArgs e)
        {
            if (alertasConsultadas) return;
            alertasConsultadas = true;
            try
            {
                var servicio = serviceProvider.GetRequiredService<IAlertasInventarioService>();
                var resumen = await servicio.ObtenerResumen();
                if (IsDisposed || Disposing) return;

                var categorias = new List<string>();
                if (resumen.TotalStockBajo > 0)
                    categorias.Add($"{resumen.TotalStockBajo} {(resumen.TotalStockBajo == 1 ? "artículo" : "artículos")} con stock bajo");
                if (resumen.TotalProximosACaducar > 0)
                    categorias.Add($"{resumen.TotalProximosACaducar} {(resumen.TotalProximosACaducar == 1 ? "lote próximo" : "lotes próximos")} a caducar");
                if (resumen.TotalCaducados > 0)
                    categorias.Add($"{resumen.TotalCaducados} {(resumen.TotalCaducados == 1 ? "lote caducado" : "lotes caducados")}");

                if (categorias.Count > 0)
                    MostrarAviso("Alertas de inventario: " + string.Join("; ", categorias) + ".");
            }
            catch (ApiException ex)
            {
                if (!IsDisposed && !Disposing)
                    MostrarAviso("No se pudieron consultar las alertas de inventario. " + ex.Message);
            }
        }

        private void MostrarAviso(string mensaje)
        {
            temporizadorAviso.Stop();
            textoAviso.Text = mensaje;
            PosicionarAviso();
            panelAviso.Visible = true;
            panelAviso.BringToFront();
            temporizadorAviso.Start();
        }

        private void PosicionarAviso()
        {
            int ancho = Math.Max(1, Math.Min(700, ClientSize.Width - 24));
            int anchoTexto = Math.Max(1, ancho - cerrarAviso.PreferredSize.Width - 48);
            textoAviso.MaximumSize = new Size(anchoTexto, 0);
            panelAviso.Width = ancho;
            panelAviso.Height = Math.Max(cerrarAviso.PreferredSize.Height, textoAviso.GetPreferredSize(new Size(anchoTexto, 0)).Height) + 24;
            panelAviso.Location = new Point(
                Math.Max(0, (ClientSize.Width - ancho) / 2),
                Math.Max(0, btnCerrar.Top - panelAviso.Height - 8));
        }

        private void OcultarAviso()
        {
            temporizadorAviso.Stop();
            panelAviso.Visible = false;
        }

        private void CargarListaPermisosTabControl()
        {
            tabControl1.TabPages.Clear();
            foreach (var item in PermisosRol)
            {
                TabPage tab = new TabPage(item.Menu.Nombre);
                tab.Tag = item.Menu.Nombre;
                tabControl1.TabPages.Add(tab);
            }
        }

        private void tabControl1_Selected(object sender, TabControlEventArgs e)
        {
            if (e.Action != TabControlAction.Selected) return;
            string nombreFormulario = e.TabPage.Tag?.ToString();
            if (string.IsNullOrEmpty(nombreFormulario)) return;
            CargarFomrularioEnTab(e.TabPage, nombreFormulario);

        }
        private void CargarFomrularioEnTab(TabPage tab, string nombreFormulario)
        {
            if (tab.Controls.Count > 0) return;
            if (formulariosAbiertos.ContainsKey(nombreFormulario))
            {
                var frmExistente = formulariosAbiertos[nombreFormulario];
                if (frmExistente != null && !frmExistente.IsDisposed)
                {
                    tab.Controls.Add(frmExistente);
                    frmExistente.TopLevel = false;
                    frmExistente.FormBorderStyle = FormBorderStyle.None;
                    frmExistente.Dock = DockStyle.Fill;
                    frmExistente.BringToFront();
                    frmExistente.Show();
                    frmExistente.Refresh();
                    return;
                }
            }
            Type tipoFormulario = Type.GetType($"TiendaLaLojanita.Views.{nombreFormulario}, TiendaLaLojanita");

            if (tipoFormulario == null)
            {
                MessageBox.Show("No se encontro el formulario: " + nombreFormulario);
                return;
            }

            var frm = serviceProvider.GetService(tipoFormulario) as Form;
            
            if (frm == null)
            {
                MessageBox.Show("No se pudo crear el formulario: " + nombreFormulario);
                return;
            }
            if(frm is ISesionReceptor receptor)
            {
                receptor.Sesion = this.sesion;
            }
            frm.TopLevel = false;
            frm.FormBorderStyle = FormBorderStyle.None;
            frm.Dock = DockStyle.Fill;

            tab.Controls.Add(frm);
            frm.BringToFront();
            frm.Show();
            frm.Refresh();
            tab.Invalidate();
            tab.Update();
            formulariosAbiertos[nombreFormulario] = frm;
        }


        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void FrmPrincipal_Load(object sender, EventArgs e)
        {

        }
    }
}
