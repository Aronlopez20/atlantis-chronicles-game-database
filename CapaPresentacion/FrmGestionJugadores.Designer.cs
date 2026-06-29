namespace CapaPresentacion
{
    partial class FrmGestionJugadores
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
            this.cmbUsuario = new System.Windows.Forms.ComboBox();
            this.txtNombrePersonaje = new System.Windows.Forms.TextBox();
            this.cmbClase = new System.Windows.Forms.ComboBox();
            this.nudNivel = new System.Windows.Forms.NumericUpDown();
            this.nudExperiencia = new System.Windows.Forms.NumericUpDown();
            this.nudSalud = new System.Windows.Forms.NumericUpDown();
            this.nudEnergia = new System.Windows.Forms.NumericUpDown();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.dgvJugadores = new System.Windows.Forms.DataGridView();
            this.lblAsignar = new System.Windows.Forms.Label();
            this.lblnombrep = new System.Windows.Forms.Label();
            this.lblclase = new System.Windows.Forms.Label();
            this.lblnivel = new System.Windows.Forms.Label();
            this.lblexperiencia = new System.Windows.Forms.Label();
            this.lblsalud = new System.Windows.Forms.Label();
            this.lblenergia = new System.Windows.Forms.Label();
            this.lblModo = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            ((System.ComponentModel.ISupportInitialize)(this.nudNivel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudExperiencia)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudSalud)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudEnergia)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvJugadores)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // cmbUsuario
            // 
            this.cmbUsuario.FormattingEnabled = true;
            this.cmbUsuario.Location = new System.Drawing.Point(184, 20);
            this.cmbUsuario.Name = "cmbUsuario";
            this.cmbUsuario.Size = new System.Drawing.Size(121, 21);
            this.cmbUsuario.TabIndex = 0;
            // 
            // txtNombrePersonaje
            // 
            this.txtNombrePersonaje.Location = new System.Drawing.Point(184, 65);
            this.txtNombrePersonaje.Name = "txtNombrePersonaje";
            this.txtNombrePersonaje.Size = new System.Drawing.Size(100, 20);
            this.txtNombrePersonaje.TabIndex = 1;
            // 
            // cmbClase
            // 
            this.cmbClase.FormattingEnabled = true;
            this.cmbClase.Location = new System.Drawing.Point(183, 114);
            this.cmbClase.Name = "cmbClase";
            this.cmbClase.Size = new System.Drawing.Size(121, 21);
            this.cmbClase.TabIndex = 2;
            // 
            // nudNivel
            // 
            this.nudNivel.Location = new System.Drawing.Point(183, 162);
            this.nudNivel.Name = "nudNivel";
            this.nudNivel.Size = new System.Drawing.Size(120, 20);
            this.nudNivel.TabIndex = 3;
            // 
            // nudExperiencia
            // 
            this.nudExperiencia.Location = new System.Drawing.Point(183, 209);
            this.nudExperiencia.Name = "nudExperiencia";
            this.nudExperiencia.Size = new System.Drawing.Size(120, 20);
            this.nudExperiencia.TabIndex = 4;
            // 
            // nudSalud
            // 
            this.nudSalud.Location = new System.Drawing.Point(183, 252);
            this.nudSalud.Name = "nudSalud";
            this.nudSalud.Size = new System.Drawing.Size(120, 20);
            this.nudSalud.TabIndex = 5;
            // 
            // nudEnergia
            // 
            this.nudEnergia.Location = new System.Drawing.Point(183, 306);
            this.nudEnergia.Name = "nudEnergia";
            this.nudEnergia.Size = new System.Drawing.Size(120, 20);
            this.nudEnergia.TabIndex = 6;
            // 
            // btnGuardar
            // 
            this.btnGuardar.Location = new System.Drawing.Point(0, 367);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(98, 23);
            this.btnGuardar.TabIndex = 7;
            this.btnGuardar.Text = "Crear / Editar";
            this.btnGuardar.UseVisualStyleBackColor = true;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.Location = new System.Drawing.Point(113, 367);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(80, 23);
            this.btnLimpiar.TabIndex = 8;
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.UseVisualStyleBackColor = true;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            // 
            // dgvJugadores
            // 
            this.dgvJugadores.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvJugadores.Location = new System.Drawing.Point(18, 19);
            this.dgvJugadores.Name = "dgvJugadores";
            this.dgvJugadores.Size = new System.Drawing.Size(543, 374);
            this.dgvJugadores.TabIndex = 9;
            // 
            // lblAsignar
            // 
            this.lblAsignar.AutoSize = true;
            this.lblAsignar.Location = new System.Drawing.Point(19, 27);
            this.lblAsignar.Name = "lblAsignar";
            this.lblAsignar.Size = new System.Drawing.Size(79, 13);
            this.lblAsignar.TabIndex = 10;
            this.lblAsignar.Text = "Asignar usuario";
            // 
            // lblnombrep
            // 
            this.lblnombrep.AutoSize = true;
            this.lblnombrep.Location = new System.Drawing.Point(19, 72);
            this.lblnombrep.Name = "lblnombrep";
            this.lblnombrep.Size = new System.Drawing.Size(110, 13);
            this.lblnombrep.TabIndex = 11;
            this.lblnombrep.Text = "Nombre del personaje";
            // 
            // lblclase
            // 
            this.lblclase.AutoSize = true;
            this.lblclase.Location = new System.Drawing.Point(19, 122);
            this.lblclase.Name = "lblclase";
            this.lblclase.Size = new System.Drawing.Size(147, 13);
            this.lblclase.TabIndex = 12;
            this.lblclase.Text = "Guerrero / Mago / Explorador";
            // 
            // lblnivel
            // 
            this.lblnivel.AutoSize = true;
            this.lblnivel.Location = new System.Drawing.Point(19, 169);
            this.lblnivel.Name = "lblnivel";
            this.lblnivel.Size = new System.Drawing.Size(67, 13);
            this.lblnivel.TabIndex = 13;
            this.lblnivel.Text = "Nivel (mín 1)";
            // 
            // lblexperiencia
            // 
            this.lblexperiencia.AutoSize = true;
            this.lblexperiencia.Location = new System.Drawing.Point(19, 216);
            this.lblexperiencia.Name = "lblexperiencia";
            this.lblexperiencia.Size = new System.Drawing.Size(62, 13);
            this.lblexperiencia.TabIndex = 14;
            this.lblexperiencia.Text = "Experiencia";
            // 
            // lblsalud
            // 
            this.lblsalud.AutoSize = true;
            this.lblsalud.Location = new System.Drawing.Point(19, 259);
            this.lblsalud.Name = "lblsalud";
            this.lblsalud.Size = new System.Drawing.Size(116, 13);
            this.lblsalud.TabIndex = 15;
            this.lblsalud.Text = "Salud (mín 1, máx 999)";
            // 
            // lblenergia
            // 
            this.lblenergia.AutoSize = true;
            this.lblenergia.Location = new System.Drawing.Point(19, 313);
            this.lblenergia.Name = "lblenergia";
            this.lblenergia.Size = new System.Drawing.Size(127, 13);
            this.lblenergia.TabIndex = 16;
            this.lblenergia.Text = "Energía (mín 1, máx 999)";
            // 
            // lblModo
            // 
            this.lblModo.AutoSize = true;
            this.lblModo.Location = new System.Drawing.Point(217, 372);
            this.lblModo.Name = "lblModo";
            this.lblModo.Size = new System.Drawing.Size(35, 13);
            this.lblModo.TabIndex = 17;
            this.lblModo.Text = "label8";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.lblAsignar);
            this.groupBox1.Controls.Add(this.cmbUsuario);
            this.groupBox1.Controls.Add(this.lblModo);
            this.groupBox1.Controls.Add(this.txtNombrePersonaje);
            this.groupBox1.Controls.Add(this.lblenergia);
            this.groupBox1.Controls.Add(this.cmbClase);
            this.groupBox1.Controls.Add(this.lblsalud);
            this.groupBox1.Controls.Add(this.nudNivel);
            this.groupBox1.Controls.Add(this.lblexperiencia);
            this.groupBox1.Controls.Add(this.nudExperiencia);
            this.groupBox1.Controls.Add(this.lblnivel);
            this.groupBox1.Controls.Add(this.nudSalud);
            this.groupBox1.Controls.Add(this.lblclase);
            this.groupBox1.Controls.Add(this.nudEnergia);
            this.groupBox1.Controls.Add(this.lblnombrep);
            this.groupBox1.Controls.Add(this.btnGuardar);
            this.groupBox1.Controls.Add(this.btnLimpiar);
            this.groupBox1.Location = new System.Drawing.Point(12, 19);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(328, 408);
            this.groupBox1.TabIndex = 18;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "groupBox1";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.dgvJugadores);
            this.groupBox2.Location = new System.Drawing.Point(356, 28);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(580, 399);
            this.groupBox2.TabIndex = 19;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "groupBox2";
            // 
            // FrmGestionJugadores
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightGray;
            this.ClientSize = new System.Drawing.Size(948, 485);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Name = "FrmGestionJugadores";
            this.Text = "FrmGestionJugadores";
            this.Load += new System.EventHandler(this.FrmGestionJugadores_Load);
            ((System.ComponentModel.ISupportInitialize)(this.nudNivel)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudExperiencia)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudSalud)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudEnergia)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvJugadores)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ComboBox cmbUsuario;
        private System.Windows.Forms.TextBox txtNombrePersonaje;
        private System.Windows.Forms.ComboBox cmbClase;
        private System.Windows.Forms.NumericUpDown nudNivel;
        private System.Windows.Forms.NumericUpDown nudExperiencia;
        private System.Windows.Forms.NumericUpDown nudSalud;
        private System.Windows.Forms.NumericUpDown nudEnergia;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.DataGridView dgvJugadores;
        private System.Windows.Forms.Label lblAsignar;
        private System.Windows.Forms.Label lblnombrep;
        private System.Windows.Forms.Label lblclase;
        private System.Windows.Forms.Label lblnivel;
        private System.Windows.Forms.Label lblexperiencia;
        private System.Windows.Forms.Label lblsalud;
        private System.Windows.Forms.Label lblenergia;
        private System.Windows.Forms.Label lblModo;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
    }
}