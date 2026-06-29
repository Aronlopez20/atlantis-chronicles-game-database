using CapaNegocio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

//admin  admin123hash
//
namespace CapaPresentacion
{
    public partial class Form1 : Form
    {
        private ServicioAutenticacionUsuario servicio;
        public Form1()
        {
            InitializeComponent();
            servicio = new ServicioAutenticacionUsuario();
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsuario.Text) ||
      string.IsNullOrWhiteSpace(txtClave.Text))
            {
                MessageBox.Show("Completa todos los campos");
                return;
            }

            bool ok = servicio.IniciarSesion(
                txtUsuario.Text.Trim(),
                txtClave.Text.Trim()
            );

            if (ok)
            {
                MessageBox.Show("Bienvenido");

                FrmDashboard dashboard = new FrmDashboard();
                this.Hide();
                dashboard.ShowDialog();
                this.Close();

                // Cuando se cierre FrmGestionDeUsuarios
                this.Close();


            }
            else
            {
                MessageBox.Show("Usuario o contraseña incorrectos");
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtUsuario.Clear();
            txtClave.Clear();
            txtUsuario.Focus();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            txtClave.UseSystemPasswordChar = true;
        }

        private void lbliniciar_Click(object sender, EventArgs e)
        {

        }

        private void grpLogin_Enter(object sender, EventArgs e)
        {

        }
    }
}
