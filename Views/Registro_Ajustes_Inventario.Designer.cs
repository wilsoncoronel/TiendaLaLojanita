namespace TiendaLaLojanita.Views
{
    partial class Registro_Ajustes_Inventario
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Registro_Ajustes_Inventario));
            groupBox1 = new GroupBox();
            dtpFechaReversion = new DateTimePicker();
            cbxEstadoAjuste = new ComboBox();
            dtpFechaCreacion = new DateTimePicker();
            txtMotivoAjuste = new TextBox();
            cbxTransaccionAjuste = new ComboBox();
            txtIdAjuste = new TextBox();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            groupBox2 = new GroupBox();
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            btnRecargarArticulos = new Button();
            btnSeleccionArticulos = new Button();
            btnBuscarArticulo = new Button();
            groupBox3 = new GroupBox();
            txtTotales = new TextBox();
            dgvImpuestos = new DataGridView();
            Impuestos = new DataGridViewTextBoxColumn();
            Valores = new DataGridViewTextBoxColumn();
            label8 = new Label();
            txtArticuloBusqueda = new TextBox();
            label7 = new Label();
            dgvDetallesAjuste = new DataGridView();
            Id = new DataGridViewTextBoxColumn();
            Lote = new DataGridViewTextBoxColumn();
            Codigo = new DataGridViewTextBoxColumn();
            Articulo = new DataGridViewTextBoxColumn();
            FechaExpiracion = new DataGridViewTextBoxColumn();
            Cantidad = new DataGridViewTextBoxColumn();
            ValorCompra = new DataGridViewTextBoxColumn();
            Quitar = new DataGridViewImageColumn();
            tabPage2 = new TabPage();
            dgvAjustes = new DataGridView();
            IdAjsute = new DataGridViewTextBoxColumn();
            IdTransaccion = new DataGridViewTextBoxColumn();
            Transaccion = new DataGridViewTextBoxColumn();
            Creador = new DataGridViewTextBoxColumn();
            Motivo = new DataGridViewTextBoxColumn();
            Creacion = new DataGridViewTextBoxColumn();
            IdEstado = new DataGridViewTextBoxColumn();
            Estado = new DataGridViewTextBoxColumn();
            Reversion = new DataGridViewTextBoxColumn();
            Ver = new DataGridViewImageColumn();
            Reversar = new DataGridViewImageColumn();
            btnBuscar = new Button();
            dtpFinal = new DateTimePicker();
            dtpInicio = new DateTimePicker();
            label10 = new Label();
            label9 = new Label();
            btnGuardar = new Button();
            btnCancelar = new Button();
            folderBrowserDialog1 = new FolderBrowserDialog();
            toolTip1 = new ToolTip(components);
            btnLimpiarFormulario = new Button();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvImpuestos).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvDetallesAjuste).BeginInit();
            tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAjustes).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(dtpFechaReversion);
            groupBox1.Controls.Add(cbxEstadoAjuste);
            groupBox1.Controls.Add(dtpFechaCreacion);
            groupBox1.Controls.Add(txtMotivoAjuste);
            groupBox1.Controls.Add(cbxTransaccionAjuste);
            groupBox1.Controls.Add(txtIdAjuste);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(530, 199);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Datos Ajustes Inventario";
            // 
            // dtpFechaReversion
            // 
            dtpFechaReversion.Enabled = false;
            dtpFechaReversion.Location = new Point(92, 157);
            dtpFechaReversion.Name = "dtpFechaReversion";
            dtpFechaReversion.Size = new Size(233, 23);
            dtpFechaReversion.TabIndex = 11;
            toolTip1.SetToolTip(dtpFechaReversion, "Fecha de la reversión");
            // 
            // cbxEstadoAjuste
            // 
            cbxEstadoAjuste.FormattingEnabled = true;
            cbxEstadoAjuste.Location = new Point(91, 130);
            cbxEstadoAjuste.Name = "cbxEstadoAjuste";
            cbxEstadoAjuste.Size = new Size(201, 23);
            cbxEstadoAjuste.TabIndex = 10;
            toolTip1.SetToolTip(cbxEstadoAjuste, "Estado del ajuste");
            // 
            // dtpFechaCreacion
            // 
            dtpFechaCreacion.Location = new Point(90, 102);
            dtpFechaCreacion.Name = "dtpFechaCreacion";
            dtpFechaCreacion.Size = new Size(235, 23);
            dtpFechaCreacion.TabIndex = 9;
            toolTip1.SetToolTip(dtpFechaCreacion, "Fecha de creacion del ajuste");
            // 
            // txtMotivoAjuste
            // 
            txtMotivoAjuste.Location = new Point(92, 73);
            txtMotivoAjuste.Name = "txtMotivoAjuste";
            txtMotivoAjuste.Size = new Size(427, 23);
            txtMotivoAjuste.TabIndex = 8;
            toolTip1.SetToolTip(txtMotivoAjuste, "Motivo del ajuste de inventario");
            // 
            // cbxTransaccionAjuste
            // 
            cbxTransaccionAjuste.FormattingEnabled = true;
            cbxTransaccionAjuste.Location = new Point(93, 48);
            cbxTransaccionAjuste.Name = "cbxTransaccionAjuste";
            cbxTransaccionAjuste.Size = new Size(199, 23);
            cbxTransaccionAjuste.TabIndex = 7;
            toolTip1.SetToolTip(cbxTransaccionAjuste, "Tipo de transacción de ajuste");
            // 
            // txtIdAjuste
            // 
            txtIdAjuste.Enabled = false;
            txtIdAjuste.Location = new Point(94, 20);
            txtIdAjuste.Name = "txtIdAjuste";
            txtIdAjuste.Size = new Size(100, 23);
            txtIdAjuste.TabIndex = 6;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(10, 163);
            label6.Name = "label6";
            label6.Size = new Size(61, 15);
            label6.TabIndex = 5;
            label6.Text = "Reversión:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(10, 133);
            label5.Name = "label5";
            label5.Size = new Size(50, 15);
            label5.TabIndex = 4;
            label5.Text = "Estado*:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(10, 108);
            label4.Name = "label4";
            label4.Size = new Size(62, 15);
            label4.TabIndex = 3;
            label4.Text = "Creación*:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(10, 81);
            label3.Name = "label3";
            label3.Size = new Size(53, 15);
            label3.TabIndex = 2;
            label3.Text = "Motivo*:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(10, 51);
            label2.Name = "label2";
            label2.Size = new Size(77, 15);
            label2.TabIndex = 1;
            label2.Text = "Transacción*:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(10, 20);
            label1.Name = "label1";
            label1.Size = new Size(20, 15);
            label1.TabIndex = 0;
            label1.Text = "Id:";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(tabControl1);
            groupBox2.Location = new Point(12, 217);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(1241, 283);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Detalle Ajustes";
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Location = new Point(4, 12);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(1231, 265);
            tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(btnRecargarArticulos);
            tabPage1.Controls.Add(btnSeleccionArticulos);
            tabPage1.Controls.Add(btnBuscarArticulo);
            tabPage1.Controls.Add(groupBox3);
            tabPage1.Controls.Add(txtArticuloBusqueda);
            tabPage1.Controls.Add(label7);
            tabPage1.Controls.Add(dgvDetallesAjuste);
            tabPage1.Location = new Point(4, 24);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(1223, 237);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Detalles";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // btnRecargarArticulos
            // 
            btnRecargarArticulos.Image = (Image)resources.GetObject("btnRecargarArticulos.Image");
            btnRecargarArticulos.Location = new Point(741, 7);
            btnRecargarArticulos.Name = "btnRecargarArticulos";
            btnRecargarArticulos.Size = new Size(77, 33);
            btnRecargarArticulos.TabIndex = 14;
            toolTip1.SetToolTip(btnRecargarArticulos, "Recargar Artículos");
            btnRecargarArticulos.UseVisualStyleBackColor = true;
            btnRecargarArticulos.Click += btnRecargarArticulos_Click;
            // 
            // btnSeleccionArticulos
            // 
            btnSeleccionArticulos.Image = Properties.Resources.articulos_min;
            btnSeleccionArticulos.Location = new Point(660, 6);
            btnSeleccionArticulos.Name = "btnSeleccionArticulos";
            btnSeleccionArticulos.Size = new Size(75, 34);
            btnSeleccionArticulos.TabIndex = 13;
            toolTip1.SetToolTip(btnSeleccionArticulos, "Selección de artículos");
            btnSeleccionArticulos.UseVisualStyleBackColor = true;
            btnSeleccionArticulos.Click += btnSeleccionArticulos_Click;
            // 
            // btnBuscarArticulo
            // 
            btnBuscarArticulo.Image = Properties.Resources.lupa_min;
            btnBuscarArticulo.Location = new Point(569, 6);
            btnBuscarArticulo.Name = "btnBuscarArticulo";
            btnBuscarArticulo.Size = new Size(85, 33);
            btnBuscarArticulo.TabIndex = 11;
            toolTip1.SetToolTip(btnBuscarArticulo, "Buscar artículos");
            btnBuscarArticulo.UseVisualStyleBackColor = true;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(txtTotales);
            groupBox3.Controls.Add(dgvImpuestos);
            groupBox3.Controls.Add(label8);
            groupBox3.Location = new Point(835, 6);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(354, 223);
            groupBox3.TabIndex = 12;
            groupBox3.TabStop = false;
            groupBox3.Text = "Totales";
            // 
            // txtTotales
            // 
            txtTotales.Enabled = false;
            txtTotales.Location = new Point(192, 195);
            txtTotales.Name = "txtTotales";
            txtTotales.Size = new Size(144, 23);
            txtTotales.TabIndex = 6;
            // 
            // dgvImpuestos
            // 
            dgvImpuestos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvImpuestos.Columns.AddRange(new DataGridViewColumn[] { Impuestos, Valores });
            dgvImpuestos.Location = new Point(15, 22);
            dgvImpuestos.Name = "dgvImpuestos";
            dgvImpuestos.Size = new Size(321, 161);
            dgvImpuestos.TabIndex = 4;
            // 
            // Impuestos
            // 
            Impuestos.HeaderText = "Impuestos";
            Impuestos.Name = "Impuestos";
            Impuestos.ReadOnly = true;
            // 
            // Valores
            // 
            Valores.HeaderText = "Valores";
            Valores.Name = "Valores";
            Valores.ReadOnly = true;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(127, 198);
            label8.Name = "label8";
            label8.Size = new Size(42, 15);
            label8.TabIndex = 5;
            label8.Text = "TOTAL:";
            // 
            // txtArticuloBusqueda
            // 
            txtArticuloBusqueda.Location = new Point(72, 13);
            txtArticuloBusqueda.Name = "txtArticuloBusqueda";
            txtArticuloBusqueda.PlaceholderText = "Artículo/Código/Lote/Id";
            txtArticuloBusqueda.Size = new Size(494, 23);
            txtArticuloBusqueda.TabIndex = 10;
            txtArticuloBusqueda.KeyDown += txtArticuloBusqueda_KeyDown;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(14, 16);
            label7.Name = "label7";
            label7.Size = new Size(52, 15);
            label7.TabIndex = 9;
            label7.Text = "Artículo:";
            // 
            // dgvDetallesAjuste
            // 
            dgvDetallesAjuste.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDetallesAjuste.Columns.AddRange(new DataGridViewColumn[] { Id, Lote, Codigo, Articulo, FechaExpiracion, Cantidad, ValorCompra, Quitar });
            dgvDetallesAjuste.Location = new Point(6, 46);
            dgvDetallesAjuste.Name = "dgvDetallesAjuste";
            dgvDetallesAjuste.Size = new Size(812, 183);
            dgvDetallesAjuste.TabIndex = 8;
            // 
            // Id
            // 
            Id.HeaderText = "Id";
            Id.Name = "Id";
            Id.ReadOnly = true;
            // 
            // Lote
            // 
            Lote.HeaderText = "Lote";
            Lote.Name = "Lote";
            Lote.ReadOnly = true;
            // 
            // Codigo
            // 
            Codigo.HeaderText = "Codigo";
            Codigo.Name = "Codigo";
            Codigo.ReadOnly = true;
            // 
            // Articulo
            // 
            Articulo.HeaderText = "Artículo";
            Articulo.Name = "Articulo";
            Articulo.ReadOnly = true;
            // 
            // FechaExpiracion
            // 
            FechaExpiracion.HeaderText = "Expiración";
            FechaExpiracion.Name = "FechaExpiracion";
            FechaExpiracion.ReadOnly = true;
            // 
            // Cantidad
            // 
            Cantidad.HeaderText = "Cantidad";
            Cantidad.Name = "Cantidad";
            // 
            // ValorCompra
            // 
            ValorCompra.HeaderText = "ValorCompra";
            ValorCompra.Name = "ValorCompra";
            ValorCompra.ReadOnly = true;
            // 
            // Quitar
            // 
            Quitar.HeaderText = "Quitar";
            Quitar.Image = Properties.Resources._3687412_edit;
            Quitar.Name = "Quitar";
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(dgvAjustes);
            tabPage2.Controls.Add(btnBuscar);
            tabPage2.Controls.Add(dtpFinal);
            tabPage2.Controls.Add(dtpInicio);
            tabPage2.Controls.Add(label10);
            tabPage2.Controls.Add(label9);
            tabPage2.Location = new Point(4, 24);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(1223, 237);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Lista Ajustes";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // dgvAjustes
            // 
            dgvAjustes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAjustes.Columns.AddRange(new DataGridViewColumn[] { IdAjsute, IdTransaccion, Transaccion, Creador, Motivo, Creacion, IdEstado, Estado, Reversion, Ver, Reversar });
            dgvAjustes.Location = new Point(9, 40);
            dgvAjustes.Name = "dgvAjustes";
            dgvAjustes.Size = new Size(1122, 191);
            dgvAjustes.TabIndex = 5;
            dgvAjustes.CellClick += dgvAjustes_CellClick;
            // 
            // IdAjsute
            // 
            IdAjsute.HeaderText = "Id";
            IdAjsute.Name = "IdAjsute";
            // 
            // IdTransaccion
            // 
            IdTransaccion.HeaderText = "IdTransaccion";
            IdTransaccion.Name = "IdTransaccion";
            IdTransaccion.ReadOnly = true;
            IdTransaccion.Visible = false;
            // 
            // Transaccion
            // 
            Transaccion.HeaderText = "Transacción";
            Transaccion.Name = "Transaccion";
            Transaccion.ReadOnly = true;
            // 
            // Creador
            // 
            Creador.HeaderText = "Creador";
            Creador.Name = "Creador";
            Creador.ReadOnly = true;
            // 
            // Motivo
            // 
            Motivo.HeaderText = "Motivo";
            Motivo.Name = "Motivo";
            Motivo.ReadOnly = true;
            // 
            // Creacion
            // 
            Creacion.HeaderText = "Creación";
            Creacion.Name = "Creacion";
            Creacion.ReadOnly = true;
            // 
            // IdEstado
            // 
            IdEstado.HeaderText = "IdEstado";
            IdEstado.Name = "IdEstado";
            IdEstado.ReadOnly = true;
            IdEstado.Visible = false;
            // 
            // Estado
            // 
            Estado.HeaderText = "Estado";
            Estado.Name = "Estado";
            Estado.ReadOnly = true;
            // 
            // Reversion
            // 
            Reversion.HeaderText = "Reversión";
            Reversion.Name = "Reversion";
            Reversion.ReadOnly = true;
            // 
            // Ver
            // 
            Ver.HeaderText = "Ver";
            Ver.Image = Properties.Resources.ver;
            Ver.Name = "Ver";
            // 
            // Reversar
            // 
            Reversar.HeaderText = "Reversar";
            Reversar.Image = Properties.Resources.resize;
            Reversar.Name = "Reversar";
            // 
            // btnBuscar
            // 
            btnBuscar.Image = Properties.Resources.lupa_min;
            btnBuscar.Location = new Point(599, 3);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(98, 36);
            btnBuscar.TabIndex = 4;
            btnBuscar.UseVisualStyleBackColor = true;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // dtpFinal
            // 
            dtpFinal.Location = new Point(393, 11);
            dtpFinal.Name = "dtpFinal";
            dtpFinal.Size = new Size(200, 23);
            dtpFinal.TabIndex = 3;
            // 
            // dtpInicio
            // 
            dtpInicio.Location = new Point(88, 11);
            dtpInicio.Name = "dtpInicio";
            dtpInicio.Size = new Size(200, 23);
            dtpInicio.TabIndex = 2;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(307, 17);
            label10.Name = "label10";
            label10.Size = new Size(69, 15);
            label10.TabIndex = 1;
            label10.Text = "Fecha Final:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(9, 17);
            label9.Name = "label9";
            label9.Size = new Size(73, 15);
            label9.TabIndex = 0;
            label9.Text = "Fecha Inicio:";
            // 
            // btnGuardar
            // 
            btnGuardar.Image = Properties.Resources._4856668_resize;
            btnGuardar.Location = new Point(1121, 12);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(132, 59);
            btnGuardar.TabIndex = 2;
            toolTip1.SetToolTip(btnGuardar, "Guardar Ajuste");
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Image = Properties.Resources.cancelar_resize1;
            btnCancelar.Location = new Point(1121, 76);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(132, 59);
            btnCancelar.TabIndex = 3;
            toolTip1.SetToolTip(btnCancelar, "Cancelar y limpiar formulario");
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click_1;
            // 
            // btnLimpiarFormulario
            // 
            btnLimpiarFormulario.Image = Properties.Resources.clear;
            btnLimpiarFormulario.Location = new Point(1121, 142);
            btnLimpiarFormulario.Name = "btnLimpiarFormulario";
            btnLimpiarFormulario.Size = new Size(132, 59);
            btnLimpiarFormulario.TabIndex = 4;
            toolTip1.SetToolTip(btnLimpiarFormulario, "Guardar Ajuste");
            btnLimpiarFormulario.UseVisualStyleBackColor = true;
            btnLimpiarFormulario.Click += btnLimpiarFormulario_Click;
            // 
            // Registro_Ajustes_Inventario
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1265, 512);
            Controls.Add(btnLimpiarFormulario);
            Controls.Add(btnCancelar);
            Controls.Add(btnGuardar);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "Registro_Ajustes_Inventario";
            Text = "Registro_Ajustes_Inventario";
            Load += Registro_Ajustes_Inventario_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvImpuestos).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvDetallesAjuste).EndInit();
            tabPage2.ResumeLayout(false);
            tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAjustes).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Label label2;
        private Label label1;
        private DateTimePicker dtpFechaReversion;
        private ComboBox cbxEstadoAjuste;
        private DateTimePicker dtpFechaCreacion;
        private TextBox txtMotivoAjuste;
        private ComboBox cbxTransaccionAjuste;
        private TextBox txtIdAjuste;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private GroupBox groupBox2;
        private Button btnGuardar;
        private Button btnCancelar;
        private TabControl tabControl1;
        private TabPage tabPage1;
        private Button btnBuscarArticulo;
        private GroupBox groupBox3;
        private TextBox txtTotales;
        private DataGridView dgvImpuestos;
        private DataGridViewTextBoxColumn Impuestos;
        private DataGridViewTextBoxColumn Valores;
        private Label label8;
        private TextBox txtArticuloBusqueda;
        private Label label7;
        private DataGridView dgvDetallesAjuste;
        private TabPage tabPage2;
        private DateTimePicker dtpFinal;
        private DateTimePicker dtpInicio;
        private Label label10;
        private Label label9;
        private DataGridView dgvAjustes;
        private Button btnBuscar;
        private FolderBrowserDialog folderBrowserDialog1;
        private DataGridViewTextBoxColumn Id;
        private DataGridViewTextBoxColumn Lote;
        private DataGridViewTextBoxColumn Codigo;
        private DataGridViewTextBoxColumn Articulo;
        private DataGridViewTextBoxColumn FechaExpiracion;
        private DataGridViewTextBoxColumn Cantidad;
        private DataGridViewTextBoxColumn ValorCompra;
        private DataGridViewImageColumn Quitar;
        private DataGridViewTextBoxColumn IdAjsute;
        private DataGridViewTextBoxColumn IdTransaccion;
        private DataGridViewTextBoxColumn Transaccion;
        private DataGridViewTextBoxColumn Creador;
        private DataGridViewTextBoxColumn Motivo;
        private DataGridViewTextBoxColumn Creacion;
        private DataGridViewTextBoxColumn IdEstado;
        private DataGridViewTextBoxColumn Estado;
        private DataGridViewTextBoxColumn Reversion;
        private DataGridViewImageColumn Ver;
        private DataGridViewImageColumn Reversar;
        private Button btnSeleccionArticulos;
        private Button btnRecargarArticulos;
        private ToolTip toolTip1;
        private Button btnLimpiarFormulario;
    }
}