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
using CapaNegocio;

///✅ Crear usuario	Sí	objNegocio.Insertar(obj)
///✅ Editar usuario	Sí	objNegocio.Actualizar(obj)
///✅ Activar cuenta	Sí	objNegocio.Activar(idSeleccionado)
///✅ Desactivar cuenta	Sí	objNegocio.Desactivar(idSeleccionado)
///✅ Listar usuarios	Sí	objNegocio.Listar() en CargarGrid()
namespace CapaPresentacion
{
    public partial class FrmGestionUsuarios : Form
    {
        NUsuario objNegocio = new NUsuario();
        int idSeleccionado = 0;
        bool modoEdicion = false;


        public FrmGestionUsuarios()
        {
            InitializeComponent();
            cmbEstado.Items.Add("Activo");
            cmbEstado.Items.Add("Inactivo");
            CargarGrid();
            ConfigurarGrid();
            ModoCrear();
        }


        // ── CONFIG GRID ──────────────────────────────────────
        private void ConfigurarGrid()
        {
            dgvUsuarios.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsuarios.MultiSelect = false;
            dgvUsuarios.ReadOnly = true;
            dgvUsuarios.AllowUserToAddRows = false;
        }

        // ── CARGAR GRID ───────────────────────────────────────
        private void CargarGrid()
        {
            dgvUsuarios.DataSource = objNegocio.Listar();
        }

        // ── MODO CREAR ────────────────────────────────────────
        private void ModoCrear()
        {
            modoEdicion = false;
            idSeleccionado = 0;
            lblModo.Text = "MODO: CREAR";
            txtUsername.Clear();
            txtCorreo.Clear();
            txtPassword.Clear();
            txtPassword.Enabled = true;
            cmbEstado.SelectedIndex = 0; // Activo
        }




        private void FrmGestionUsuarios_Load(object sender, EventArgs e)
        {

        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                EUsuario obj = new EUsuario
                {
                    IdUsuario = idSeleccionado,
                    Username = txtUsername.Text.Trim(),
                    Correo = txtCorreo.Text.Trim(),
                    PasswordHash = txtPassword.Text.Trim(),
                    Estado = cmbEstado.SelectedItem.ToString()
                };

                int resultado;

                if (!modoEdicion)
                {
                    resultado = objNegocio.Insertar(obj);
                    if (resultado > 0)
                        MessageBox.Show("✅ Usuario creado correctamente.", "Éxito",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    resultado = objNegocio.Actualizar(obj);
                    if (resultado > 0)
                        MessageBox.Show("✅ Usuario actualizado correctamente.", "Éxito",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                CargarGrid();
                ModoCrear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ Error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        

        private void btnActivar_Click(object sender, EventArgs e)
        {
            if (idSeleccionado == 0) { MsgSeleccionar(); return; }

            if (objNegocio.Activar(idSeleccionado) > 0)
            {
                MessageBox.Show("✅ Cuenta activada.", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarGrid();
                ModoCrear();
            }
        }

        private void btnDesactivar_Click(object sender, EventArgs e)
        {

            if (idSeleccionado == 0) { MsgSeleccionar(); return; }

            var confirm = MessageBox.Show("¿Desactivar esta cuenta?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirm == DialogResult.Yes)
            {
                if (objNegocio.Desactivar(idSeleccionado) > 0)
                {
                    MessageBox.Show("✅ Cuenta desactivada.", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarGrid();
                    ModoCrear();
                }
            }
        }

        private void MsgSeleccionar()
        {
            MessageBox.Show("Selecciona un usuario del listado primero.", "Aviso",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            ModoCrear();
        }

        private void dgvUsuarios_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow fila = dgvUsuarios.Rows[e.RowIndex];
            idSeleccionado = Convert.ToInt32(fila.Cells["id_usuario"].Value);

            EUsuario obj = objNegocio.ObtenerPorId(idSeleccionado);
            if (obj == null) return;

            txtUsername.Text = obj.Username;
            txtCorreo.Text = obj.Correo;
            txtPassword.Clear();
            txtPassword.Enabled = false; // No se edita la contraseña aquí
            cmbEstado.SelectedItem = obj.Estado;

            modoEdicion = true;
            lblModo.Text = "MODO: EDITAR";
            MessageBox.Show("Usuario seleccionado");
        }
    }
}
