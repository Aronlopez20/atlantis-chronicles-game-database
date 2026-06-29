namespace CapaPresentacion
{
    partial class FrmDashboard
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
            this.components = new System.ComponentModel.Container();
            this.lblBienvenida = new System.Windows.Forms.Label();
            this.lblFecha = new System.Windows.Forms.Label();
            this.lblIdUsuario = new System.Windows.Forms.Label();
            this.timerReloj = new System.Windows.Forms.Timer(this.components);
            this.btnUsuarios = new System.Windows.Forms.Button();
            this.btnJugadores = new System.Windows.Forms.Button();
            this.btnMundo = new System.Windows.Forms.Button();
            this.btnExpediciones = new System.Windows.Forms.Button();
            this.btnMisiones = new System.Windows.Forms.Button();
            this.btnInventario = new System.Windows.Forms.Button();
            this.btnObjetos = new System.Windows.Forms.Button();
            this.btnAuditoria = new System.Windows.Forms.Button();
            this.btnCerrarSesion = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblBienvenida
            // 
            this.lblBienvenida.AutoSize = true;
            this.lblBienvenida.Location = new System.Drawing.Point(33, 25);
            this.lblBienvenida.Name = "lblBienvenida";
            this.lblBienvenida.Size = new System.Drawing.Size(35, 13);
            this.lblBienvenida.TabIndex = 0;
            this.lblBienvenida.Text = "label1";
            // 
            // lblFecha
            // 
            this.lblFecha.AutoSize = true;
            this.lblFecha.Location = new System.Drawing.Point(33, 76);
            this.lblFecha.Name = "lblFecha";
            this.lblFecha.Size = new System.Drawing.Size(35, 13);
            this.lblFecha.TabIndex = 1;
            this.lblFecha.Text = "label2";
            // 
            // lblIdUsuario
            // 
            this.lblIdUsuario.AutoSize = true;
            this.lblIdUsuario.Location = new System.Drawing.Point(33, 127);
            this.lblIdUsuario.Name = "lblIdUsuario";
            this.lblIdUsuario.Size = new System.Drawing.Size(35, 13);
            this.lblIdUsuario.TabIndex = 2;
            this.lblIdUsuario.Text = "label3";
            // 
            // timerReloj
            // 
            this.timerReloj.Enabled = true;
            this.timerReloj.Interval = 1000;
            // 
            // btnUsuarios
            // 
            this.btnUsuarios.Location = new System.Drawing.Point(48, 49);
            this.btnUsuarios.Name = "btnUsuarios";
            this.btnUsuarios.Size = new System.Drawing.Size(95, 40);
            this.btnUsuarios.TabIndex = 3;
            this.btnUsuarios.Text = "Módulo Usuarios";
            this.btnUsuarios.UseVisualStyleBackColor = true;
            this.btnUsuarios.Click += new System.EventHandler(this.btnUsuarios_Click);
            // 
            // btnJugadores
            // 
            this.btnJugadores.Location = new System.Drawing.Point(195, 49);
            this.btnJugadores.Name = "btnJugadores";
            this.btnJugadores.Size = new System.Drawing.Size(95, 40);
            this.btnJugadores.TabIndex = 4;
            this.btnJugadores.Text = "Módulo Jugadores";
            this.btnJugadores.UseVisualStyleBackColor = true;
            this.btnJugadores.Click += new System.EventHandler(this.btnJugadores_Click);
            // 
            // btnMundo
            // 
            this.btnMundo.Location = new System.Drawing.Point(349, 49);
            this.btnMundo.Name = "btnMundo";
            this.btnMundo.Size = new System.Drawing.Size(95, 40);
            this.btnMundo.TabIndex = 5;
            this.btnMundo.Text = "Módulo Mundo";
            this.btnMundo.UseVisualStyleBackColor = true;
            this.btnMundo.Click += new System.EventHandler(this.btnMundo_Click);
            // 
            // btnExpediciones
            // 
            this.btnExpediciones.Location = new System.Drawing.Point(48, 127);
            this.btnExpediciones.Name = "btnExpediciones";
            this.btnExpediciones.Size = new System.Drawing.Size(95, 40);
            this.btnExpediciones.TabIndex = 6;
            this.btnExpediciones.Text = "Módulo Expediciones";
            this.btnExpediciones.UseVisualStyleBackColor = true;
            this.btnExpediciones.Click += new System.EventHandler(this.btnExpediciones_Click);
            // 
            // btnMisiones
            // 
            this.btnMisiones.Location = new System.Drawing.Point(195, 127);
            this.btnMisiones.Name = "btnMisiones";
            this.btnMisiones.Size = new System.Drawing.Size(95, 40);
            this.btnMisiones.TabIndex = 7;
            this.btnMisiones.Text = "Módulo Misiones";
            this.btnMisiones.UseVisualStyleBackColor = true;
            this.btnMisiones.Click += new System.EventHandler(this.btnMisiones_Click);
            // 
            // btnInventario
            // 
            this.btnInventario.Location = new System.Drawing.Point(349, 127);
            this.btnInventario.Name = "btnInventario";
            this.btnInventario.Size = new System.Drawing.Size(95, 40);
            this.btnInventario.TabIndex = 8;
            this.btnInventario.Text = "Módulo Inventario";
            this.btnInventario.UseVisualStyleBackColor = true;
            this.btnInventario.Click += new System.EventHandler(this.btnInventario_Click);
            // 
            // btnObjetos
            // 
            this.btnObjetos.Location = new System.Drawing.Point(48, 223);
            this.btnObjetos.Name = "btnObjetos";
            this.btnObjetos.Size = new System.Drawing.Size(95, 40);
            this.btnObjetos.TabIndex = 9;
            this.btnObjetos.Text = "Módulo Objetos";
            this.btnObjetos.UseVisualStyleBackColor = true;
            this.btnObjetos.Click += new System.EventHandler(this.btnObjetos_Click);
            // 
            // btnAuditoria
            // 
            this.btnAuditoria.Location = new System.Drawing.Point(195, 223);
            this.btnAuditoria.Name = "btnAuditoria";
            this.btnAuditoria.Size = new System.Drawing.Size(95, 40);
            this.btnAuditoria.TabIndex = 10;
            this.btnAuditoria.Text = "Módulo Auditoría";
            this.btnAuditoria.UseVisualStyleBackColor = true;
            this.btnAuditoria.Click += new System.EventHandler(this.btnAuditoria_Click);
            // 
            // btnCerrarSesion
            // 
            this.btnCerrarSesion.Location = new System.Drawing.Point(349, 223);
            this.btnCerrarSesion.Name = "btnCerrarSesion";
            this.btnCerrarSesion.Size = new System.Drawing.Size(95, 40);
            this.btnCerrarSesion.TabIndex = 11;
            this.btnCerrarSesion.Text = "Cerrar sesión";
            this.btnCerrarSesion.UseVisualStyleBackColor = true;
            this.btnCerrarSesion.Click += new System.EventHandler(this.btnCerrarSesion_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.lblBienvenida);
            this.groupBox1.Controls.Add(this.lblFecha);
            this.groupBox1.Controls.Add(this.lblIdUsuario);
            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(209, 154);
            this.groupBox1.TabIndex = 12;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "groupBox1";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.btnUsuarios);
            this.groupBox2.Controls.Add(this.btnJugadores);
            this.groupBox2.Controls.Add(this.btnCerrarSesion);
            this.groupBox2.Controls.Add(this.btnMundo);
            this.groupBox2.Controls.Add(this.btnAuditoria);
            this.groupBox2.Controls.Add(this.btnExpediciones);
            this.groupBox2.Controls.Add(this.btnObjetos);
            this.groupBox2.Controls.Add(this.btnMisiones);
            this.groupBox2.Controls.Add(this.btnInventario);
            this.groupBox2.Location = new System.Drawing.Point(227, 12);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(480, 298);
            this.groupBox2.TabIndex = 13;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "groupBox2";
            // 
            // FrmDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightGray;
            this.ClientSize = new System.Drawing.Size(977, 505);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Name = "FrmDashboard";
            this.Text = "FrmDashboard";
            this.Load += new System.EventHandler(this.FrmDashboard_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblBienvenida;
        private System.Windows.Forms.Label lblFecha;
        private System.Windows.Forms.Label lblIdUsuario;
        private System.Windows.Forms.Timer timerReloj;
        private System.Windows.Forms.Button btnUsuarios;
        private System.Windows.Forms.Button btnJugadores;
        private System.Windows.Forms.Button btnMundo;
        private System.Windows.Forms.Button btnExpediciones;
        private System.Windows.Forms.Button btnMisiones;
        private System.Windows.Forms.Button btnInventario;
        private System.Windows.Forms.Button btnObjetos;
        private System.Windows.Forms.Button btnAuditoria;
        private System.Windows.Forms.Button btnCerrarSesion;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
    }
}