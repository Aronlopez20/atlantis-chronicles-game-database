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

///✅ Crear personaje	Sí	objNegocio.Insertar(obj)
///✅ Asignar a usuario	Sí	cmbUsuario + IdUsuario
///✅ Ver nivel	Sí	nudNivel y el DataGridView
///✅ Ver experiencia	Sí	nudExperiencia
///✅ Ver clase	Sí	cmbClase
///✅ Editar personaje	Sí	objNegocio.Actualizar(obj)

namespace CapaPresentacion
{
    public partial class FrmGestionJugadores : Form
    {
        NJugador objNegocio = new NJugador();
        int idSeleccionado = 0;
        bool modoEdicion = false;
        public FrmGestionJugadores()
        {
            InitializeComponent();

            // Clases disponibles
            cmbClase.Items.Add("Guerrero");
            cmbClase.Items.Add("Mago");
            cmbClase.Items.Add("Explorador");
            cmbClase.Items.Add("Sanador");
            cmbClase.Items.Add("Arquero");
            cmbClase.SelectedIndex = 0;

            // Límites de los NumericUpDown
            nudNivel.Minimum = 1; nudNivel.Maximum = 100;
            nudExperiencia.Minimum = 0; nudExperiencia.Maximum = 999999;
            nudSalud.Minimum = 1; nudSalud.Maximum = 999;
            nudEnergia.Minimum = 1; nudEnergia.Maximum = 999;

            // Valores por defecto
            nudNivel.Value = 1;
            nudExperiencia.Value = 0;
            nudSalud.Value = 100;
            nudEnergia.Value = 100;

            CargarUsuarios();
            CargarGrid();
            ConfigurarGrid();
            ModoCrear();
        }

        // ── CARGAR COMBO USUARIOS ─────────────────────────────
        private void CargarUsuarios()
        {
            cmbUsuario.DataSource = objNegocio.ListarUsuarios();
            cmbUsuario.DisplayMember = "username";
            cmbUsuario.ValueMember = "id_usuario";
        }

        // ── CARGAR GRID ───────────────────────────────────────
        private void CargarGrid()
        {
            dgvJugadores.DataSource = objNegocio.Listar();
        }

        // ── CONFIG GRID ───────────────────────────────────────
        private void ConfigurarGrid()
        {
            dgvJugadores.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvJugadores.MultiSelect = false;
            dgvJugadores.ReadOnly = true;
            dgvJugadores.AllowUserToAddRows = false;
        }

        // ── MODO CREAR ────────────────────────────────────────
        private void ModoCrear()
        {
            modoEdicion = false;
            idSeleccionado = 0;
            lblModo.Text = "MODO: CREAR";

            txtNombrePersonaje.Clear();
            cmbClase.SelectedIndex = 0;
            nudNivel.Value = 1;
            nudExperiencia.Value = 0;
            nudSalud.Value = 100;
            nudEnergia.Value = 100;
            cmbUsuario.Enabled = true; // solo editable al crear

            if (cmbUsuario.Items.Count > 0)
                cmbUsuario.SelectedIndex = 0;
        }


        private void FrmGestionJugadores_Load(object sender, EventArgs e)
        {

        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                EJugador obj = new EJugador
                {
                    IdJugador = idSeleccionado,
                    IdUsuario = Convert.ToInt32(cmbUsuario.SelectedValue),
                    NombrePersonaje = txtNombrePersonaje.Text.Trim(),
                    Clase = cmbClase.SelectedItem.ToString(),
                    Nivel = Convert.ToInt32(nudNivel.Value),
                    Experiencia = Convert.ToInt32(nudExperiencia.Value),
                    Salud = Convert.ToInt32(nudSalud.Value),
                    Energia = Convert.ToInt32(nudEnergia.Value)
                };

                int resultado;

                if (!modoEdicion)
                {
                    resultado = objNegocio.Insertar(obj);
                    if (resultado > 0)
                        MessageBox.Show("✅ Personaje creado correctamente.", "Éxito",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    resultado = objNegocio.Actualizar(obj);
                    if (resultado > 0)
                        MessageBox.Show("✅ Personaje actualizado correctamente.", "Éxito",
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


        // ── SELECCIONAR FILA ──────────────────────────────────
        private void dgvJugadores_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow fila = dgvJugadores.Rows[e.RowIndex];
            idSeleccionado = Convert.ToInt32(fila.Cells["id_jugador"].Value);

            EJugador obj = objNegocio.ObtenerPorId(idSeleccionado);
            if (obj == null) return;

            txtNombrePersonaje.Text = obj.NombrePersonaje;
            cmbClase.SelectedItem = obj.Clase;
            nudNivel.Value = obj.Nivel;
            nudExperiencia.Value = obj.Experiencia;
            nudSalud.Value = obj.Salud;
            nudEnergia.Value = obj.Energia;

            // Asignar usuario en combo y deshabilitarlo (no se cambia al editar)
            cmbUsuario.SelectedValue = obj.IdUsuario;
            cmbUsuario.Enabled = false;

            modoEdicion = true;
            lblModo.Text = "MODO: EDITAR";
        }


        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            ModoCrear();
        }
    }
}
