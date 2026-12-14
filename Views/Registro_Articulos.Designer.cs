namespace TiendaLaLojanita.Views
{
    partial class Registro_Articulos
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Registro_Articulos));
            groupBox1 = new GroupBox();
            chkPerecible = new CheckBox();
            btnAgregarImpuesto = new Button();
            dgvImpuestosArticulos = new DataGridView();
            IdImp = new DataGridViewTextBoxColumn();
            Nombre = new DataGridViewTextBoxColumn();
            TipoCalculo = new DataGridViewTextBoxColumn();
            Valor = new DataGridViewTextBoxColumn();
            EstadoImp = new DataGridViewTextBoxColumn();
            QuitarImp = new DataGridViewImageColumn();
            cbxImpuestos = new ComboBox();
            label3 = new Label();
            cbxPorcentajeGanancia = new ComboBox();
            label17 = new Label();
            btnRecargarDatosConfiguraciones = new Button();
            btnAgregarDatosConfiguraciones = new Button();
            btnCancelar = new Button();
            btnGuardar = new Button();
            cbxEstado = new ComboBox();
            label9 = new Label();
            txtDescripcion = new TextBox();
            label8 = new Label();
            dtpCreacion = new DateTimePicker();
            label6 = new Label();
            txtId = new TextBox();
            label5 = new Label();
            txtNombre = new TextBox();
            cbxTipoArticulo = new ComboBox();
            cbxMarca = new ComboBox();
            label4 = new Label();
            label2 = new Label();
            label1 = new Label();
            label10 = new Label();
            label11 = new Label();
            label12 = new Label();
            label13 = new Label();
            nudUnidadValor = new NumericUpDown();
            groupBox2 = new GroupBox();
            nudValorVenta = new NumericUpDown();
            nudValorCompra = new NumericUpDown();
            groupBox3 = new GroupBox();
            cbxUnidadesMedidaPeso = new ComboBox();
            groupBox4 = new GroupBox();
            btnBuscar = new Button();
            dtpFechaFinal = new DateTimePicker();
            label16 = new Label();
            dtpFechaInicial = new DateTimePicker();
            label15 = new Label();
            txtArticulo = new TextBox();
            label14 = new Label();
            dgvArticulos = new DataGridView();
            Id = new DataGridViewTextBoxColumn();
            Articulo = new DataGridViewTextBoxColumn();
            Descripcion = new DataGridViewTextBoxColumn();
            Perecible = new DataGridViewTextBoxColumn();
            IdMarca = new DataGridViewTextBoxColumn();
            Marca = new DataGridViewTextBoxColumn();
            IdTipoArticulo = new DataGridViewTextBoxColumn();
            TipoArticulo = new DataGridViewTextBoxColumn();
            IdPorcentaje = new DataGridViewTextBoxColumn();
            Porcentaje = new DataGridViewTextBoxColumn();
            Estado = new DataGridViewTextBoxColumn();
            FechaCreacion = new DataGridViewTextBoxColumn();
            FechaActualizacion = new DataGridViewTextBoxColumn();
            PrecioCompra = new DataGridViewTextBoxColumn();
            ImpuestosValor = new DataGridViewTextBoxColumn();
            PrecioFinalCompra = new DataGridViewTextBoxColumn();
            PrecioVenta = new DataGridViewTextBoxColumn();
            Unidad = new DataGridViewTextBoxColumn();
            ValorUnidad = new DataGridViewTextBoxColumn();
            Editar = new DataGridViewImageColumn();
            ActivarDesactivar = new DataGridViewImageColumn();
            groupBox5 = new GroupBox();
            lblFecha = new Label();
            lblUser = new Label();
            groupBox6 = new GroupBox();
            lblArchivo = new Label();
            btnAbrirArchivo = new Button();
            ofdArticulos = new OpenFileDialog();
            toolTip1 = new ToolTip(components);
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvImpuestosArticulos).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudUnidadValor).BeginInit();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudValorVenta).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudValorCompra).BeginInit();
            groupBox3.SuspendLayout();
            groupBox4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvArticulos).BeginInit();
            groupBox5.SuspendLayout();
            groupBox6.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(chkPerecible);
            groupBox1.Controls.Add(btnAgregarImpuesto);
            groupBox1.Controls.Add(dgvImpuestosArticulos);
            groupBox1.Controls.Add(cbxImpuestos);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(cbxPorcentajeGanancia);
            groupBox1.Controls.Add(label17);
            groupBox1.Controls.Add(btnRecargarDatosConfiguraciones);
            groupBox1.Controls.Add(btnAgregarDatosConfiguraciones);
            groupBox1.Controls.Add(btnCancelar);
            groupBox1.Controls.Add(btnGuardar);
            groupBox1.Controls.Add(cbxEstado);
            groupBox1.Controls.Add(label9);
            groupBox1.Controls.Add(txtDescripcion);
            groupBox1.Controls.Add(label8);
            groupBox1.Controls.Add(dtpCreacion);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(txtId);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(txtNombre);
            groupBox1.Controls.Add(cbxTipoArticulo);
            groupBox1.Controls.Add(cbxMarca);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(11, 9);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1208, 221);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Datos Artículo";
            // 
            // chkPerecible
            // 
            chkPerecible.AutoSize = true;
            chkPerecible.Location = new Point(339, 181);
            chkPerecible.Name = "chkPerecible";
            chkPerecible.Size = new Size(79, 19);
            chkPerecible.TabIndex = 32;
            chkPerecible.Text = "Perecible*";
            toolTip1.SetToolTip(chkPerecible, "Determina si es un articulo perecible o no");
            chkPerecible.UseVisualStyleBackColor = true;
            // 
            // btnAgregarImpuesto
            // 
            btnAgregarImpuesto.Location = new Point(790, 48);
            btnAgregarImpuesto.Name = "btnAgregarImpuesto";
            btnAgregarImpuesto.Size = new Size(75, 23);
            btnAgregarImpuesto.TabIndex = 30;
            btnAgregarImpuesto.Text = "Agregar";
            toolTip1.SetToolTip(btnAgregarImpuesto, "Agregar Imnpuesto");
            btnAgregarImpuesto.UseVisualStyleBackColor = true;
            btnAgregarImpuesto.Click += btnAgregarImpuesto_Click;
            // 
            // dgvImpuestosArticulos
            // 
            dgvImpuestosArticulos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvImpuestosArticulos.Columns.AddRange(new DataGridViewColumn[] { IdImp, Nombre, TipoCalculo, Valor, EstadoImp, QuitarImp });
            dgvImpuestosArticulos.GridColor = SystemColors.ActiveCaption;
            dgvImpuestosArticulos.Location = new Point(493, 77);
            dgvImpuestosArticulos.Name = "dgvImpuestosArticulos";
            dgvImpuestosArticulos.Size = new Size(633, 138);
            dgvImpuestosArticulos.TabIndex = 29;
            dgvImpuestosArticulos.CellClick += dgvImpuestosArticulos_CellClick;
            // 
            // IdImp
            // 
            IdImp.HeaderText = "Id";
            IdImp.Name = "IdImp";
            IdImp.ReadOnly = true;
            // 
            // Nombre
            // 
            Nombre.HeaderText = "Nombre";
            Nombre.Name = "Nombre";
            Nombre.ReadOnly = true;
            // 
            // TipoCalculo
            // 
            TipoCalculo.HeaderText = "Tipo Calculo";
            TipoCalculo.Name = "TipoCalculo";
            TipoCalculo.ReadOnly = true;
            // 
            // Valor
            // 
            Valor.HeaderText = "Valor";
            Valor.Name = "Valor";
            Valor.ReadOnly = true;
            // 
            // EstadoImp
            // 
            EstadoImp.HeaderText = "EstadoImp";
            EstadoImp.Name = "EstadoImp";
            EstadoImp.ReadOnly = true;
            // 
            // QuitarImp
            // 
            QuitarImp.HeaderText = "Quitar";
            QuitarImp.Image = Properties.Resources._3687412_edit;
            QuitarImp.Name = "QuitarImp";
            // 
            // cbxImpuestos
            // 
            cbxImpuestos.FormattingEnabled = true;
            cbxImpuestos.Location = new Point(568, 48);
            cbxImpuestos.Name = "cbxImpuestos";
            cbxImpuestos.Size = new Size(216, 23);
            cbxImpuestos.TabIndex = 28;
            toolTip1.SetToolTip(cbxImpuestos, "Seleccion de impuestos que aplican al artículo");
            cbxImpuestos.SelectedIndexChanged += cbxImpuestos_SelectedIndexChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(495, 51);
            label3.Name = "label3";
            label3.Size = new Size(70, 15);
            label3.TabIndex = 27;
            label3.Text = "Impuestos:*";
            // 
            // cbxPorcentajeGanancia
            // 
            cbxPorcentajeGanancia.FormattingEnabled = true;
            cbxPorcentajeGanancia.Location = new Point(138, 178);
            cbxPorcentajeGanancia.Name = "cbxPorcentajeGanancia";
            cbxPorcentajeGanancia.Size = new Size(126, 23);
            cbxPorcentajeGanancia.TabIndex = 26;
            toolTip1.SetToolTip(cbxPorcentajeGanancia, "Valor de porcentaje de ganacia sobre el precio de compra");
            cbxPorcentajeGanancia.SelectedIndexChanged += cbxPorcentajeGanancia_SelectedIndexChanged;
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Location = new Point(14, 181);
            label17.Name = "label17";
            label17.Size = new Size(123, 15);
            label17.TabIndex = 25;
            label17.Text = "Porcentaje Ganancia:*";
            // 
            // btnRecargarDatosConfiguraciones
            // 
            btnRecargarDatosConfiguraciones.Image = Properties.Resources.gratis_png_iconos_de_la_computadora_recargar_restaurar_icono_removebg_preview;
            btnRecargarDatosConfiguraciones.Location = new Point(873, 15);
            btnRecargarDatosConfiguraciones.Name = "btnRecargarDatosConfiguraciones";
            btnRecargarDatosConfiguraciones.Size = new Size(75, 41);
            btnRecargarDatosConfiguraciones.TabIndex = 24;
            toolTip1.SetToolTip(btnRecargarDatosConfiguraciones, "Recargar Marcas, Tipo Articulos, etc..");
            btnRecargarDatosConfiguraciones.UseVisualStyleBackColor = true;
            btnRecargarDatosConfiguraciones.Click += btnRecargarDatosConfiguraciones_Click;
            // 
            // btnAgregarDatosConfiguraciones
            // 
            btnAgregarDatosConfiguraciones.Image = (Image)resources.GetObject("btnAgregarDatosConfiguraciones.Image");
            btnAgregarDatosConfiguraciones.Location = new Point(1118, 13);
            btnAgregarDatosConfiguraciones.Name = "btnAgregarDatosConfiguraciones";
            btnAgregarDatosConfiguraciones.Size = new Size(76, 42);
            btnAgregarDatosConfiguraciones.TabIndex = 23;
            toolTip1.SetToolTip(btnAgregarDatosConfiguraciones, "Agregar Datos de configuracion Marcas, etc..");
            btnAgregarDatosConfiguraciones.UseVisualStyleBackColor = true;
            btnAgregarDatosConfiguraciones.Click += btnAgregarDatosConfiguraciones_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Image = (Image)resources.GetObject("btnCancelar.Image");
            btnCancelar.Location = new Point(1036, 13);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(76, 43);
            btnCancelar.TabIndex = 21;
            toolTip1.SetToolTip(btnCancelar, "Cancela y limpia la venta..");
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.Image = (Image)resources.GetObject("btnGuardar.Image");
            btnGuardar.Location = new Point(954, 13);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(76, 43);
            btnGuardar.TabIndex = 20;
            toolTip1.SetToolTip(btnGuardar, "Guarda los datos del artículo...");
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // cbxEstado
            // 
            cbxEstado.FormattingEnabled = true;
            cbxEstado.Items.AddRange(new object[] { "ACTIVO", "INACTIVO" });
            cbxEstado.Location = new Point(568, 15);
            cbxEstado.Name = "cbxEstado";
            cbxEstado.Size = new Size(128, 23);
            cbxEstado.TabIndex = 19;
            toolTip1.SetToolTip(cbxEstado, "Estado del artículo");
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(14, 138);
            label9.Name = "label9";
            label9.Size = new Size(72, 15);
            label9.TabIndex = 18;
            label9.Text = "Descripción:";
            // 
            // txtDescripcion
            // 
            txtDescripcion.Location = new Point(139, 135);
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.Size = new Size(315, 23);
            txtDescripcion.TabIndex = 17;
            toolTip1.SetToolTip(txtDescripcion, "Descripcion alterna del artículo");
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(495, 20);
            label8.Name = "label8";
            label8.Size = new Size(50, 15);
            label8.TabIndex = 14;
            label8.Text = "Estado:*";
            // 
            // dtpCreacion
            // 
            dtpCreacion.Enabled = false;
            dtpCreacion.Format = DateTimePickerFormat.Short;
            dtpCreacion.Location = new Point(357, 55);
            dtpCreacion.Name = "dtpCreacion";
            dtpCreacion.Size = new Size(128, 23);
            dtpCreacion.TabIndex = 11;
            toolTip1.SetToolTip(dtpCreacion, "Fecha de creación del artículo");
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(286, 59);
            label6.Name = "label6";
            label6.Size = new Size(57, 15);
            label6.TabIndex = 10;
            label6.Text = "Creación:";
            // 
            // txtId
            // 
            txtId.Enabled = false;
            txtId.Location = new Point(357, 19);
            txtId.Name = "txtId";
            txtId.Size = new Size(128, 23);
            txtId.TabIndex = 9;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(286, 23);
            label5.Name = "label5";
            label5.Size = new Size(20, 15);
            label5.TabIndex = 8;
            label5.Text = "Id:";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(138, 92);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(316, 23);
            txtNombre.TabIndex = 7;
            toolTip1.SetToolTip(txtNombre, "Nombre del artículo");
            // 
            // cbxTipoArticulo
            // 
            cbxTipoArticulo.FormattingEnabled = true;
            cbxTipoArticulo.Location = new Point(138, 55);
            cbxTipoArticulo.Name = "cbxTipoArticulo";
            cbxTipoArticulo.Size = new Size(126, 23);
            cbxTipoArticulo.TabIndex = 5;
            toolTip1.SetToolTip(cbxTipoArticulo, "Tipo artículo ejem: \"Licores\"");
            // 
            // cbxMarca
            // 
            cbxMarca.FormattingEnabled = true;
            cbxMarca.Location = new Point(139, 20);
            cbxMarca.Name = "cbxMarca";
            cbxMarca.Size = new Size(125, 23);
            cbxMarca.TabIndex = 4;
            toolTip1.SetToolTip(cbxMarca, "Marca de artículo ejem: \"Pilsener\"");
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(14, 97);
            label4.Name = "label4";
            label4.Size = new Size(62, 15);
            label4.TabIndex = 3;
            label4.Text = "Nombre: *";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(10, 58);
            label2.Name = "label2";
            label2.Size = new Size(83, 15);
            label2.TabIndex = 1;
            label2.Text = "Tipo Artículo:*";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(15, 28);
            label1.Name = "label1";
            label1.Size = new Size(48, 15);
            label1.TabIndex = 0;
            label1.Text = "Marca:*";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(12, 38);
            label10.Name = "label10";
            label10.Size = new Size(53, 15);
            label10.TabIndex = 19;
            label10.Text = "Unidad:*";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(319, 38);
            label11.Name = "label11";
            label11.Size = new Size(82, 15);
            label11.TabIndex = 21;
            label11.Text = "Unidad Valor:*";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(20, 36);
            label12.Name = "label12";
            label12.Size = new Size(87, 15);
            label12.TabIndex = 23;
            label12.Text = "Valor Compra:*";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(358, 36);
            label13.Name = "label13";
            label13.Size = new Size(73, 15);
            label13.TabIndex = 25;
            label13.Text = "Valor Venta:*";
            // 
            // nudUnidadValor
            // 
            nudUnidadValor.Location = new Point(411, 35);
            nudUnidadValor.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            nudUnidadValor.Name = "nudUnidadValor";
            nudUnidadValor.Size = new Size(120, 23);
            nudUnidadValor.TabIndex = 27;
            toolTip1.SetToolTip(nudUnidadValor, "Valor de la medidad ..");
            nudUnidadValor.KeyPress += nudUnidadValor_KeyPress;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(label12);
            groupBox2.Controls.Add(nudValorVenta);
            groupBox2.Controls.Add(label13);
            groupBox2.Controls.Add(nudValorCompra);
            groupBox2.Location = new Point(10, 236);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(655, 76);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Valores Artículo";
            // 
            // nudValorVenta
            // 
            nudValorVenta.DecimalPlaces = 2;
            nudValorVenta.Enabled = false;
            nudValorVenta.Location = new Point(459, 32);
            nudValorVenta.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudValorVenta.Name = "nudValorVenta";
            nudValorVenta.Size = new Size(169, 23);
            nudValorVenta.TabIndex = 26;
            toolTip1.SetToolTip(nudValorVenta, "Valor de venta final");
            nudValorVenta.KeyPress += nudValorVenta_KeyPress;
            // 
            // nudValorCompra
            // 
            nudValorCompra.DecimalPlaces = 2;
            nudValorCompra.Location = new Point(131, 34);
            nudValorCompra.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudValorCompra.Name = "nudValorCompra";
            nudValorCompra.Size = new Size(187, 23);
            nudValorCompra.TabIndex = 24;
            toolTip1.SetToolTip(nudValorCompra, "Valor de compra sin impuestos");
            nudValorCompra.KeyPress += nudValorCompra_KeyPress;
            // 
            // groupBox3
            // 
            groupBox3.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            groupBox3.Controls.Add(cbxUnidadesMedidaPeso);
            groupBox3.Controls.Add(nudUnidadValor);
            groupBox3.Controls.Add(label11);
            groupBox3.Controls.Add(label10);
            groupBox3.Location = new Point(674, 236);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(545, 76);
            groupBox3.TabIndex = 2;
            groupBox3.TabStop = false;
            groupBox3.Text = "Unidad/Peso Artículo";
            // 
            // cbxUnidadesMedidaPeso
            // 
            cbxUnidadesMedidaPeso.FormattingEnabled = true;
            cbxUnidadesMedidaPeso.Location = new Point(71, 35);
            cbxUnidadesMedidaPeso.Name = "cbxUnidadesMedidaPeso";
            cbxUnidadesMedidaPeso.Size = new Size(201, 23);
            cbxUnidadesMedidaPeso.TabIndex = 28;
            toolTip1.SetToolTip(cbxUnidadesMedidaPeso, "Tipo de medida de articulo, gr, ml etc.");
            // 
            // groupBox4
            // 
            groupBox4.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            groupBox4.Controls.Add(btnBuscar);
            groupBox4.Controls.Add(dtpFechaFinal);
            groupBox4.Controls.Add(label16);
            groupBox4.Controls.Add(dtpFechaInicial);
            groupBox4.Controls.Add(label15);
            groupBox4.Controls.Add(txtArticulo);
            groupBox4.Controls.Add(label14);
            groupBox4.Controls.Add(dgvArticulos);
            groupBox4.Location = new Point(10, 332);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(1608, 379);
            groupBox4.TabIndex = 3;
            groupBox4.TabStop = false;
            groupBox4.Text = "Listado Articulos";
            // 
            // btnBuscar
            // 
            btnBuscar.Image = (Image)resources.GetObject("btnBuscar.Image");
            btnBuscar.Location = new Point(1356, 20);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(87, 45);
            btnBuscar.TabIndex = 7;
            btnBuscar.UseVisualStyleBackColor = true;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // dtpFechaFinal
            // 
            dtpFechaFinal.Location = new Point(1020, 29);
            dtpFechaFinal.Name = "dtpFechaFinal";
            dtpFechaFinal.Size = new Size(295, 23);
            dtpFechaFinal.TabIndex = 6;
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Location = new Point(909, 35);
            label16.Name = "label16";
            label16.Size = new Size(60, 15);
            label16.TabIndex = 5;
            label16.Text = "Fecha Fin:";
            // 
            // dtpFechaInicial
            // 
            dtpFechaInicial.Location = new Point(526, 29);
            dtpFechaInicial.Name = "dtpFechaInicial";
            dtpFechaInicial.Size = new Size(337, 23);
            dtpFechaInicial.TabIndex = 4;
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Location = new Point(413, 31);
            label15.Name = "label15";
            label15.Size = new Size(73, 15);
            label15.TabIndex = 3;
            label15.Text = "Fecha Inicio:";
            // 
            // txtArticulo
            // 
            txtArticulo.Location = new Point(109, 28);
            txtArticulo.Name = "txtArticulo";
            txtArticulo.PlaceholderText = "Nombre Artículo/Código";
            txtArticulo.Size = new Size(259, 23);
            txtArticulo.TabIndex = 2;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new Point(13, 31);
            label14.Name = "label14";
            label14.Size = new Size(52, 15);
            label14.TabIndex = 1;
            label14.Text = "Artículo:";
            // 
            // dgvArticulos
            // 
            dgvArticulos.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvArticulos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvArticulos.Columns.AddRange(new DataGridViewColumn[] { Id, Articulo, Descripcion, Perecible, IdMarca, Marca, IdTipoArticulo, TipoArticulo, IdPorcentaje, Porcentaje, Estado, FechaCreacion, FechaActualizacion, PrecioCompra, ImpuestosValor, PrecioFinalCompra, PrecioVenta, Unidad, ValorUnidad, Editar, ActivarDesactivar });
            dgvArticulos.Location = new Point(6, 71);
            dgvArticulos.Name = "dgvArticulos";
            dgvArticulos.Size = new Size(1596, 290);
            dgvArticulos.TabIndex = 0;
            dgvArticulos.CellClick += dgvArticulos_CellClick;
            // 
            // Id
            // 
            Id.HeaderText = "Id";
            Id.Name = "Id";
            // 
            // Articulo
            // 
            Articulo.HeaderText = "Articulo";
            Articulo.Name = "Articulo";
            // 
            // Descripcion
            // 
            Descripcion.HeaderText = "Descripcion";
            Descripcion.Name = "Descripcion";
            // 
            // Perecible
            // 
            Perecible.HeaderText = "Perecible";
            Perecible.Name = "Perecible";
            Perecible.ReadOnly = true;
            // 
            // IdMarca
            // 
            IdMarca.HeaderText = "IdMarca";
            IdMarca.Name = "IdMarca";
            IdMarca.Visible = false;
            // 
            // Marca
            // 
            Marca.HeaderText = "Marca";
            Marca.Name = "Marca";
            // 
            // IdTipoArticulo
            // 
            IdTipoArticulo.HeaderText = "IdTipoArticulo";
            IdTipoArticulo.Name = "IdTipoArticulo";
            IdTipoArticulo.Visible = false;
            // 
            // TipoArticulo
            // 
            TipoArticulo.HeaderText = "Tipo Articulo";
            TipoArticulo.Name = "TipoArticulo";
            // 
            // IdPorcentaje
            // 
            IdPorcentaje.HeaderText = "IdPorcentaje";
            IdPorcentaje.Name = "IdPorcentaje";
            IdPorcentaje.Visible = false;
            // 
            // Porcentaje
            // 
            Porcentaje.HeaderText = "PorcentajeGanancia";
            Porcentaje.Name = "Porcentaje";
            // 
            // Estado
            // 
            Estado.HeaderText = "Estado";
            Estado.Name = "Estado";
            // 
            // FechaCreacion
            // 
            FechaCreacion.HeaderText = "Fecha Creacion";
            FechaCreacion.Name = "FechaCreacion";
            // 
            // FechaActualizacion
            // 
            FechaActualizacion.HeaderText = "Fecha Actualizacion";
            FechaActualizacion.Name = "FechaActualizacion";
            // 
            // PrecioCompra
            // 
            PrecioCompra.HeaderText = "Precio Compra";
            PrecioCompra.Name = "PrecioCompra";
            // 
            // ImpuestosValor
            // 
            ImpuestosValor.HeaderText = "Impuestos";
            ImpuestosValor.Name = "ImpuestosValor";
            ImpuestosValor.ReadOnly = true;
            // 
            // PrecioFinalCompra
            // 
            PrecioFinalCompra.HeaderText = "Precio Final Compra";
            PrecioFinalCompra.Name = "PrecioFinalCompra";
            PrecioFinalCompra.ReadOnly = true;
            // 
            // PrecioVenta
            // 
            PrecioVenta.HeaderText = "Precio Venta";
            PrecioVenta.Name = "PrecioVenta";
            // 
            // Unidad
            // 
            Unidad.HeaderText = "Unidad";
            Unidad.Name = "Unidad";
            // 
            // ValorUnidad
            // 
            ValorUnidad.HeaderText = "Valor Unidad";
            ValorUnidad.Name = "ValorUnidad";
            // 
            // Editar
            // 
            Editar.HeaderText = "Editar";
            Editar.Image = (Image)resources.GetObject("Editar.Image");
            Editar.Name = "Editar";
            // 
            // ActivarDesactivar
            // 
            ActivarDesactivar.HeaderText = "Activar/Desactivar";
            ActivarDesactivar.Image = (Image)resources.GetObject("ActivarDesactivar.Image");
            ActivarDesactivar.Name = "ActivarDesactivar";
            // 
            // groupBox5
            // 
            groupBox5.Anchor = AnchorStyles.Top;
            groupBox5.Controls.Add(lblFecha);
            groupBox5.Controls.Add(lblUser);
            groupBox5.Location = new Point(1235, 9);
            groupBox5.Name = "groupBox5";
            groupBox5.Size = new Size(383, 100);
            groupBox5.TabIndex = 4;
            groupBox5.TabStop = false;
            groupBox5.Text = "Usuario Actual";
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.Location = new Point(21, 58);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(0, 15);
            lblFecha.TabIndex = 1;
            // 
            // lblUser
            // 
            lblUser.AutoSize = true;
            lblUser.Location = new Point(16, 28);
            lblUser.Name = "lblUser";
            lblUser.Size = new Size(0, 15);
            lblUser.TabIndex = 0;
            // 
            // groupBox6
            // 
            groupBox6.Anchor = AnchorStyles.Top;
            groupBox6.Controls.Add(lblArchivo);
            groupBox6.Controls.Add(btnAbrirArchivo);
            groupBox6.Location = new Point(1235, 114);
            groupBox6.Name = "groupBox6";
            groupBox6.Size = new Size(383, 116);
            groupBox6.TabIndex = 5;
            groupBox6.TabStop = false;
            groupBox6.Text = "Ingreso por Archivo";
            // 
            // lblArchivo
            // 
            lblArchivo.AutoSize = true;
            lblArchivo.Location = new Point(13, 81);
            lblArchivo.Name = "lblArchivo";
            lblArchivo.Size = new Size(77, 15);
            lblArchivo.TabIndex = 1;
            lblArchivo.Text = "Abrir Archivo";
            // 
            // btnAbrirArchivo
            // 
            btnAbrirArchivo.Image = (Image)resources.GetObject("btnAbrirArchivo.Image");
            btnAbrirArchivo.Location = new Point(87, 16);
            btnAbrirArchivo.Name = "btnAbrirArchivo";
            btnAbrirArchivo.Size = new Size(219, 42);
            btnAbrirArchivo.TabIndex = 0;
            toolTip1.SetToolTip(btnAbrirArchivo, "Registro por archivo de excel de artículos...");
            btnAbrirArchivo.UseVisualStyleBackColor = true;
            btnAbrirArchivo.Click += btnAbrirArchivo_Click;
            // 
            // ofdArticulos
            // 
            ofdArticulos.FileName = "archivoArticulos";
            ofdArticulos.Filter = "Archivos Excel (*.xlsx)|*.xlsx";
            // 
            // toolTip1
            // 
            toolTip1.Tag = "Agregar Marcas/Tipos/Impuestos";
            // 
            // Registro_Articulos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1630, 723);
            Controls.Add(groupBox6);
            Controls.Add(groupBox5);
            Controls.Add(groupBox4);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "Registro_Articulos";
            Text = "Registro_Articulos";
            Load += Registro_Articulos_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvImpuestosArticulos).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudUnidadValor).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudValorVenta).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudValorCompra).EndInit();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvArticulos).EndInit();
            groupBox5.ResumeLayout(false);
            groupBox5.PerformLayout();
            groupBox6.ResumeLayout(false);
            groupBox6.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private ComboBox cbxTipoArticulo;
        private ComboBox cbxMarca;
        private Label label4;
        private Label label2;
        private Label label1;
        private Label label8;
        private DateTimePicker dtpCreacion;
        private Label label6;
        private TextBox txtId;
        private Label label5;
        private Label label11;
        private Label label10;
        private Label label9;
        private Label label12;
        private Label label13;
        private NumericUpDown nudUnidadValor;
        private GroupBox groupBox2;
        private GroupBox groupBox3;
        private ComboBox cbxEstado;
        private Button btnCancelar;
        private Button btnGuardar;
        private TextBox txtDescripcion;
        private TextBox txtNombre;
        private NumericUpDown nudValorVenta;
        private NumericUpDown nudValorCompra;
        private GroupBox groupBox4;
        private DateTimePicker dtpFechaInicial;
        private Label label15;
        private TextBox txtArticulo;
        private Label label14;
        private DataGridView dgvArticulos;
        private Button btnBuscar;
        private DateTimePicker dtpFechaFinal;
        private Label label16;
        private GroupBox groupBox5;
        private Label lblUser;
        private Label lblFecha;
        private DataGridViewTextBoxColumn CambioEstado;
        private GroupBox groupBox6;
        private Button btnAbrirArchivo;
        private Label lblArchivo;
        private OpenFileDialog ofdArticulos;
        private Button btn;
        private ToolTip toolTip1;
        private Button btnAgregarDatosConfiguraciones;
        private Button btnRecargarDatosConfiguraciones;
        private Label label17;
        private ComboBox cbxPorcentajeGanancia;
        private ComboBox cbxUnidadesMedidaPeso;
        private Label label3;
        private DataGridView dgvImpuestosArticulos;
        private ComboBox comboBox1;
        private ComboBox cbxImpuestos;
        private DataGridViewTextBoxColumn IdImp;
        private DataGridViewTextBoxColumn Nombre;
        private DataGridViewTextBoxColumn TipoCalculo;
        private DataGridViewTextBoxColumn Valor;
        private DataGridViewTextBoxColumn EstadoImp;
        private DataGridViewImageColumn QuitarImp;
        private Button btnAgregarImpuesto;
        private CheckBox chkPerecible;
        private DataGridViewTextBoxColumn Id;
        private DataGridViewTextBoxColumn Articulo;
        private DataGridViewTextBoxColumn Descripcion;
        private DataGridViewTextBoxColumn Perecible;
        private DataGridViewTextBoxColumn IdMarca;
        private DataGridViewTextBoxColumn Marca;
        private DataGridViewTextBoxColumn IdTipoArticulo;
        private DataGridViewTextBoxColumn TipoArticulo;
        private DataGridViewTextBoxColumn IdPorcentaje;
        private DataGridViewTextBoxColumn Porcentaje;
        private DataGridViewTextBoxColumn Estado;
        private DataGridViewTextBoxColumn FechaCreacion;
        private DataGridViewTextBoxColumn FechaActualizacion;
        private DataGridViewTextBoxColumn PrecioCompra;
        private DataGridViewTextBoxColumn ImpuestosValor;
        private DataGridViewTextBoxColumn PrecioFinalCompra;
        private DataGridViewTextBoxColumn PrecioVenta;
        private DataGridViewTextBoxColumn Unidad;
        private DataGridViewTextBoxColumn ValorUnidad;
        private DataGridViewImageColumn Editar;
        private DataGridViewImageColumn ActivarDesactivar;
    }
}