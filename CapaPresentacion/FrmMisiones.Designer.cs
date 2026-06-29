namespace CapaPresentacion
{
    partial class FrmMisiones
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
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.dgvMisiones = new System.Windows.Forms.DataGridView();
            this.btnLimpiarMision = new System.Windows.Forms.Button();
            this.btnGuardarMision = new System.Windows.Forms.Button();
            this.cmbDificultadMision = new System.Windows.Forms.ComboBox();
            this.txtRecompensa = new System.Windows.Forms.TextBox();
            this.txtDescMision = new System.Windows.Forms.TextBox();
            this.txtNombreMision = new System.Windows.Forms.TextBox();
            this.lblModoMision = new System.Windows.Forms.Label();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.dgvAsignaciones = new System.Windows.Forms.DataGridView();
            this.btnVerTodasM = new System.Windows.Forms.Button();
            this.btnFiltrarJugadorM = new System.Windows.Forms.Button();
            this.btnFiltrarEstado = new System.Windows.Forms.Button();
            this.btnCompletar = new System.Windows.Forms.Button();
            this.btnEnProgreso = new System.Windows.Forms.Button();
            this.btnAsignar = new System.Windows.Forms.Button();
            this.cmbFiltroEstado = new System.Windows.Forms.ComboBox();
            this.cmbMision = new System.Windows.Forms.ComboBox();
            this.cmbJugadorM = new System.Windows.Forms.ComboBox();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMisiones)).BeginInit();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAsignaciones)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Location = new System.Drawing.Point(12, 12);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(838, 404);
            this.tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.label4);
            this.tabPage1.Controls.Add(this.label3);
            this.tabPage1.Controls.Add(this.label2);
            this.tabPage1.Controls.Add(this.label1);
            this.tabPage1.Controls.Add(this.dgvMisiones);
            this.tabPage1.Controls.Add(this.btnLimpiarMision);
            this.tabPage1.Controls.Add(this.btnGuardarMision);
            this.tabPage1.Controls.Add(this.cmbDificultadMision);
            this.tabPage1.Controls.Add(this.txtRecompensa);
            this.tabPage1.Controls.Add(this.txtDescMision);
            this.tabPage1.Controls.Add(this.txtNombreMision);
            this.tabPage1.Controls.Add(this.lblModoMision);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(830, 378);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Misiones       ";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(18, 203);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(81, 13);
            this.label4.TabIndex = 11;
            this.label4.Text = "DificultadMision";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(18, 158);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(70, 13);
            this.label3.TabIndex = 10;
            this.label3.Text = "Recompensa";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(18, 105);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(62, 13);
            this.label2.TabIndex = 9;
            this.label2.Text = "DescMision";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(15, 54);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(74, 13);
            this.label1.TabIndex = 8;
            this.label1.Text = "NombreMision";
            // 
            // dgvMisiones
            // 
            this.dgvMisiones.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMisiones.Location = new System.Drawing.Point(280, 18);
            this.dgvMisiones.Name = "dgvMisiones";
            this.dgvMisiones.Size = new System.Drawing.Size(532, 252);
            this.dgvMisiones.TabIndex = 7;
            // 
            // btnLimpiarMision
            // 
            this.btnLimpiarMision.Location = new System.Drawing.Point(138, 247);
            this.btnLimpiarMision.Name = "btnLimpiarMision";
            this.btnLimpiarMision.Size = new System.Drawing.Size(75, 23);
            this.btnLimpiarMision.TabIndex = 6;
            this.btnLimpiarMision.Text = "LimpiarMision";
            this.btnLimpiarMision.UseVisualStyleBackColor = true;
            this.btnLimpiarMision.Click += new System.EventHandler(this.btnLimpiarMision_Click);
            // 
            // btnGuardarMision
            // 
            this.btnGuardarMision.Location = new System.Drawing.Point(21, 247);
            this.btnGuardarMision.Name = "btnGuardarMision";
            this.btnGuardarMision.Size = new System.Drawing.Size(99, 23);
            this.btnGuardarMision.TabIndex = 5;
            this.btnGuardarMision.Text = "GuardarMision";
            this.btnGuardarMision.UseVisualStyleBackColor = true;
            this.btnGuardarMision.Click += new System.EventHandler(this.btnGuardarMision_Click);
            // 
            // cmbDificultadMision
            // 
            this.cmbDificultadMision.FormattingEnabled = true;
            this.cmbDificultadMision.Location = new System.Drawing.Point(117, 195);
            this.cmbDificultadMision.Name = "cmbDificultadMision";
            this.cmbDificultadMision.Size = new System.Drawing.Size(121, 21);
            this.cmbDificultadMision.TabIndex = 4;
            // 
            // txtRecompensa
            // 
            this.txtRecompensa.Location = new System.Drawing.Point(138, 151);
            this.txtRecompensa.Name = "txtRecompensa";
            this.txtRecompensa.Size = new System.Drawing.Size(100, 20);
            this.txtRecompensa.TabIndex = 3;
            // 
            // txtDescMision
            // 
            this.txtDescMision.Location = new System.Drawing.Point(138, 102);
            this.txtDescMision.Name = "txtDescMision";
            this.txtDescMision.Size = new System.Drawing.Size(100, 20);
            this.txtDescMision.TabIndex = 2;
            // 
            // txtNombreMision
            // 
            this.txtNombreMision.Location = new System.Drawing.Point(138, 47);
            this.txtNombreMision.Name = "txtNombreMision";
            this.txtNombreMision.Size = new System.Drawing.Size(100, 20);
            this.txtNombreMision.TabIndex = 1;
            // 
            // lblModoMision
            // 
            this.lblModoMision.AutoSize = true;
            this.lblModoMision.Location = new System.Drawing.Point(89, 18);
            this.lblModoMision.Name = "lblModoMision";
            this.lblModoMision.Size = new System.Drawing.Size(64, 13);
            this.lblModoMision.TabIndex = 0;
            this.lblModoMision.Text = "ModoMision";
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.label7);
            this.tabPage2.Controls.Add(this.label6);
            this.tabPage2.Controls.Add(this.label5);
            this.tabPage2.Controls.Add(this.dgvAsignaciones);
            this.tabPage2.Controls.Add(this.btnVerTodasM);
            this.tabPage2.Controls.Add(this.btnFiltrarJugadorM);
            this.tabPage2.Controls.Add(this.btnFiltrarEstado);
            this.tabPage2.Controls.Add(this.btnCompletar);
            this.tabPage2.Controls.Add(this.btnEnProgreso);
            this.tabPage2.Controls.Add(this.btnAsignar);
            this.tabPage2.Controls.Add(this.cmbFiltroEstado);
            this.tabPage2.Controls.Add(this.cmbMision);
            this.tabPage2.Controls.Add(this.cmbJugadorM);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(830, 378);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Asignaciones   ";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(20, 127);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(82, 13);
            this.label7.TabIndex = 12;
            this.label7.Text = "cmbFiltroEstado";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(17, 71);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(95, 13);
            this.label6.TabIndex = 11;
            this.label6.Text = "Seleccionar misión";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(20, 22);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(101, 13);
            this.label5.TabIndex = 10;
            this.label5.Text = "Seleccionar jugador";
            // 
            // dgvAsignaciones
            // 
            this.dgvAsignaciones.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAsignaciones.Location = new System.Drawing.Point(20, 208);
            this.dgvAsignaciones.Name = "dgvAsignaciones";
            this.dgvAsignaciones.Size = new System.Drawing.Size(792, 151);
            this.dgvAsignaciones.TabIndex = 9;
            // 
            // btnVerTodasM
            // 
            this.btnVerTodasM.Location = new System.Drawing.Point(482, 168);
            this.btnVerTodasM.Name = "btnVerTodasM";
            this.btnVerTodasM.Size = new System.Drawing.Size(75, 23);
            this.btnVerTodasM.TabIndex = 8;
            this.btnVerTodasM.Text = "VerTodasM";
            this.btnVerTodasM.UseVisualStyleBackColor = true;
            this.btnVerTodasM.Click += new System.EventHandler(this.btnVerTodasM_Click);
            // 
            // btnFiltrarJugadorM
            // 
            this.btnFiltrarJugadorM.Location = new System.Drawing.Point(389, 168);
            this.btnFiltrarJugadorM.Name = "btnFiltrarJugadorM";
            this.btnFiltrarJugadorM.Size = new System.Drawing.Size(75, 23);
            this.btnFiltrarJugadorM.TabIndex = 7;
            this.btnFiltrarJugadorM.Text = "FiltrarJugadorM";
            this.btnFiltrarJugadorM.UseVisualStyleBackColor = true;
            this.btnFiltrarJugadorM.Click += new System.EventHandler(this.btnFiltrarJugadorM_Click);
            // 
            // btnFiltrarEstado
            // 
            this.btnFiltrarEstado.Location = new System.Drawing.Point(298, 168);
            this.btnFiltrarEstado.Name = "btnFiltrarEstado";
            this.btnFiltrarEstado.Size = new System.Drawing.Size(75, 23);
            this.btnFiltrarEstado.TabIndex = 6;
            this.btnFiltrarEstado.Text = "FiltrarEstado";
            this.btnFiltrarEstado.UseVisualStyleBackColor = true;
            this.btnFiltrarEstado.Click += new System.EventHandler(this.btnFiltrarEstado_Click);
            // 
            // btnCompletar
            // 
            this.btnCompletar.Location = new System.Drawing.Point(207, 168);
            this.btnCompletar.Name = "btnCompletar";
            this.btnCompletar.Size = new System.Drawing.Size(75, 23);
            this.btnCompletar.TabIndex = 5;
            this.btnCompletar.Text = "Completar";
            this.btnCompletar.UseVisualStyleBackColor = true;
            this.btnCompletar.Click += new System.EventHandler(this.btnCompletar_Click);
            // 
            // btnEnProgreso
            // 
            this.btnEnProgreso.Location = new System.Drawing.Point(114, 168);
            this.btnEnProgreso.Name = "btnEnProgreso";
            this.btnEnProgreso.Size = new System.Drawing.Size(75, 23);
            this.btnEnProgreso.TabIndex = 4;
            this.btnEnProgreso.Text = "EnProgreso";
            this.btnEnProgreso.UseVisualStyleBackColor = true;
            this.btnEnProgreso.Click += new System.EventHandler(this.btnEnProgreso_Click);
            // 
            // btnAsignar
            // 
            this.btnAsignar.Location = new System.Drawing.Point(23, 168);
            this.btnAsignar.Name = "btnAsignar";
            this.btnAsignar.Size = new System.Drawing.Size(75, 23);
            this.btnAsignar.TabIndex = 3;
            this.btnAsignar.Text = "Asignar";
            this.btnAsignar.UseVisualStyleBackColor = true;
            this.btnAsignar.Click += new System.EventHandler(this.btnAsignar_Click);
            // 
            // cmbFiltroEstado
            // 
            this.cmbFiltroEstado.FormattingEnabled = true;
            this.cmbFiltroEstado.Location = new System.Drawing.Point(123, 119);
            this.cmbFiltroEstado.Name = "cmbFiltroEstado";
            this.cmbFiltroEstado.Size = new System.Drawing.Size(121, 21);
            this.cmbFiltroEstado.TabIndex = 2;
            // 
            // cmbMision
            // 
            this.cmbMision.FormattingEnabled = true;
            this.cmbMision.Location = new System.Drawing.Point(123, 63);
            this.cmbMision.Name = "cmbMision";
            this.cmbMision.Size = new System.Drawing.Size(121, 21);
            this.cmbMision.TabIndex = 1;
            // 
            // cmbJugadorM
            // 
            this.cmbJugadorM.FormattingEnabled = true;
            this.cmbJugadorM.Location = new System.Drawing.Point(123, 15);
            this.cmbJugadorM.Name = "cmbJugadorM";
            this.cmbJugadorM.Size = new System.Drawing.Size(121, 21);
            this.cmbJugadorM.TabIndex = 0;
            // 
            // FrmMisiones
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightGray;
            this.ClientSize = new System.Drawing.Size(881, 441);
            this.Controls.Add(this.tabControl1);
            this.Name = "FrmMisiones";
            this.Text = "FrmMisiones";
            this.Load += new System.EventHandler(this.FrmMisiones_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMisiones)).EndInit();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAsignaciones)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.DataGridView dgvMisiones;
        private System.Windows.Forms.Button btnLimpiarMision;
        private System.Windows.Forms.Button btnGuardarMision;
        private System.Windows.Forms.ComboBox cmbDificultadMision;
        private System.Windows.Forms.TextBox txtRecompensa;
        private System.Windows.Forms.TextBox txtDescMision;
        private System.Windows.Forms.TextBox txtNombreMision;
        private System.Windows.Forms.Label lblModoMision;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnVerTodasM;
        private System.Windows.Forms.Button btnFiltrarJugadorM;
        private System.Windows.Forms.Button btnFiltrarEstado;
        private System.Windows.Forms.Button btnCompletar;
        private System.Windows.Forms.Button btnEnProgreso;
        private System.Windows.Forms.Button btnAsignar;
        private System.Windows.Forms.ComboBox cmbFiltroEstado;
        private System.Windows.Forms.ComboBox cmbMision;
        private System.Windows.Forms.ComboBox cmbJugadorM;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.DataGridView dgvAsignaciones;
    }
}