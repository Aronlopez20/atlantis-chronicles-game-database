using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CapaEntidades;

///✅ Login Form	Sí	Tienes un formulario de Login que autentica al usuario y crea la sesión (SesionActual).
///✅ Dashboard principal	Sí	FrmDashboard
///✅ CRUD Usuarios	Sí	FrmGestionUsuarios
///✅ CRUD Jugadores	Sí	FrmGestionJugadores
///✅ CRUD Misiones	Sí	FrmMisiones
///✅ CRUD Expediciones	Sí	FrmExpediciones
///✅ Navegación entre módulos	Sí	Botones que abren cada formulario
namespace CapaPresentacion
{
    public partial class FrmDashboard : Form
    {
        public FrmDashboard()
        {
            InitializeComponent();
        }

        /// Reloj en tiempo real
        private void timerReloj_Tick(object sender, EventArgs e)
        {
            lblFecha.Text = DateTime.Now.ToString("dddd, dd MMMM yyyy  HH:mm:ss");
        }

        private void FrmDashboard_Load(object sender, EventArgs e)
        {
            // Mostrar datos de sesión
            lblBienvenida.Text = $"👤 Bienvenido, {SesionActual.Username}";
            lblIdUsuario.Text = $"ID Usuario: {SesionActual.IdUsuario}";
            lblFecha.Text = DateTime.Now.ToString("dddd, dd MMMM yyyy  HH:mm:ss");

            timerReloj.Start();
        }

        private void btnUsuarios_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FrmGestionUsuarios());
        }

        private void btnJugadores_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FrmGestionJugadores());
        }

        private void btnMundo_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FrmMundo());
        }

        private void btnExpediciones_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FrmExpediciones());
        }

        private void btnMisiones_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FrmMisiones());
        }

        private void btnInventario_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FrmInventario());
        }

        private void btnObjetos_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FrmObjetos());
        }

        private void btnAuditoria_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FrmAuditoria());
        }

        // Evitar que se cierre con la X sin confirmar
        private void FrmDashboard_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                var confirmar = MessageBox.Show(
                    "¿Cerrar sesión y salir?", "Confirmar",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirmar == DialogResult.No)
                    e.Cancel = true;
                else
                    SesionActual.Cerrar();
            }
        }

        // ══════════════════════════════════════════
        // HELPER — abre cualquier formulario
        // centrado y espera a que se cierre
        // ══════════════════════════════════════════
        private void AbrirFormulario(Form formulario)
        {
            formulario.StartPosition = FormStartPosition.CenterScreen;
            formulario.ShowDialog();
        }

        private void btnCerrarSesion_Click(object sender, EventArgs e)
        {
            var confirmar = MessageBox.Show(
                "¿Cerrar sesión?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirmar == DialogResult.Yes)
            {
                SesionActual.Cerrar();
                this.Close(); // vuelve al login
            }
        }
    }
}
