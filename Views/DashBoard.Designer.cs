namespace TiendaLaLojanita.Views
{
    partial class DashBoard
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
            panel1 = new Panel();
            gbUsuario = new GroupBox();
            lblFechaIngreso = new Label();
            lblUsuario = new Label();
            groupBox3 = new GroupBox();
            dgvArticulosCaducados = new DataGridView();
            IdArtCad = new DataGridViewTextBoxColumn();
            ArtNom = new DataGridViewTextBoxColumn();
            ArtLot = new DataGridViewTextBoxColumn();
            ArtCad = new DataGridViewTextBoxColumn();
            groupBox2 = new GroupBox();
            dgvArticulosProximosCaducar = new DataGridView();
            IdArt = new DataGridViewTextBoxColumn();
            ArticuloNombre = new DataGridViewTextBoxColumn();
            Lote = new DataGridViewTextBoxColumn();
            Caducidad = new DataGridViewTextBoxColumn();
            groupBox1 = new GroupBox();
            dgvArticulosStockBajo = new DataGridView();
            IdArticulo = new DataGridViewTextBoxColumn();
            Articulo = new DataGridViewTextBoxColumn();
            Stock = new DataGridViewTextBoxColumn();
            Minimo = new DataGridViewTextBoxColumn();
            panel2 = new Panel();
            label5 = new Label();
            label6 = new Label();
            lblArticuloCaducados = new Label();
            pictureBox3 = new PictureBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            lblArticulosPorCaducar = new Label();
            lblStock = new Label();
            pictureBox2 = new PictureBox();
            pictureBox1 = new PictureBox();
            panel1.SuspendLayout();
            gbUsuario.SuspendLayout();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvArticulosCaducados).BeginInit();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvArticulosProximosCaducar).BeginInit();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvArticulosStockBajo).BeginInit();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel1.BackColor = Color.Honeydew;
            panel1.Controls.Add(gbUsuario);
            panel1.Controls.Add(groupBox3);
            panel1.Controls.Add(groupBox2);
            panel1.Controls.Add(groupBox1);
            panel1.Controls.Add(panel2);
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1296, 546);
            panel1.TabIndex = 0;
            // 
            // gbUsuario
            // 
            gbUsuario.Controls.Add(lblFechaIngreso);
            gbUsuario.Controls.Add(lblUsuario);
            gbUsuario.Location = new Point(1085, 3);
            gbUsuario.Name = "gbUsuario";
            gbUsuario.Size = new Size(200, 89);
            gbUsuario.TabIndex = 4;
            gbUsuario.TabStop = false;
            gbUsuario.Text = "Datos Usuario";
            // 
            // lblFechaIngreso
            // 
            lblFechaIngreso.AutoSize = true;
            lblFechaIngreso.Location = new Point(19, 56);
            lblFechaIngreso.Name = "lblFechaIngreso";
            lblFechaIngreso.Size = new Size(0, 15);
            lblFechaIngreso.TabIndex = 1;
            // 
            // lblUsuario
            // 
            lblUsuario.AutoSize = true;
            lblUsuario.Location = new Point(19, 26);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(0, 15);
            lblUsuario.TabIndex = 0;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(dgvArticulosCaducados);
            groupBox3.Location = new Point(12, 350);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(575, 174);
            groupBox3.TabIndex = 3;
            groupBox3.TabStop = false;
            groupBox3.Text = "Lotes caducados";
            // 
            // dgvArticulosCaducados
            // 
            dgvArticulosCaducados.AllowUserToAddRows = false;
            dgvArticulosCaducados.AllowUserToDeleteRows = false;
            dgvArticulosCaducados.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvArticulosCaducados.Columns.AddRange(new DataGridViewColumn[] { IdArtCad, ArtNom, ArtLot, ArtCad });
            dgvArticulosCaducados.Location = new Point(5, 17);
            dgvArticulosCaducados.Name = "dgvArticulosCaducados";
            dgvArticulosCaducados.ReadOnly = true;
            dgvArticulosCaducados.Size = new Size(561, 148);
            dgvArticulosCaducados.TabIndex = 0;
            // 
            // IdArtCad
            // 
            IdArtCad.HeaderText = "Id";
            IdArtCad.Name = "IdArtCad";
            IdArtCad.ReadOnly = true;
            // 
            // ArtNom
            // 
            ArtNom.HeaderText = "Articulo";
            ArtNom.Name = "ArtNom";
            ArtNom.ReadOnly = true;
            // 
            // ArtLot
            // 
            ArtLot.HeaderText = "Lote";
            ArtLot.Name = "ArtLot";
            ArtLot.ReadOnly = true;
            // 
            // ArtCad
            // 
            ArtCad.HeaderText = "Caducidad";
            ArtCad.Name = "ArtCad";
            ArtCad.ReadOnly = true;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(dgvArticulosProximosCaducar);
            groupBox2.Location = new Point(613, 158);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(575, 174);
            groupBox2.TabIndex = 2;
            groupBox2.TabStop = false;
            groupBox2.Text = "Lotes próximos a caducar";
            // 
            // dgvArticulosProximosCaducar
            // 
            dgvArticulosProximosCaducar.AllowUserToAddRows = false;
            dgvArticulosProximosCaducar.AllowUserToDeleteRows = false;
            dgvArticulosProximosCaducar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvArticulosProximosCaducar.Columns.AddRange(new DataGridViewColumn[] { IdArt, ArticuloNombre, Lote, Caducidad });
            dgvArticulosProximosCaducar.Location = new Point(5, 17);
            dgvArticulosProximosCaducar.Name = "dgvArticulosProximosCaducar";
            dgvArticulosProximosCaducar.ReadOnly = true;
            dgvArticulosProximosCaducar.Size = new Size(561, 148);
            dgvArticulosProximosCaducar.TabIndex = 0;
            // 
            // IdArt
            // 
            IdArt.HeaderText = "Id";
            IdArt.Name = "IdArt";
            IdArt.ReadOnly = true;
            // 
            // ArticuloNombre
            // 
            ArticuloNombre.HeaderText = "Articulo";
            ArticuloNombre.Name = "ArticuloNombre";
            ArticuloNombre.ReadOnly = true;
            // 
            // Lote
            // 
            Lote.HeaderText = "Lote";
            Lote.Name = "Lote";
            Lote.ReadOnly = true;
            // 
            // Caducidad
            // 
            Caducidad.HeaderText = "Caducidad";
            Caducidad.Name = "Caducidad";
            Caducidad.ReadOnly = true;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(dgvArticulosStockBajo);
            groupBox1.Location = new Point(13, 162);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(574, 182);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Artículos con stock bajo";
            // 
            // dgvArticulosStockBajo
            // 
            dgvArticulosStockBajo.AllowUserToAddRows = false;
            dgvArticulosStockBajo.AllowUserToDeleteRows = false;
            dgvArticulosStockBajo.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvArticulosStockBajo.Columns.AddRange(new DataGridViewColumn[] { IdArticulo, Articulo, Stock, Minimo });
            dgvArticulosStockBajo.Location = new Point(6, 20);
            dgvArticulosStockBajo.Name = "dgvArticulosStockBajo";
            dgvArticulosStockBajo.ReadOnly = true;
            dgvArticulosStockBajo.Size = new Size(559, 150);
            dgvArticulosStockBajo.TabIndex = 0;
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
            // Stock
            // 
            Stock.HeaderText = "Stock";
            Stock.Name = "Stock";
            Stock.ReadOnly = true;
            // 
            // Minimo
            // 
            Minimo.HeaderText = "Mínimo";
            Minimo.Name = "Minimo";
            Minimo.ReadOnly = true;
            // 
            // panel2
            // 
            panel2.BackColor = Color.PaleGreen;
            panel2.Controls.Add(label5);
            panel2.Controls.Add(label6);
            panel2.Controls.Add(lblArticuloCaducados);
            panel2.Controls.Add(pictureBox3);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(label2);
            panel2.Controls.Add(label1);
            panel2.Controls.Add(lblArticulosPorCaducar);
            panel2.Controls.Add(lblStock);
            panel2.Controls.Add(pictureBox2);
            panel2.Controls.Add(pictureBox1);
            panel2.Location = new Point(12, 10);
            panel2.Name = "panel2";
            panel2.Size = new Size(731, 146);
            panel2.TabIndex = 0;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(308, 109);
            label5.Name = "label5";
            label5.Size = new Size(136, 15);
            label5.TabIndex = 11;
            label5.Text = "Artículos que caducaron";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(345, 84);
            label6.Name = "label6";
            label6.Size = new Size(66, 15);
            label6.TabIndex = 10;
            label6.Text = "Caducados";
            // 
            // lblArticuloCaducados
            // 
            lblArticuloCaducados.AutoSize = true;
            lblArticuloCaducados.Location = new Point(369, 67);
            lblArticuloCaducados.Name = "lblArticuloCaducados";
            lblArticuloCaducados.Size = new Size(13, 15);
            lblArticuloCaducados.TabIndex = 9;
            lblArticuloCaducados.Text = "0";
            // 
            // pictureBox3
            // 
            pictureBox3.Image = Properties.Resources.por_caducar;
            pictureBox3.Location = new Point(589, 12);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(54, 52);
            pictureBox3.TabIndex = 8;
            pictureBox3.TabStop = false;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(539, 109);
            label4.Name = "label4";
            label4.Size = new Size(165, 15);
            label4.TabIndex = 7;
            label4.Text = "Lotes dentro del próximo mes";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(18, 109);
            label3.Name = "label3";
            label3.Size = new Size(188, 15);
            label3.TabIndex = 6;
            label3.Text = "Articulos que requieren reposición";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(584, 84);
            label2.Name = "label2";
            label2.Size = new Size(72, 15);
            label2.TabIndex = 5;
            label2.Text = "Por Caducar";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(70, 84);
            label1.Name = "label1";
            label1.Size = new Size(62, 15);
            label1.TabIndex = 4;
            label1.Text = "Stock Bajo";
            // 
            // lblArticulosPorCaducar
            // 
            lblArticulosPorCaducar.AutoSize = true;
            lblArticulosPorCaducar.Location = new Point(610, 67);
            lblArticulosPorCaducar.Name = "lblArticulosPorCaducar";
            lblArticulosPorCaducar.Size = new Size(13, 15);
            lblArticulosPorCaducar.TabIndex = 3;
            lblArticulosPorCaducar.Text = "0";
            // 
            // lblStock
            // 
            lblStock.AutoSize = true;
            lblStock.Location = new Point(94, 67);
            lblStock.Name = "lblStock";
            lblStock.Size = new Size(13, 15);
            lblStock.TabIndex = 2;
            lblStock.Text = "0";
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.inventario_notificaciones_min;
            pictureBox2.Location = new Point(73, 12);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(54, 52);
            pictureBox2.TabIndex = 1;
            pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.PaleGreen;
            pictureBox1.Image = Properties.Resources.imagen_expired;
            pictureBox1.Location = new Point(350, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(52, 52);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // DashBoard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1297, 547);
            Controls.Add(panel1);
            Name = "DashBoard";
            Text = "Panel de Alertas de Inventario";
            Load += DashBoard_Load_1;
            panel1.ResumeLayout(false);
            gbUsuario.ResumeLayout(false);
            gbUsuario.PerformLayout();
            groupBox3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvArticulosCaducados).EndInit();
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvArticulosProximosCaducar).EndInit();
            groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvArticulosStockBajo).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel panel2;
        private PictureBox pictureBox2;
        private PictureBox pictureBox1;
        private Label label1;
        private Label lblArticulosPorCaducar;
        private Label lblStock;
        private GroupBox groupBox1;
        private DataGridView dgvArticulosStockBajo;
        private Label label4;
        private Label label3;
        private Label label2;
        private GroupBox groupBox2;
        private DataGridView dgvArticulosProximosCaducar;
        private DataGridViewTextBoxColumn IdArticulo;
        private DataGridViewTextBoxColumn Articulo;
        private DataGridViewTextBoxColumn Stock;
        private DataGridViewTextBoxColumn Minimo;
        private DataGridViewTextBoxColumn IdArt;
        private DataGridViewTextBoxColumn ArticuloNombre;
        private DataGridViewTextBoxColumn Lote;
        private DataGridViewTextBoxColumn Caducidad;
        private GroupBox groupBox3;
        private DataGridView dgvArticulosCaducados;
        private DataGridViewTextBoxColumn IdArtCad;
        private DataGridViewTextBoxColumn ArtNom;
        private DataGridViewTextBoxColumn ArtLot;
        private DataGridViewTextBoxColumn ArtCad;
        private Label label5;
        private Label label6;
        private Label lblArticuloCaducados;
        private PictureBox pictureBox3;
        private GroupBox gbUsuario;
        private Label lblFechaIngreso;
        private Label lblUsuario;
    }
}