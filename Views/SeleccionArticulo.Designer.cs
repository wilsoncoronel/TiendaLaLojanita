namespace TiendaLaLojanita.Views
{
    partial class SeleccionArticulo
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
            dgvArticulos = new DataGridView();
            Id = new DataGridViewTextBoxColumn();
            Articulo = new DataGridViewTextBoxColumn();
            Marca = new DataGridViewTextBoxColumn();
            Unidad = new DataGridViewTextBoxColumn();
            Medida = new DataGridViewTextBoxColumn();
            Lote = new DataGridViewTextBoxColumn();
            Codigo = new DataGridViewTextBoxColumn();
            Stock = new DataGridViewTextBoxColumn();
            CostoUnitario = new DataGridViewTextBoxColumn();
            Caducidad = new DataGridViewTextBoxColumn();
            Seleccionar = new DataGridViewCheckBoxColumn();
            txtArticuloBusqueda = new TextBox();
            label1 = new Label();
            btnBuscar = new Button();
            btnAgregar = new Button();
            btnCerrar = new Button();
            label2 = new Label();
            txtArticulosSeleccionados = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dgvArticulos).BeginInit();
            SuspendLayout();
            // 
            // dgvArticulos
            // 
            dgvArticulos.AllowUserToAddRows = false;
            dgvArticulos.AllowUserToOrderColumns = true;
            dgvArticulos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvArticulos.Columns.AddRange(new DataGridViewColumn[] { Id, Articulo, Marca, Unidad, Medida, Lote, Codigo, Stock, CostoUnitario, Caducidad, Seleccionar });
            dgvArticulos.Location = new Point(12, 48);
            dgvArticulos.Name = "dgvArticulos";
            dgvArticulos.Size = new Size(1045, 216);
            dgvArticulos.TabIndex = 0;
            dgvArticulos.CellValueChanged += dgvArticulos_CellValueChanged;
            dgvArticulos.CurrentCellDirtyStateChanged += dgvArticulos_CurrentCellDirtyStateChanged;
            // 
            // Id
            // 
            Id.HeaderText = "Id";
            Id.Name = "Id";
            Id.ReadOnly = true;
            // 
            // Articulo
            // 
            Articulo.HeaderText = "Articulo";
            Articulo.Name = "Articulo";
            Articulo.ReadOnly = true;
            // 
            // Marca
            // 
            Marca.HeaderText = "Marca";
            Marca.Name = "Marca";
            Marca.ReadOnly = true;
            // 
            // Unidad
            // 
            Unidad.HeaderText = "Unidad";
            Unidad.Name = "Unidad";
            Unidad.ReadOnly = true;
            // 
            // Medida
            // 
            Medida.HeaderText = "Medida";
            Medida.Name = "Medida";
            Medida.ReadOnly = true;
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
            // Stock
            // 
            Stock.HeaderText = "Stock";
            Stock.Name = "Stock";
            Stock.ReadOnly = true;
            // 
            // CostoUnitario
            // 
            CostoUnitario.HeaderText = "Costo unitario";
            CostoUnitario.Name = "CostoUnitario";
            CostoUnitario.ReadOnly = true;
            // 
            // Caducidad
            // 
            Caducidad.HeaderText = "Caducidad";
            Caducidad.Name = "Caducidad";
            Caducidad.ReadOnly = true;
            // 
            // Seleccionar
            // 
            Seleccionar.HeaderText = "Seleccionar";
            Seleccionar.Name = "Seleccionar";
            Seleccionar.Resizable = DataGridViewTriState.True;
            Seleccionar.SortMode = DataGridViewColumnSortMode.Automatic;
            // 
            // txtArticuloBusqueda
            // 
            txtArticuloBusqueda.Location = new Point(70, 15);
            txtArticuloBusqueda.Name = "txtArticuloBusqueda";
            txtArticuloBusqueda.Size = new Size(410, 23);
            txtArticuloBusqueda.TabIndex = 1;
            txtArticuloBusqueda.TextChanged += txtArticuloBusqueda_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 18);
            label1.Name = "label1";
            label1.Size = new Size(52, 15);
            label1.TabIndex = 2;
            label1.Text = "Artículo:";
            // 
            // btnBuscar
            // 
            btnBuscar.Image = Properties.Resources.lupa_min;
            btnBuscar.Location = new Point(486, 9);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(107, 33);
            btnBuscar.TabIndex = 3;
            btnBuscar.UseVisualStyleBackColor = true;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // btnAgregar
            // 
            btnAgregar.Location = new Point(790, 270);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(131, 39);
            btnAgregar.TabIndex = 4;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = true;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // btnCerrar
            // 
            btnCerrar.Location = new Point(927, 270);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(131, 39);
            btnCerrar.TabIndex = 5;
            btnCerrar.Text = "Cerrar";
            btnCerrar.UseVisualStyleBackColor = true;
            btnCerrar.Click += btnCerrar_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(790, 15);
            label2.Name = "label2";
            label2.Size = new Size(108, 15);
            label2.TabIndex = 6;
            label2.Text = "Cantidad Artículos:";
            // 
            // txtArticulosSeleccionados
            // 
            txtArticulosSeleccionados.Enabled = false;
            txtArticulosSeleccionados.Location = new Point(904, 12);
            txtArticulosSeleccionados.Name = "txtArticulosSeleccionados";
            txtArticulosSeleccionados.Size = new Size(100, 23);
            txtArticulosSeleccionados.TabIndex = 7;
            txtArticulosSeleccionados.Text = "0";
            // 
            // SeleccionArticulo
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1070, 321);
            Controls.Add(txtArticulosSeleccionados);
            Controls.Add(label2);
            Controls.Add(btnCerrar);
            Controls.Add(btnAgregar);
            Controls.Add(btnBuscar);
            Controls.Add(label1);
            Controls.Add(txtArticuloBusqueda);
            Controls.Add(dgvArticulos);
            Name = "SeleccionArticulo";
            Text = "SeleccionArticulo";
            Load += SeleccionArticulo_Load;
            ((System.ComponentModel.ISupportInitialize)dgvArticulos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvArticulos;
        private TextBox txtArticuloBusqueda;
        private Label label1;
        private Button btnBuscar;
        private DataGridViewTextBoxColumn Id;
        private DataGridViewTextBoxColumn Articulo;
        private DataGridViewTextBoxColumn Marca;
        private DataGridViewTextBoxColumn Unidad;
        private DataGridViewTextBoxColumn Medida;
        private DataGridViewTextBoxColumn Lote;
        private DataGridViewTextBoxColumn Codigo;
        private DataGridViewTextBoxColumn Stock;
        private DataGridViewTextBoxColumn CostoUnitario;
        private DataGridViewTextBoxColumn Caducidad;
        private DataGridViewCheckBoxColumn Seleccionar;
        private Button btnAgregar;
        private Button btnCerrar;
        private Label label2;
        private TextBox txtArticulosSeleccionados;
    }
}