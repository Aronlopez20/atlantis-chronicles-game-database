namespace CapaPresentacion
{
    partial class FrmExpediciones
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
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.dgvExpediciones = new System.Windows.Forms.DataGridView();
            this.btnLimpiarExp = new System.Windows.Forms.Button();
            this.btnGuardarExp = new System.Windows.Forms.Button();
            this.cmbCiudadExp = new System.Windows.Forms.ComboBox();
            this.nudRecompensa = new System.Windows.Forms.NumericUpDown();
            this.cmbDificultad = new System.Windows.Forms.ComboBox();
            this.txtDescExp = new System.Windows.Forms.TextBox();
            this.txtNombreExp = new System.Windows.Forms.TextBox();
            this.lblModoExp = new System.Windows.Forms.Label();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.dgvInscripciones = new System.Windows.Forms.DataGridView();
            this.btnVerTodos = new System.Windows.Forms.Button();
            this.btnFiltrarJugador = new System.Windows.Forms.Button();
            this.btnFinalizar = new System.Windows.Forms.Button();
            this.btnIniciar = new System.Windows.Forms.Button();
            this.btnInscribir = new System.Windows.Forms.Button();
            this.cmbResultado = new System.Windows.Forms.ComboBox();
            this.cmbExpedicion = new System.Windows.Forms.ComboBox();
            this.cmbJugador = new System.Windows.Forms.ComboBox();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvExpediciones)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudRecompensa)).BeginInit();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInscripciones)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Location = new System.Drawing.Point(12, 12);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(940, 368);
            this.tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.label5);
            this.tabPage1.Controls.Add(this.label4);
            this.tabPage1.Controls.Add(this.label3);
            this.tabPage1.Controls.Add(this.label2);
            this.tabPage1.Controls.Add(this.label1);
            this.tabPage1.Controls.Add(this.dgvExpediciones);
            this.tabPage1.Controls.Add(this.btnLimpiarExp);
            this.tabPage1.Controls.Add(this.btnGuardarExp);
            this.tabPage1.Controls.Add(this.cmbCiudadExp);
            this.tabPage1.Controls.Add(this.nudRecompensa);
            this.tabPage1.Controls.Add(this.cmbDificultad);
            this.tabPage1.Controls.Add(this.txtDescExp);
            this.tabPage1.Controls.Add(this.txtNombreExp);
            this.tabPage1.Controls.Add(this.lblModoExp);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(932, 342);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Expediciones   ";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(20, 243);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(58, 13);
            this.label5.TabIndex = 13;
            this.label5.Text = "CiudadExp";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(23, 194);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(70, 13);
            this.label4.TabIndex = 12;
            this.label4.Text = "Recompensa";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(20, 152);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(51, 13);
            this.label3.TabIndex = 11;
            this.label3.Text = "Dificultad";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(23, 104);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(50, 13);
            this.label2.TabIndex = 10;
            this.label2.Text = "DescExp";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(20, 54);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(98, 13);
            this.label1.TabIndex = 9;
            this.label1.Text = "Nombre expedicion";
            // 
            // dgvExpediciones
            // 
            this.dgvExpediciones.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvExpediciones.Location = new System.Drawing.Point(291, 30);
            this.dgvExpediciones.Name = "dgvExpediciones";
            this.dgvExpediciones.Size = new System.Drawing.Size(567, 273);
            this.dgvExpediciones.TabIndex = 8;
            // 
            // btnLimpiarExp
            // 
            this.btnLimpiarExp.Location = new System.Drawing.Point(124, 280);
            this.btnLimpiarExp.Name = "btnLimpiarExp";
            this.btnLimpiarExp.Size = new System.Drawing.Size(75, 23);
            this.btnLimpiarExp.TabIndex = 7;
            this.btnLimpiarExp.Text = "Limpiar Exp";
            this.btnLimpiarExp.UseVisualStyleBackColor = true;
            this.btnLimpiarExp.Click += new System.EventHandler(this.btnLimpiarExp_Click);
            // 
            // btnGuardarExp
            // 
            this.btnGuardarExp.Location = new System.Drawing.Point(23, 280);
            this.btnGuardarExp.Name = "btnGuardarExp";
            this.btnGuardarExp.Size = new System.Drawing.Size(75, 23);
            this.btnGuardarExp.TabIndex = 6;
            this.btnGuardarExp.Text = "GuardarExp";
            this.btnGuardarExp.UseVisualStyleBackColor = true;
            this.btnGuardarExp.Click += new System.EventHandler(this.btnGuardarExp_Click);
            // 
            // cmbCiudadExp
            // 
            this.cmbCiudadExp.FormattingEnabled = true;
            this.cmbCiudadExp.Location = new System.Drawing.Point(124, 235);
            this.cmbCiudadExp.Name = "cmbCiudadExp";
            this.cmbCiudadExp.Size = new System.Drawing.Size(121, 21);
            this.cmbCiudadExp.TabIndex = 5;
            // 
            // nudRecompensa
            // 
            this.nudRecompensa.Location = new System.Drawing.Point(124, 187);
            this.nudRecompensa.Name = "nudRecompensa";
            this.nudRecompensa.Size = new System.Drawing.Size(120, 20);
            this.nudRecompensa.TabIndex = 4;
            // 
            // cmbDificultad
            // 
            this.cmbDificultad.FormattingEnabled = true;
            this.cmbDificultad.Location = new System.Drawing.Point(124, 144);
            this.cmbDificultad.Name = "cmbDificultad";
            this.cmbDificultad.Size = new System.Drawing.Size(121, 21);
            this.cmbDificultad.TabIndex = 3;
            // 
            // txtDescExp
            // 
            this.txtDescExp.Location = new System.Drawing.Point(124, 98);
            this.txtDescExp.Name = "txtDescExp";
            this.txtDescExp.Size = new System.Drawing.Size(100, 20);
            this.txtDescExp.TabIndex = 2;
            // 
            // txtNombreExp
            // 
            this.txtNombreExp.Location = new System.Drawing.Point(124, 47);
            this.txtNombreExp.Name = "txtNombreExp";
            this.txtNombreExp.Size = new System.Drawing.Size(100, 20);
            this.txtNombreExp.TabIndex = 1;
            // 
            // lblModoExp
            // 
            this.lblModoExp.AutoSize = true;
            this.lblModoExp.Location = new System.Drawing.Point(20, 17);
            this.lblModoExp.Name = "lblModoExp";
            this.lblModoExp.Size = new System.Drawing.Size(83, 13);
            this.lblModoExp.TabIndex = 0;
            this.lblModoExp.Text = "MODO: CREAR";
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.label8);
            this.tabPage2.Controls.Add(this.label7);
            this.tabPage2.Controls.Add(this.label6);
            this.tabPage2.Controls.Add(this.dgvInscripciones);
            this.tabPage2.Controls.Add(this.btnVerTodos);
            this.tabPage2.Controls.Add(this.btnFiltrarJugador);
            this.tabPage2.Controls.Add(this.btnFinalizar);
            this.tabPage2.Controls.Add(this.btnIniciar);
            this.tabPage2.Controls.Add(this.btnInscribir);
            this.tabPage2.Controls.Add(this.cmbResultado);
            this.tabPage2.Controls.Add(this.cmbExpedicion);
            this.tabPage2.Controls.Add(this.cmbJugador);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(932, 342);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Inscripciones  ";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(20, 138);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(160, 13);
            this.label8.TabIndex = 11;
            this.label8.Text = "Victoria / Derrota / Abandonada";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(20, 85);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(117, 13);
            this.label7.TabIndex = 10;
            this.label7.Text = "Seleccionar expedición";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(20, 28);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(101, 13);
            this.label6.TabIndex = 9;
            this.label6.Text = "Seleccionar jugador";
            // 
            // dgvInscripciones
            // 
            this.dgvInscripciones.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvInscripciones.Location = new System.Drawing.Point(342, 21);
            this.dgvInscripciones.Name = "dgvInscripciones";
            this.dgvInscripciones.Size = new System.Drawing.Size(592, 221);
            this.dgvInscripciones.TabIndex = 8;
            // 
            // btnVerTodos
            // 
            this.btnVerTodos.Location = new System.Drawing.Point(171, 219);
            this.btnVerTodos.Name = "btnVerTodos";
            this.btnVerTodos.Size = new System.Drawing.Size(75, 23);
            this.btnVerTodos.TabIndex = 7;
            this.btnVerTodos.Text = "VerTodos";
            this.btnVerTodos.UseVisualStyleBackColor = true;
            this.btnVerTodos.Click += new System.EventHandler(this.btnVerTodos_Click);
            // 
            // btnFiltrarJugador
            // 
            this.btnFiltrarJugador.Location = new System.Drawing.Point(62, 219);
            this.btnFiltrarJugador.Name = "btnFiltrarJugador";
            this.btnFiltrarJugador.Size = new System.Drawing.Size(75, 23);
            this.btnFiltrarJugador.TabIndex = 6;
            this.btnFiltrarJugador.Text = "FiltrarJugador";
            this.btnFiltrarJugador.UseVisualStyleBackColor = true;
            this.btnFiltrarJugador.Click += new System.EventHandler(this.btnFiltrarJugador_Click);
            // 
            // btnFinalizar
            // 
            this.btnFinalizar.Location = new System.Drawing.Point(232, 176);
            this.btnFinalizar.Name = "btnFinalizar";
            this.btnFinalizar.Size = new System.Drawing.Size(75, 23);
            this.btnFinalizar.TabIndex = 5;
            this.btnFinalizar.Text = "btnFinalizar";
            this.btnFinalizar.UseVisualStyleBackColor = true;
            this.btnFinalizar.Click += new System.EventHandler(this.btnFinalizar_Click);
            // 
            // btnIniciar
            // 
            this.btnIniciar.Location = new System.Drawing.Point(129, 176);
            this.btnIniciar.Name = "btnIniciar";
            this.btnIniciar.Size = new System.Drawing.Size(76, 23);
            this.btnIniciar.TabIndex = 4;
            this.btnIniciar.Text = "Registrar inicio";
            this.btnIniciar.UseVisualStyleBackColor = true;
            this.btnIniciar.Click += new System.EventHandler(this.btnIniciar_Click);
            // 
            // btnInscribir
            // 
            this.btnInscribir.Location = new System.Drawing.Point(23, 176);
            this.btnInscribir.Name = "btnInscribir";
            this.btnInscribir.Size = new System.Drawing.Size(75, 23);
            this.btnInscribir.TabIndex = 3;
            this.btnInscribir.Text = "Inscribir jugador";
            this.btnInscribir.UseVisualStyleBackColor = true;
            this.btnInscribir.Click += new System.EventHandler(this.btnInscribir_Click);
            // 
            // cmbResultado
            // 
            this.cmbResultado.FormattingEnabled = true;
            this.cmbResultado.Location = new System.Drawing.Point(186, 130);
            this.cmbResultado.Name = "cmbResultado";
            this.cmbResultado.Size = new System.Drawing.Size(121, 21);
            this.cmbResultado.TabIndex = 2;
            // 
            // cmbExpedicion
            // 
            this.cmbExpedicion.FormattingEnabled = true;
            this.cmbExpedicion.Location = new System.Drawing.Point(186, 77);
            this.cmbExpedicion.Name = "cmbExpedicion";
            this.cmbExpedicion.Size = new System.Drawing.Size(121, 21);
            this.cmbExpedicion.TabIndex = 1;
            // 
            // cmbJugador
            // 
            this.cmbJugador.FormattingEnabled = true;
            this.cmbJugador.Location = new System.Drawing.Point(186, 20);
            this.cmbJugador.Name = "cmbJugador";
            this.cmbJugador.Size = new System.Drawing.Size(121, 21);
            this.cmbJugador.TabIndex = 0;
            // 
            // FrmExpediciones
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightGray;
            this.ClientSize = new System.Drawing.Size(980, 419);
            this.Controls.Add(this.tabControl1);
            this.Name = "FrmExpediciones";
            this.Text = "FrmExpediciones";
            this.Load += new System.EventHandler(this.FrmExpediciones_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvExpediciones)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudRecompensa)).EndInit();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInscripciones)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.DataGridView dgvExpediciones;
        private System.Windows.Forms.Button btnLimpiarExp;
        private System.Windows.Forms.Button btnGuardarExp;
        private System.Windows.Forms.ComboBox cmbCiudadExp;
        private System.Windows.Forms.NumericUpDown nudRecompensa;
        private System.Windows.Forms.ComboBox cmbDificultad;
        private System.Windows.Forms.TextBox txtDescExp;
        private System.Windows.Forms.TextBox txtNombreExp;
        private System.Windows.Forms.Label lblModoExp;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cmbJugador;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.DataGridView dgvInscripciones;
        private System.Windows.Forms.Button btnVerTodos;
        private System.Windows.Forms.Button btnFiltrarJugador;
        private System.Windows.Forms.Button btnFinalizar;
        private System.Windows.Forms.Button btnIniciar;
        private System.Windows.Forms.Button btnInscribir;
        private System.Windows.Forms.ComboBox cmbResultado;
        private System.Windows.Forms.ComboBox cmbExpedicion;
    }
}