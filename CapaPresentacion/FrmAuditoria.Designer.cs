namespace CapaPresentacion
{
    partial class FrmAuditoria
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
            this.cmbFiltroTabla = new System.Windows.Forms.ComboBox();
            this.cmbFiltroAccion = new System.Windows.Forms.ComboBox();
            this.cmbFiltroUsuario = new System.Windows.Forms.ComboBox();
            this.dtpDesde = new System.Windows.Forms.DateTimePicker();
            this.dtpHasta = new System.Windows.Forms.DateTimePicker();
            this.btnFiltrarTabla = new System.Windows.Forms.Button();
            this.btnFiltrarAccion = new System.Windows.Forms.Button();
            this.btnFiltrarUsuario = new System.Windows.Forms.Button();
            this.btnFiltrarFecha = new System.Windows.Forms.Button();
            this.btnVerTodo = new System.Windows.Forms.Button();
            this.btnResumen = new System.Windows.Forms.Button();
            this.dgvAuditoria = new System.Windows.Forms.DataGridView();
            this.lblTotal = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.lblSesion = new System.Windows.Forms.Label();
            this.lblFiltroActivo = new System.Windows.Forms.Label();
            this.lblDetalle = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAuditoria)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // cmbFiltroTabla
            // 
            this.cmbFiltroTabla.FormattingEnabled = true;
            this.cmbFiltroTabla.Location = new System.Drawing.Point(200, 29);
            this.cmbFiltroTabla.Name = "cmbFiltroTabla";
            this.cmbFiltroTabla.Size = new System.Drawing.Size(121, 21);
            this.cmbFiltroTabla.TabIndex = 0;
            // 
            // cmbFiltroAccion
            // 
            this.cmbFiltroAccion.FormattingEnabled = true;
            this.cmbFiltroAccion.Location = new System.Drawing.Point(200, 76);
            this.cmbFiltroAccion.Name = "cmbFiltroAccion";
            this.cmbFiltroAccion.Size = new System.Drawing.Size(121, 21);
            this.cmbFiltroAccion.TabIndex = 1;
            // 
            // cmbFiltroUsuario
            // 
            this.cmbFiltroUsuario.FormattingEnabled = true;
            this.cmbFiltroUsuario.Location = new System.Drawing.Point(200, 124);
            this.cmbFiltroUsuario.Name = "cmbFiltroUsuario";
            this.cmbFiltroUsuario.Size = new System.Drawing.Size(121, 21);
            this.cmbFiltroUsuario.TabIndex = 2;
            // 
            // dtpDesde
            // 
            this.dtpDesde.Location = new System.Drawing.Point(200, 177);
            this.dtpDesde.Name = "dtpDesde";
            this.dtpDesde.Size = new System.Drawing.Size(200, 20);
            this.dtpDesde.TabIndex = 3;
            // 
            // dtpHasta
            // 
            this.dtpHasta.Location = new System.Drawing.Point(200, 221);
            this.dtpHasta.Name = "dtpHasta";
            this.dtpHasta.Size = new System.Drawing.Size(200, 20);
            this.dtpHasta.TabIndex = 4;
            // 
            // btnFiltrarTabla
            // 
            this.btnFiltrarTabla.Location = new System.Drawing.Point(6, 247);
            this.btnFiltrarTabla.Name = "btnFiltrarTabla";
            this.btnFiltrarTabla.Size = new System.Drawing.Size(75, 23);
            this.btnFiltrarTabla.TabIndex = 5;
            this.btnFiltrarTabla.Text = "FiltrarTabla";
            this.btnFiltrarTabla.UseVisualStyleBackColor = true;
            this.btnFiltrarTabla.Click += new System.EventHandler(this.btnFiltrarTabla_Click);
            // 
            // btnFiltrarAccion
            // 
            this.btnFiltrarAccion.Location = new System.Drawing.Point(97, 247);
            this.btnFiltrarAccion.Name = "btnFiltrarAccion";
            this.btnFiltrarAccion.Size = new System.Drawing.Size(75, 23);
            this.btnFiltrarAccion.TabIndex = 6;
            this.btnFiltrarAccion.Text = "FiltrarAccion";
            this.btnFiltrarAccion.UseVisualStyleBackColor = true;
            this.btnFiltrarAccion.Click += new System.EventHandler(this.btnFiltrarAccion_Click);
            // 
            // btnFiltrarUsuario
            // 
            this.btnFiltrarUsuario.Location = new System.Drawing.Point(187, 247);
            this.btnFiltrarUsuario.Name = "btnFiltrarUsuario";
            this.btnFiltrarUsuario.Size = new System.Drawing.Size(75, 23);
            this.btnFiltrarUsuario.TabIndex = 7;
            this.btnFiltrarUsuario.Text = "FiltrarUsuario";
            this.btnFiltrarUsuario.UseVisualStyleBackColor = true;
            this.btnFiltrarUsuario.Click += new System.EventHandler(this.btnFiltrarUsuario_Click);
            // 
            // btnFiltrarFecha
            // 
            this.btnFiltrarFecha.Location = new System.Drawing.Point(278, 247);
            this.btnFiltrarFecha.Name = "btnFiltrarFecha";
            this.btnFiltrarFecha.Size = new System.Drawing.Size(75, 23);
            this.btnFiltrarFecha.TabIndex = 8;
            this.btnFiltrarFecha.Text = "FiltrarFecha";
            this.btnFiltrarFecha.UseVisualStyleBackColor = true;
            this.btnFiltrarFecha.Click += new System.EventHandler(this.btnFiltrarFecha_Click);
            // 
            // btnVerTodo
            // 
            this.btnVerTodo.Location = new System.Drawing.Point(372, 247);
            this.btnVerTodo.Name = "btnVerTodo";
            this.btnVerTodo.Size = new System.Drawing.Size(75, 23);
            this.btnVerTodo.TabIndex = 9;
            this.btnVerTodo.Text = "VerTodo";
            this.btnVerTodo.UseVisualStyleBackColor = true;
            this.btnVerTodo.Click += new System.EventHandler(this.btnVerTodo_Click);
            // 
            // btnResumen
            // 
            this.btnResumen.Location = new System.Drawing.Point(462, 247);
            this.btnResumen.Name = "btnResumen";
            this.btnResumen.Size = new System.Drawing.Size(75, 23);
            this.btnResumen.TabIndex = 10;
            this.btnResumen.Text = "Resumen";
            this.btnResumen.UseVisualStyleBackColor = true;
            this.btnResumen.Click += new System.EventHandler(this.btnResumen_Click);
            // 
            // dgvAuditoria
            // 
            this.dgvAuditoria.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAuditoria.Location = new System.Drawing.Point(6, 19);
            this.dgvAuditoria.Name = "dgvAuditoria";
            this.dgvAuditoria.Size = new System.Drawing.Size(506, 203);
            this.dgvAuditoria.TabIndex = 11;
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.Location = new System.Drawing.Point(222, 298);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(35, 13);
            this.lblTotal.TabIndex = 12;
            this.lblTotal.Text = "label1";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(15, 37);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(76, 13);
            this.label2.TabIndex = 13;
            this.label2.Text = "Filtrar por tabla";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(15, 84);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(155, 13);
            this.label3.TabIndex = 14;
            this.label3.Text = "INSERT / UPDATE / DELETE";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(15, 132);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(87, 13);
            this.label4.TabIndex = 15;
            this.label4.Text = "Filtrar por usuario";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(15, 177);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(64, 13);
            this.label5.TabIndex = 16;
            this.label5.Text = "Fecha inicio";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(15, 227);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(51, 13);
            this.label6.TabIndex = 17;
            this.label6.Text = "Fecha fin";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(15, 269);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(144, 13);
            this.label7.TabIndex = 18;
            this.label7.Text = "Muestra quién está logueado";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.lblSesion);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.lblFiltroActivo);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.cmbFiltroTabla);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.cmbFiltroAccion);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.cmbFiltroUsuario);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.dtpDesde);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.dtpHasta);
            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(405, 330);
            this.groupBox1.TabIndex = 19;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "groupBox1";
            this.groupBox1.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.dgvAuditoria);
            this.groupBox2.Controls.Add(this.btnFiltrarTabla);
            this.groupBox2.Controls.Add(this.btnFiltrarAccion);
            this.groupBox2.Controls.Add(this.btnFiltrarUsuario);
            this.groupBox2.Controls.Add(this.btnFiltrarFecha);
            this.groupBox2.Controls.Add(this.btnVerTodo);
            this.groupBox2.Controls.Add(this.btnResumen);
            this.groupBox2.Location = new System.Drawing.Point(434, 12);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(567, 282);
            this.groupBox2.TabIndex = 20;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "groupBox2";
            this.groupBox2.Enter += new System.EventHandler(this.groupBox2_Enter);
            // 
            // lblSesion
            // 
            this.lblSesion.AutoSize = true;
            this.lblSesion.Location = new System.Drawing.Point(197, 269);
            this.lblSesion.Name = "lblSesion";
            this.lblSesion.Size = new System.Drawing.Size(35, 13);
            this.lblSesion.TabIndex = 19;
            this.lblSesion.Text = "label1";
            // 
            // lblFiltroActivo
            // 
            this.lblFiltroActivo.AutoSize = true;
            this.lblFiltroActivo.Location = new System.Drawing.Point(197, 299);
            this.lblFiltroActivo.Name = "lblFiltroActivo";
            this.lblFiltroActivo.Size = new System.Drawing.Size(35, 13);
            this.lblFiltroActivo.TabIndex = 20;
            this.lblFiltroActivo.Text = "label1";
            // 
            // lblDetalle
            // 
            this.lblDetalle.BackColor = System.Drawing.Color.LightYellow;
            this.lblDetalle.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblDetalle.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblDetalle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.lblDetalle.Location = new System.Drawing.Point(0, 345);
            this.lblDetalle.Name = "lblDetalle";
            this.lblDetalle.Size = new System.Drawing.Size(1008, 60);
            this.lblDetalle.TabIndex = 21;
            this.lblDetalle.Text = "Haz clic en una fila para ver el detalle...";
            this.lblDetalle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(15, 299);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(154, 13);
            this.label1.TabIndex = 21;
            this.label1.Text = "Muestra qué filtro está aplicado";
            // 
            // FrmAuditoria
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightGray;
            this.ClientSize = new System.Drawing.Size(1008, 405);
            this.Controls.Add(this.lblDetalle);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.lblTotal);
            this.Name = "FrmAuditoria";
            this.Text = "FrmAuditoria";
            this.Load += new System.EventHandler(this.FrmAuditoria_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAuditoria)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cmbFiltroTabla;
        private System.Windows.Forms.ComboBox cmbFiltroAccion;
        private System.Windows.Forms.ComboBox cmbFiltroUsuario;
        private System.Windows.Forms.DateTimePicker dtpDesde;
        private System.Windows.Forms.DateTimePicker dtpHasta;
        private System.Windows.Forms.Button btnFiltrarTabla;
        private System.Windows.Forms.Button btnFiltrarAccion;
        private System.Windows.Forms.Button btnFiltrarUsuario;
        private System.Windows.Forms.Button btnFiltrarFecha;
        private System.Windows.Forms.Button btnVerTodo;
        private System.Windows.Forms.Button btnResumen;
        private System.Windows.Forms.DataGridView dgvAuditoria;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label lblSesion;
        private System.Windows.Forms.Label lblFiltroActivo;
        private System.Windows.Forms.Label lblDetalle;
        private System.Windows.Forms.Label label1;
    }
}