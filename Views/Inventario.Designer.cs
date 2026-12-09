namespace TiendaLaLojanita.Views
{
    partial class Inventario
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Inventario));
            groupBox3 = new GroupBox();
            btbBuscarInv = new Button();
            dgvInventario = new DataGridView();
            IdInventario = new DataGridViewTextBoxColumn();
            Creacion = new DataGridViewTextBoxColumn();
            IdTransaccion = new DataGridViewTextBoxColumn();
            Transaccion = new DataGridViewTextBoxColumn();
            Referencia = new DataGridViewTextBoxColumn();
            Reversar = new DataGridViewImageColumn();
            dtpFechaFin = new DateTimePicker();
            dtpFechaInicio = new DateTimePicker();
            label3 = new Label();
            label2 = new Label();
            dgvDetallesInventario = new DataGridView();
            IdArticulo = new DataGridViewTextBoxColumn();
            Articulo = new DataGridViewTextBoxColumn();
            Descripcion = new DataGridViewTextBoxColumn();
            Cantidad = new DataGridViewTextBoxColumn();
            ValorCompra = new DataGridViewTextBoxColumn();
            Papeleria = new DataGridViewTextBoxColumn();
            FechaIngreso = new DataGridViewTextBoxColumn();
            FechaExpiracion = new DataGridViewTextBoxColumn();
            Lote = new DataGridViewTextBoxColumn();
            Codigo = new DataGridViewTextBoxColumn();
            Estado = new DataGridViewTextBoxColumn();
            Eliminar = new DataGridViewImageColumn();
            ofdArchivos = new OpenFileDialog();
            groupBox4 = new GroupBox();
            lblFecha = new Label();
            lblUser = new Label();
            btnCancelar = new Button();
            btnGenerarCodigoArticulo = new Button();
            btnRegistroAjustesInventario = new Button();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvInventario).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvDetallesInventario).BeginInit();
            groupBox4.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(btbBuscarInv);
            groupBox3.Controls.Add(dgvInventario);
            groupBox3.Controls.Add(dtpFechaFin);
            groupBox3.Controls.Add(dtpFechaInicio);
            groupBox3.Controls.Add(label3);
            groupBox3.Controls.Add(label2);
            groupBox3.Controls.Add(dgvDetallesInventario);
            groupBox3.Location = new Point(7, 91);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(1621, 405);
            groupBox3.TabIndex = 2;
            groupBox3.TabStop = false;
            groupBox3.Text = "Ingresos Inventario";
            // 
            // btbBuscarInv
            // 
            btbBuscarInv.Image = (Image)resources.GetObject("btbBuscarInv.Image");
            btbBuscarInv.Location = new Point(823, 23);
            btbBuscarInv.Name = "btbBuscarInv";
            btbBuscarInv.Size = new Size(100, 38);
            btbBuscarInv.TabIndex = 10;
            btbBuscarInv.UseVisualStyleBackColor = true;
            btbBuscarInv.Click += btbBuscarInv_Click;
            // 
            // dgvInventario
            // 
            dgvInventario.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvInventario.Columns.AddRange(new DataGridViewColumn[] { IdInventario, Creacion, IdTransaccion, Transaccion, Referencia, Reversar });
            dgvInventario.Location = new Point(5, 70);
            dgvInventario.Name = "dgvInventario";
            dgvInventario.Size = new Size(648, 328);
            dgvInventario.TabIndex = 9;
            dgvInventario.CellClick += dgvInventario_CellClick;
            // 
            // IdInventario
            // 
            IdInventario.HeaderText = "Id";
            IdInventario.Name = "IdInventario";
            IdInventario.ReadOnly = true;
            // 
            // Creacion
            // 
            Creacion.HeaderText = "Creación";
            Creacion.Name = "Creacion";
            Creacion.ReadOnly = true;
            // 
            // IdTransaccion
            // 
            IdTransaccion.HeaderText = "IdTransaccion";
            IdTransaccion.Name = "IdTransaccion";
            IdTransaccion.Visible = false;
            // 
            // Transaccion
            // 
            Transaccion.HeaderText = "Transacción";
            Transaccion.Name = "Transaccion";
            Transaccion.ReadOnly = true;
            // 
            // Referencia
            // 
            Referencia.HeaderText = "Referencia";
            Referencia.Name = "Referencia";
            // 
            // Reversar
            // 
            Reversar.HeaderText = "Reversar";
            Reversar.Image = Properties.Resources.resize;
            Reversar.Name = "Reversar";
            // 
            // dtpFechaFin
            // 
            dtpFechaFin.Format = DateTimePickerFormat.Short;
            dtpFechaFin.Location = new Point(519, 31);
            dtpFechaFin.Name = "dtpFechaFin";
            dtpFechaFin.Size = new Size(285, 23);
            dtpFechaFin.TabIndex = 6;
            // 
            // dtpFechaInicio
            // 
            dtpFechaInicio.Format = DateTimePickerFormat.Short;
            dtpFechaInicio.Location = new Point(102, 31);
            dtpFechaInicio.Name = "dtpFechaInicio";
            dtpFechaInicio.Size = new Size(238, 23);
            dtpFechaInicio.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(428, 35);
            label3.Name = "label3";
            label3.Size = new Size(60, 15);
            label3.TabIndex = 4;
            label3.Text = "Fecha Fin:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(6, 35);
            label2.Name = "label2";
            label2.Size = new Size(73, 15);
            label2.TabIndex = 3;
            label2.Text = "Fecha Inicio:";
            // 
            // dgvDetallesInventario
            // 
            dgvDetallesInventario.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDetallesInventario.Columns.AddRange(new DataGridViewColumn[] { IdArticulo, Articulo, Descripcion, Cantidad, ValorCompra, Papeleria, FechaIngreso, FechaExpiracion, Lote, Codigo, Estado, Eliminar });
            dgvDetallesInventario.Location = new Point(663, 70);
            dgvDetallesInventario.Name = "dgvDetallesInventario";
            dgvDetallesInventario.Size = new Size(945, 328);
            dgvDetallesInventario.TabIndex = 2;
            // 
            // IdArticulo
            // 
            IdArticulo.HeaderText = "Id";
            IdArticulo.Name = "IdArticulo";
            IdArticulo.ReadOnly = true;
            // 
            // Articulo
            // 
            Articulo.HeaderText = "Artículo";
            Articulo.Name = "Articulo";
            Articulo.ReadOnly = true;
            // 
            // Descripcion
            // 
            Descripcion.HeaderText = "Descripcion";
            Descripcion.Name = "Descripcion";
            // 
            // Cantidad
            // 
            Cantidad.HeaderText = "Cantidad";
            Cantidad.Name = "Cantidad";
            // 
            // ValorCompra
            // 
            ValorCompra.HeaderText = "Valor Compra";
            ValorCompra.Name = "ValorCompra";
            // 
            // Papeleria
            // 
            Papeleria.HeaderText = "Papeleria";
            Papeleria.Name = "Papeleria";
            Papeleria.ReadOnly = true;
            // 
            // FechaIngreso
            // 
            FechaIngreso.HeaderText = "Ingreso";
            FechaIngreso.Name = "FechaIngreso";
            // 
            // FechaExpiracion
            // 
            FechaExpiracion.HeaderText = "Expiracion";
            FechaExpiracion.Name = "FechaExpiracion";
            // 
            // Lote
            // 
            Lote.HeaderText = "Lote";
            Lote.Name = "Lote";
            // 
            // Codigo
            // 
            Codigo.HeaderText = "Codigo";
            Codigo.Name = "Codigo";
            // 
            // Estado
            // 
            Estado.HeaderText = "Estado";
            Estado.Name = "Estado";
            // 
            // Eliminar
            // 
            Eliminar.HeaderText = "Eliminar";
            Eliminar.Image = (Image)resources.GetObject("Eliminar.Image");
            Eliminar.Name = "Eliminar";
            // 
            // ofdArchivos
            // 
            ofdArchivos.FileName = "Inventario";
            ofdArchivos.Filter = "Archivos Excel (*.xlsx)|*.xlsx";
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(lblFecha);
            groupBox4.Controls.Add(lblUser);
            groupBox4.Location = new Point(1335, 3);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(293, 82);
            groupBox4.TabIndex = 2;
            groupBox4.TabStop = false;
            groupBox4.Text = "Usuario Actual";
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.Location = new Point(19, 52);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(0, 15);
            lblFecha.TabIndex = 3;
            // 
            // lblUser
            // 
            lblUser.AutoSize = true;
            lblUser.Location = new Point(14, 22);
            lblUser.Name = "lblUser";
            lblUser.Size = new Size(0, 15);
            lblUser.TabIndex = 2;
            // 
            // btnCancelar
            // 
            btnCancelar.Image = Properties.Resources.cancelar_resize;
            btnCancelar.Location = new Point(381, 12);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(181, 68);
            btnCancelar.TabIndex = 4;
            btnCancelar.UseVisualStyleBackColor = true;
            // 
            // btnGenerarCodigoArticulo
            // 
            btnGenerarCodigoArticulo.Image = Properties.Resources.inventario;
            btnGenerarCodigoArticulo.Location = new Point(194, 12);
            btnGenerarCodigoArticulo.Name = "btnGenerarCodigoArticulo";
            btnGenerarCodigoArticulo.Size = new Size(181, 68);
            btnGenerarCodigoArticulo.TabIndex = 6;
            btnGenerarCodigoArticulo.UseVisualStyleBackColor = true;
            btnGenerarCodigoArticulo.Click += btnGenerarCodigoArticulo_Click;
            // 
            // btnRegistroAjustesInventario
            // 
            btnRegistroAjustesInventario.Image = Properties.Resources.ajustes_inventario;
            btnRegistroAjustesInventario.Location = new Point(7, 12);
            btnRegistroAjustesInventario.Name = "btnRegistroAjustesInventario";
            btnRegistroAjustesInventario.Size = new Size(181, 68);
            btnRegistroAjustesInventario.TabIndex = 7;
            btnRegistroAjustesInventario.UseVisualStyleBackColor = true;
            btnRegistroAjustesInventario.Click += btnRegistroAjustesInventario_Click;
            // 
            // Inventario
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1637, 499);
            Controls.Add(btnRegistroAjustesInventario);
            Controls.Add(btnGenerarCodigoArticulo);
            Controls.Add(btnCancelar);
            Controls.Add(groupBox4);
            Controls.Add(groupBox3);
            Name = "Inventario";
            Text = "Inventario";
            Load += Inventario_Load;
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvInventario).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvDetallesInventario).EndInit();
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private GroupBox groupBox3;
        private Label label3;
        private Label label2;
        private DataGridView dgvDetallesInventario;
        private DateTimePicker dtpFechaFin;
        private DateTimePicker dtpFechaInicio;
        private ComboBox cbxTransaccion;
        private Label label6;
        private OpenFileDialog ofdArchivos;
        private GroupBox groupBox4;
        private DataGridView dgvInventario;
        private Button btnGuardar;
        private Button btnCancelar;
        private Button btbBuscarInv;
        private Button btnExistenciasInventario;
        private GroupBox groupBox5;
        private ComboBox cbxReportes;
        private DateTimePicker dtpFechaResumen;
        private DataGridViewTextBoxColumn IdInventario;
        private DataGridViewTextBoxColumn Creacion;
        private DataGridViewTextBoxColumn IdTransaccion;
        private DataGridViewTextBoxColumn Transaccion;
        private DataGridViewTextBoxColumn Referencia;
        private DataGridViewImageColumn Reversar;
        private DataGridViewTextBoxColumn IdArticulo;
        private DataGridViewTextBoxColumn Articulo;
        private DataGridViewTextBoxColumn Descripcion;
        private DataGridViewTextBoxColumn Cantidad;
        private DataGridViewTextBoxColumn ValorCompra;
        private DataGridViewTextBoxColumn Papeleria;
        private DataGridViewTextBoxColumn FechaIngreso;
        private DataGridViewTextBoxColumn FechaExpiracion;
        private DataGridViewTextBoxColumn Lote;
        private DataGridViewTextBoxColumn Codigo;
        private DataGridViewTextBoxColumn Estado;
        private DataGridViewImageColumn Eliminar;
        private Button btnGenerarCodigoArticulo;
        private Button btnRegistroAjustesInventario;
        private Label lblFecha;
        private Label lblUser;
    }
}