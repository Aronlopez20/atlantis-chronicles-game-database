using CapaEntidades;
using CapaNegocio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

///✅ Listar misiones	Sí	ListarMisiones()
///✅ Asignar misión	Sí	AsignarMision(obj)
///✅ Marcar completado	Sí	MarcarCompletada()
///✅ Recompensas	Sí	Campo Recompensa y mensaje de recompensa otorgada
namespace CapaPresentacion
{
    public partial class FrmMisiones : Form
    {
        NMision objNegocio = new NMision();
        int idMisionSel = 0;
        bool modoEdicion = false;
        public FrmMisiones()
        {
            InitializeComponent();

            // Dificultad
            cmbDificultadMision.Items.AddRange(new string[] { "Fácil", "Normal", "Difícil", "Legendario" });
            cmbDificultadMision.SelectedIndex = 0;

            // Filtro estado
            cmbFiltroEstado.Items.AddRange(new string[] { "Pendiente", "En progreso", "Completada" });
            cmbFiltroEstado.SelectedIndex = 0;

            CargarComboJugadores();
            CargarComboMisiones();
            CargarGridMisiones();
            CargarGridAsignaciones();
            ModoCrear();
        }


        // ══════════════════════════════════════════
        // COMBOS
        // ══════════════════════════════════════════
        private void CargarComboJugadores()
        {
            cmbJugadorM.DataSource = objNegocio.ListarJugadoresCombo();
            cmbJugadorM.DisplayMember = "nombre_personaje";
            cmbJugadorM.ValueMember = "id_jugador";
        }

        private void CargarComboMisiones()
        {
            cmbMision.DataSource = objNegocio.ListarMisionesCombo();
            cmbMision.DisplayMember = "nombre_mision";
            cmbMision.ValueMember = "id_mision";
        }

        // ══════════════════════════════════════════
        // TAB 1 — MISIONES
        // ══════════════════════════════════════════
        private void CargarGridMisiones()
        {
            dgvMisiones.DataSource = objNegocio.ListarMisiones();
            dgvMisiones.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMisiones.ReadOnly = true;
            dgvMisiones.AllowUserToAddRows = false;
        }

        private void ModoCrear()
        {
            idMisionSel = 0; modoEdicion = false;
            lblModoMision.Text = "MODO: CREAR";
            txtNombreMision.Clear();
            txtDescMision.Clear();
            txtRecompensa.Clear();
            cmbDificultadMision.SelectedIndex = 0;
        }


        private void FrmMisiones_Load(object sender, EventArgs e)
        {

        }


        private void dgvMisiones_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            idMisionSel = Convert.ToInt32(dgvMisiones.Rows[e.RowIndex].Cells["id_mision"].Value);
            EMision obj = objNegocio.ObtenerPorId(idMisionSel);
            if (obj == null) return;

            txtNombreMision.Text = obj.NombreMision;
            txtDescMision.Text = obj.Descripcion;
            txtRecompensa.Text = obj.Recompensa;
            cmbDificultadMision.SelectedItem = obj.Dificultad;
            modoEdicion = true;
            lblModoMision.Text = "MODO: EDITAR";
        }




        private void btnGuardarMision_Click(object sender, EventArgs e)
        {
            try
            {
                EMision obj = new EMision
                {
                    IdMision = idMisionSel,
                    NombreMision = txtNombreMision.Text.Trim(),
                    Descripcion = txtDescMision.Text.Trim(),
                    Recompensa = txtRecompensa.Text.Trim(),
                    Dificultad = cmbDificultadMision.SelectedItem.ToString()
                };

                int r;
                if (!modoEdicion)
                    r = objNegocio.InsertarMision(obj);
                else
                    r = objNegocio.ActualizarMision(obj);

                if (r > 0)
                {
                    MessageBox.Show(modoEdicion ? "✅ Misión actualizada." : "✅ Misión creada.",
                        "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarGridMisiones();
                    CargarComboMisiones();
                    ModoCrear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLimpiarMision_Click(object sender, EventArgs e) => ModoCrear();
        // ══════════════════════════════════════════
        // TAB 2 — ASIGNACIONES
        // ══════════════════════════════════════════
        private void CargarGridAsignaciones()
        {
            dgvAsignaciones.DataSource = objNegocio.ListarAsignaciones();
            dgvAsignaciones.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAsignaciones.ReadOnly = true;
            dgvAsignaciones.AllowUserToAddRows = false;
        }

        private void btnAsignar_Click(object sender, EventArgs e)
        {
            try
            {
                EJugadorMision obj = new EJugadorMision
                {
                    IdJugador = Convert.ToInt32(cmbJugadorM.SelectedValue),
                    IdMision = Convert.ToInt32(cmbMision.SelectedValue)
                };

                objNegocio.AsignarMision(obj);
                MessageBox.Show("✅ Misión asignada al jugador.", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarGridAsignaciones();
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEnProgreso_Click(object sender, EventArgs e)
        {
            try
            {
                int idJugador = Convert.ToInt32(cmbJugadorM.SelectedValue);
                int idMision = Convert.ToInt32(cmbMision.SelectedValue);

                objNegocio.MarcarEnProgreso(idJugador, idMision);
                MessageBox.Show("✅ Misión marcada como En progreso.", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarGridAsignaciones();
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCompletar_Click(object sender, EventArgs e)
        {
            try
            {
                int idJugador = Convert.ToInt32(cmbJugadorM.SelectedValue);
                int idMision = Convert.ToInt32(cmbMision.SelectedValue);

                var confirm = MessageBox.Show(
                    "¿Marcar esta misión como completada?",
                    "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirm == DialogResult.Yes)
                {
                    objNegocio.MarcarCompletada(idJugador, idMision);
                    MessageBox.Show("✅ ¡Misión completada! Recompensa otorgada.", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarGridAsignaciones();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnFiltrarEstado_Click(object sender, EventArgs e)
        {
            try
            {
                string estado = cmbFiltroEstado.SelectedItem.ToString();
                dgvAsignaciones.DataSource = objNegocio.ListarPorEstado(estado);
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnFiltrarJugadorM_Click(object sender, EventArgs e)
        {
            int idJugador = Convert.ToInt32(cmbJugadorM.SelectedValue);
            dgvAsignaciones.DataSource = objNegocio.ListarPorJugador(idJugador);
        }

        private void btnVerTodasM_Click(object sender, EventArgs e) => CargarGridAsignaciones();

        }
    }