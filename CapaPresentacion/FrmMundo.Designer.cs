namespace CapaPresentacion
{
    partial class FrmMundo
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
            this.tabControlMundo = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.dgvCiudades = new System.Windows.Forms.DataGridView();
            this.btnLimpiarCiudad = new System.Windows.Forms.Button();
            this.btnGuardarCiudad = new System.Windows.Forms.Button();
            this.cmbNivelPeligro = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtRegion = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtNombreCiudad = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.lblModoCiudad = new System.Windows.Forms.Label();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.dgvGuardianes = new System.Windows.Forms.DataGridView();
            this.btnVerTodosGuardianes = new System.Windows.Forms.Button();
            this.btnFiltrarGuardianes = new System.Windows.Forms.Button();
            this.btnLimpiarGuardian = new System.Windows.Forms.Button();
            this.btnGuardarGuardian = new System.Windows.Forms.Button();
            this.cmbCiudadGuardian = new System.Windows.Forms.ComboBox();
            this.label8 = new System.Windows.Forms.Label();
            this.nudNivelGuardian = new System.Windows.Forms.NumericUpDown();
            this.label7 = new System.Windows.Forms.Label();
            this.cmbTipoGuardian = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtNombreGuardian = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.lblModoGuardian = new System.Windows.Forms.Label();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.dgvEventos = new System.Windows.Forms.DataGridView();
            this.btnVerTodosEventos = new System.Windows.Forms.Button();
            this.btnVerActivos = new System.Windows.Forms.Button();
            this.btnLimpiarEvento = new System.Windows.Forms.Button();
            this.btnGuardarEvento = new System.Windows.Forms.Button();
            this.cmbCiudadEvento = new System.Windows.Forms.ComboBox();
            this.label13 = new System.Windows.Forms.Label();
            this.dtpFechaFin = new System.Windows.Forms.DateTimePicker();
            this.label12 = new System.Windows.Forms.Label();
            this.dtpFechaInicio = new System.Windows.Forms.DateTimePicker();
            this.label11 = new System.Windows.Forms.Label();
            this.txtDescEvento = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.txtNombreEvento = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.lblModoEvento = new System.Windows.Forms.Label();
            this.tabControlMundo.SuspendLayout();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCiudades)).BeginInit();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGuardianes)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudNivelGuardian)).BeginInit();
            this.tabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEventos)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControlMundo
            // 
            this.tabControlMundo.Controls.Add(this.tabPage1);
            this.tabControlMundo.Controls.Add(this.tabPage2);
            this.tabControlMundo.Controls.Add(this.tabPage3);
            this.tabControlMundo.Location = new System.Drawing.Point(31, 12);
            this.tabControlMundo.Name = "tabControlMundo";
            this.tabControlMundo.SelectedIndex = 0;
            this.tabControlMundo.Size = new System.Drawing.Size(765, 427);
            this.tabControlMundo.TabIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.dgvCiudades);
            this.tabPage1.Controls.Add(this.btnLimpiarCiudad);
            this.tabPage1.Controls.Add(this.btnGuardarCiudad);
            this.tabPage1.Controls.Add(this.cmbNivelPeligro);
            this.tabPage1.Controls.Add(this.label4);
            this.tabPage1.Controls.Add(this.txtRegion);
            this.tabPage1.Controls.Add(this.label3);
            this.tabPage1.Controls.Add(this.txtNombreCiudad);
            this.tabPage1.Controls.Add(this.label2);
            this.tabPage1.Controls.Add(this.lblModoCiudad);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(757, 401);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "tabCiudades";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // dgvCiudades
            // 
            this.dgvCiudades.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCiudades.Location = new System.Drawing.Point(26, 218);
            this.dgvCiudades.Name = "dgvCiudades";
            this.dgvCiudades.Size = new System.Drawing.Size(714, 164);
            this.dgvCiudades.TabIndex = 9;
            // 
            // btnLimpiarCiudad
            // 
            this.btnLimpiarCiudad.Location = new System.Drawing.Point(167, 175);
            this.btnLimpiarCiudad.Name = "btnLimpiarCiudad";
            this.btnLimpiarCiudad.Size = new System.Drawing.Size(75, 23);
            this.btnLimpiarCiudad.TabIndex = 8;
            this.btnLimpiarCiudad.Text = "Limpiar";
            this.btnLimpiarCiudad.UseVisualStyleBackColor = true;
            this.btnLimpiarCiudad.Click += new System.EventHandler(this.btnLimpiarCiudad_Click);
            // 
            // btnGuardarCiudad
            // 
            this.btnGuardarCiudad.Location = new System.Drawing.Point(54, 175);
            this.btnGuardarCiudad.Name = "btnGuardarCiudad";
            this.btnGuardarCiudad.Size = new System.Drawing.Size(75, 23);
            this.btnGuardarCiudad.TabIndex = 7;
            this.btnGuardarCiudad.Text = "Guardar";
            this.btnGuardarCiudad.UseVisualStyleBackColor = true;
            this.btnGuardarCiudad.Click += new System.EventHandler(this.btnGuardarCiudad_Click);
            // 
            // cmbNivelPeligro
            // 
            this.cmbNivelPeligro.FormattingEnabled = true;
            this.cmbNivelPeligro.Location = new System.Drawing.Point(167, 139);
            this.cmbNivelPeligro.Name = "cmbNivelPeligro";
            this.cmbNivelPeligro.Size = new System.Drawing.Size(121, 21);
            this.cmbNivelPeligro.TabIndex = 6;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(51, 139);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(69, 13);
            this.label4.TabIndex = 5;
            this.label4.Text = "Nivel Peligro:";
            // 
            // txtRegion
            // 
            this.txtRegion.Location = new System.Drawing.Point(167, 101);
            this.txtRegion.Name = "txtRegion";
            this.txtRegion.Size = new System.Drawing.Size(100, 20);
            this.txtRegion.TabIndex = 4;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(51, 101);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(44, 13);
            this.label3.TabIndex = 3;
            this.label3.Text = "Región:";
            // 
            // txtNombreCiudad
            // 
            this.txtNombreCiudad.Location = new System.Drawing.Point(167, 60);
            this.txtNombreCiudad.Name = "txtNombreCiudad";
            this.txtNombreCiudad.Size = new System.Drawing.Size(100, 20);
            this.txtNombreCiudad.TabIndex = 2;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(51, 60);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(83, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Nombre Ciudad:";
            // 
            // lblModoCiudad
            // 
            this.lblModoCiudad.AutoSize = true;
            this.lblModoCiudad.Location = new System.Drawing.Point(130, 14);
            this.lblModoCiudad.Name = "lblModoCiudad";
            this.lblModoCiudad.Size = new System.Drawing.Size(83, 13);
            this.lblModoCiudad.TabIndex = 0;
            this.lblModoCiudad.Text = "MODO: CREAR";
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.dgvGuardianes);
            this.tabPage2.Controls.Add(this.btnVerTodosGuardianes);
            this.tabPage2.Controls.Add(this.btnFiltrarGuardianes);
            this.tabPage2.Controls.Add(this.btnLimpiarGuardian);
            this.tabPage2.Controls.Add(this.btnGuardarGuardian);
            this.tabPage2.Controls.Add(this.cmbCiudadGuardian);
            this.tabPage2.Controls.Add(this.label8);
            this.tabPage2.Controls.Add(this.nudNivelGuardian);
            this.tabPage2.Controls.Add(this.label7);
            this.tabPage2.Controls.Add(this.cmbTipoGuardian);
            this.tabPage2.Controls.Add(this.label6);
            this.tabPage2.Controls.Add(this.txtNombreGuardian);
            this.tabPage2.Controls.Add(this.label5);
            this.tabPage2.Controls.Add(this.lblModoGuardian);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(757, 401);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "tabGuardianes";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // dgvGuardianes
            // 
            this.dgvGuardianes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvGuardianes.Location = new System.Drawing.Point(30, 234);
            this.dgvGuardianes.Name = "dgvGuardianes";
            this.dgvGuardianes.Size = new System.Drawing.Size(721, 152);
            this.dgvGuardianes.TabIndex = 13;
            // 
            // btnVerTodosGuardianes
            // 
            this.btnVerTodosGuardianes.Location = new System.Drawing.Point(292, 193);
            this.btnVerTodosGuardianes.Name = "btnVerTodosGuardianes";
            this.btnVerTodosGuardianes.Size = new System.Drawing.Size(75, 23);
            this.btnVerTodosGuardianes.TabIndex = 12;
            this.btnVerTodosGuardianes.Text = "Ver Todos";
            this.btnVerTodosGuardianes.UseVisualStyleBackColor = true;
            this.btnVerTodosGuardianes.Click += new System.EventHandler(this.btnVerTodosGuardianes_Click);
            // 
            // btnFiltrarGuardianes
            // 
            this.btnFiltrarGuardianes.Location = new System.Drawing.Point(211, 194);
            this.btnFiltrarGuardianes.Name = "btnFiltrarGuardianes";
            this.btnFiltrarGuardianes.Size = new System.Drawing.Size(75, 23);
            this.btnFiltrarGuardianes.TabIndex = 11;
            this.btnFiltrarGuardianes.Text = "Filtrar por Ciudad";
            this.btnFiltrarGuardianes.UseVisualStyleBackColor = true;
            this.btnFiltrarGuardianes.Click += new System.EventHandler(this.btnFiltrarGuardianes_Click_1);
            // 
            // btnLimpiarGuardian
            // 
            this.btnLimpiarGuardian.Location = new System.Drawing.Point(120, 193);
            this.btnLimpiarGuardian.Name = "btnLimpiarGuardian";
            this.btnLimpiarGuardian.Size = new System.Drawing.Size(75, 23);
            this.btnLimpiarGuardian.TabIndex = 10;
            this.btnLimpiarGuardian.Text = "Limpiar";
            this.btnLimpiarGuardian.UseVisualStyleBackColor = true;
            this.btnLimpiarGuardian.Click += new System.EventHandler(this.btnLimpiarGuardian_Click);
            // 
            // btnGuardarGuardian
            // 
            this.btnGuardarGuardian.Location = new System.Drawing.Point(26, 194);
            this.btnGuardarGuardian.Name = "btnGuardarGuardian";
            this.btnGuardarGuardian.Size = new System.Drawing.Size(75, 23);
            this.btnGuardarGuardian.TabIndex = 9;
            this.btnGuardarGuardian.Text = "Guardar";
            this.btnGuardarGuardian.UseVisualStyleBackColor = true;
            this.btnGuardarGuardian.Click += new System.EventHandler(this.btnGuardarGuardian_Click);
            // 
            // cmbCiudadGuardian
            // 
            this.cmbCiudadGuardian.FormattingEnabled = true;
            this.cmbCiudadGuardian.Location = new System.Drawing.Point(156, 156);
            this.cmbCiudadGuardian.Name = "cmbCiudadGuardian";
            this.cmbCiudadGuardian.Size = new System.Drawing.Size(121, 21);
            this.cmbCiudadGuardian.TabIndex = 8;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(67, 156);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(43, 13);
            this.label8.TabIndex = 7;
            this.label8.Text = "Ciudad:";
            // 
            // nudNivelGuardian
            // 
            this.nudNivelGuardian.Location = new System.Drawing.Point(156, 122);
            this.nudNivelGuardian.Name = "nudNivelGuardian";
            this.nudNivelGuardian.Size = new System.Drawing.Size(120, 20);
            this.nudNivelGuardian.TabIndex = 6;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(70, 122);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(34, 13);
            this.label7.TabIndex = 5;
            this.label7.Text = "Nivel:";
            // 
            // cmbTipoGuardian
            // 
            this.cmbTipoGuardian.FormattingEnabled = true;
            this.cmbTipoGuardian.Location = new System.Drawing.Point(155, 80);
            this.cmbTipoGuardian.Name = "cmbTipoGuardian";
            this.cmbTipoGuardian.Size = new System.Drawing.Size(121, 21);
            this.cmbTipoGuardian.TabIndex = 4;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(70, 80);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(31, 13);
            this.label6.TabIndex = 3;
            this.label6.Text = "Tipo:";
            // 
            // txtNombreGuardian
            // 
            this.txtNombreGuardian.Location = new System.Drawing.Point(156, 42);
            this.txtNombreGuardian.Name = "txtNombreGuardian";
            this.txtNombreGuardian.Size = new System.Drawing.Size(100, 20);
            this.txtNombreGuardian.TabIndex = 2;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(67, 42);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(47, 13);
            this.label5.TabIndex = 1;
            this.label5.Text = "Nombre:";
            // 
            // lblModoGuardian
            // 
            this.lblModoGuardian.AutoSize = true;
            this.lblModoGuardian.Location = new System.Drawing.Point(117, 15);
            this.lblModoGuardian.Name = "lblModoGuardian";
            this.lblModoGuardian.Size = new System.Drawing.Size(83, 13);
            this.lblModoGuardian.TabIndex = 0;
            this.lblModoGuardian.Text = "MODO: CREAR";
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.dgvEventos);
            this.tabPage3.Controls.Add(this.btnVerTodosEventos);
            this.tabPage3.Controls.Add(this.btnVerActivos);
            this.tabPage3.Controls.Add(this.btnLimpiarEvento);
            this.tabPage3.Controls.Add(this.btnGuardarEvento);
            this.tabPage3.Controls.Add(this.cmbCiudadEvento);
            this.tabPage3.Controls.Add(this.label13);
            this.tabPage3.Controls.Add(this.dtpFechaFin);
            this.tabPage3.Controls.Add(this.label12);
            this.tabPage3.Controls.Add(this.dtpFechaInicio);
            this.tabPage3.Controls.Add(this.label11);
            this.tabPage3.Controls.Add(this.txtDescEvento);
            this.tabPage3.Controls.Add(this.label10);
            this.tabPage3.Controls.Add(this.txtNombreEvento);
            this.tabPage3.Controls.Add(this.label9);
            this.tabPage3.Controls.Add(this.lblModoEvento);
            this.tabPage3.Location = new System.Drawing.Point(4, 22);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Size = new System.Drawing.Size(757, 401);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "tabEventos";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // dgvEventos
            // 
            this.dgvEventos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvEventos.Location = new System.Drawing.Point(21, 253);
            this.dgvEventos.Name = "dgvEventos";
            this.dgvEventos.Size = new System.Drawing.Size(722, 126);
            this.dgvEventos.TabIndex = 15;
            // 
            // btnVerTodosEventos
            // 
            this.btnVerTodosEventos.Location = new System.Drawing.Point(295, 212);
            this.btnVerTodosEventos.Name = "btnVerTodosEventos";
            this.btnVerTodosEventos.Size = new System.Drawing.Size(75, 23);
            this.btnVerTodosEventos.TabIndex = 14;
            this.btnVerTodosEventos.Text = "Ver Todos";
            this.btnVerTodosEventos.UseVisualStyleBackColor = true;
            this.btnVerTodosEventos.Click += new System.EventHandler(this.btnVerTodosEventos_Click);
            // 
            // btnVerActivos
            // 
            this.btnVerActivos.Location = new System.Drawing.Point(214, 211);
            this.btnVerActivos.Name = "btnVerActivos";
            this.btnVerActivos.Size = new System.Drawing.Size(75, 23);
            this.btnVerActivos.TabIndex = 13;
            this.btnVerActivos.Text = "Solo Activos";
            this.btnVerActivos.UseVisualStyleBackColor = true;
            this.btnVerActivos.Click += new System.EventHandler(this.btnVerActivos_Click);
            // 
            // btnLimpiarEvento
            // 
            this.btnLimpiarEvento.Location = new System.Drawing.Point(133, 212);
            this.btnLimpiarEvento.Name = "btnLimpiarEvento";
            this.btnLimpiarEvento.Size = new System.Drawing.Size(75, 23);
            this.btnLimpiarEvento.TabIndex = 12;
            this.btnLimpiarEvento.Text = "Limpiar";
            this.btnLimpiarEvento.UseVisualStyleBackColor = true;
            this.btnLimpiarEvento.Click += new System.EventHandler(this.btnLimpiarEvento_Click);
            // 
            // btnGuardarEvento
            // 
            this.btnGuardarEvento.Location = new System.Drawing.Point(52, 211);
            this.btnGuardarEvento.Name = "btnGuardarEvento";
            this.btnGuardarEvento.Size = new System.Drawing.Size(75, 23);
            this.btnGuardarEvento.TabIndex = 11;
            this.btnGuardarEvento.Text = "Guardar";
            this.btnGuardarEvento.UseVisualStyleBackColor = true;
            this.btnGuardarEvento.Click += new System.EventHandler(this.btnGuardarEvento_Click);
            // 
            // cmbCiudadEvento
            // 
            this.cmbCiudadEvento.FormattingEnabled = true;
            this.cmbCiudadEvento.Location = new System.Drawing.Point(170, 177);
            this.cmbCiudadEvento.Name = "cmbCiudadEvento";
            this.cmbCiudadEvento.Size = new System.Drawing.Size(121, 21);
            this.cmbCiudadEvento.TabIndex = 10;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(68, 185);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(43, 13);
            this.label13.TabIndex = 9;
            this.label13.Text = "Ciudad:";
            // 
            // dtpFechaFin
            // 
            this.dtpFechaFin.Location = new System.Drawing.Point(170, 138);
            this.dtpFechaFin.Name = "dtpFechaFin";
            this.dtpFechaFin.Size = new System.Drawing.Size(200, 20);
            this.dtpFechaFin.TabIndex = 8;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(68, 145);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(57, 13);
            this.label12.TabIndex = 7;
            this.label12.Text = "Fecha Fin:";
            // 
            // dtpFechaInicio
            // 
            this.dtpFechaInicio.Location = new System.Drawing.Point(170, 102);
            this.dtpFechaInicio.Name = "dtpFechaInicio";
            this.dtpFechaInicio.Size = new System.Drawing.Size(200, 20);
            this.dtpFechaInicio.TabIndex = 6;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(68, 109);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(68, 13);
            this.label11.TabIndex = 5;
            this.label11.Text = "Fecha Inicio:";
            // 
            // txtDescEvento
            // 
            this.txtDescEvento.Location = new System.Drawing.Point(170, 68);
            this.txtDescEvento.Name = "txtDescEvento";
            this.txtDescEvento.Size = new System.Drawing.Size(100, 20);
            this.txtDescEvento.TabIndex = 4;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(68, 75);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(66, 13);
            this.label10.TabIndex = 3;
            this.label10.Text = "Descripción:";
            // 
            // txtNombreEvento
            // 
            this.txtNombreEvento.Location = new System.Drawing.Point(170, 33);
            this.txtNombreEvento.Name = "txtNombreEvento";
            this.txtNombreEvento.Size = new System.Drawing.Size(100, 20);
            this.txtNombreEvento.TabIndex = 2;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(68, 40);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(47, 13);
            this.label9.TabIndex = 1;
            this.label9.Text = "Nombre:";
            // 
            // lblModoEvento
            // 
            this.lblModoEvento.AutoSize = true;
            this.lblModoEvento.Location = new System.Drawing.Point(68, 14);
            this.lblModoEvento.Name = "lblModoEvento";
            this.lblModoEvento.Size = new System.Drawing.Size(83, 13);
            this.lblModoEvento.TabIndex = 0;
            this.lblModoEvento.Text = "MODO: CREAR";
            // 
            // FrmMundo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightGray;
            this.ClientSize = new System.Drawing.Size(808, 460);
            this.Controls.Add(this.tabControlMundo);
            this.Name = "FrmMundo";
            this.Text = "FrmMundo";
            this.Load += new System.EventHandler(this.FrmMundo_Load);
            this.tabControlMundo.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCiudades)).EndInit();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGuardianes)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudNivelGuardian)).EndInit();
            this.tabPage3.ResumeLayout(false);
            this.tabPage3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEventos)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControlMundo;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.DataGridView dgvCiudades;
        private System.Windows.Forms.Button btnLimpiarCiudad;
        private System.Windows.Forms.Button btnGuardarCiudad;
        private System.Windows.Forms.ComboBox cmbNivelPeligro;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtRegion;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtNombreCiudad;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblModoCiudad;
        private System.Windows.Forms.DataGridView dgvGuardianes;
        private System.Windows.Forms.Button btnVerTodosGuardianes;
        private System.Windows.Forms.Button btnFiltrarGuardianes;
        private System.Windows.Forms.Button btnLimpiarGuardian;
        private System.Windows.Forms.Button btnGuardarGuardian;
        private System.Windows.Forms.ComboBox cmbCiudadGuardian;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.NumericUpDown nudNivelGuardian;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ComboBox cmbTipoGuardian;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtNombreGuardian;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lblModoGuardian;
        private System.Windows.Forms.TextBox txtDescEvento;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox txtNombreEvento;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label lblModoEvento;
        private System.Windows.Forms.DataGridView dgvEventos;
        private System.Windows.Forms.Button btnVerTodosEventos;
        private System.Windows.Forms.Button btnVerActivos;
        private System.Windows.Forms.Button btnLimpiarEvento;
        private System.Windows.Forms.Button btnGuardarEvento;
        private System.Windows.Forms.ComboBox cmbCiudadEvento;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.DateTimePicker dtpFechaFin;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.DateTimePicker dtpFechaInicio;
        private System.Windows.Forms.Label label11;
    }
}