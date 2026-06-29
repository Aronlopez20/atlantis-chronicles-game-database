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

///✅ Ver expediciones disponibles	Sí	ListarExpediciones()
///✅ Inscribirse Sí	Inscribir(obj)
///✅ Registrar inicio	Sí	RegistrarInicio()
///✅ Registrar fin	Sí	RegistrarFin()
///✅ Guardar resultado	Sí	RegistrarFin(idJugador, idExpedicion, resultado)
namespace CapaPresentacion
{
    public partial class FrmExpediciones : Form
    {
        NExpedicion objNegocio = new NExpedicion();
        NMundo objMundo = new NMundo(); // para el combo de ciudades
        int idExpSel = 0;
        bool modoEdicion = false;
        public FrmExpediciones()
        {
            InitializeComponent();

            // Dificultad
            cmbDificultad.Items.AddRange(new string[] { "Fácil", "Normal", "Difícil", "Legendario" });
            cmbDificultad.SelectedIndex = 0;

            // Resultado
            cmbResultado.Items.AddRange(new string[] { "Victoria", "Derrota", "Abandonada" });
            cmbResultado.SelectedIndex = 0;

            // Recompensa
            nudRecompensa.Minimum = 0;
            nudRecompensa.Maximum = 99999;
            nudRecompensa.Value = 100;

            CargarComboCiudad();
            CargarComboJugadores();
            CargarComboExpediciones();
            CargarGridExpediciones();
            CargarGridInscripciones();
            ModoCrear();
        }

        // ══════════════════════════════════════════
        // CARGA DE COMBOS
        // ══════════════════════════════════════════
        private void CargarComboCiudad()
        {
            cmbCiudadExp.DataSource = objMundo.ListarCiudadesCombo();
            cmbCiudadExp.DisplayMember = "nombre_ciudad";
            cmbCiudadExp.ValueMember = "id_ciudad";
        }

        private void CargarComboJugadores()
        {
            cmbJugador.DataSource = objNegocio.ListarJugadoresCombo();
            cmbJugador.DisplayMember = "nombre_personaje";
            cmbJugador.ValueMember = "id_jugador";
        }

        private void CargarComboExpediciones()
        {
            cmbExpedicion.DataSource = objNegocio.ListarExpedicionesCombo();
            cmbExpedicion.DisplayMember = "nombre_expedicion";
            cmbExpedicion.ValueMember = "id_expedicion";
        }

        // ══════════════════════════════════════════
        // TAB 1 — EXPEDICIONES
        // ══════════════════════════════════════════
        private void CargarGridExpediciones()
        {
            dgvExpediciones.DataSource = objNegocio.ListarExpediciones();
            dgvExpediciones.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvExpediciones.ReadOnly = true;
            dgvExpediciones.AllowUserToAddRows = false;
        }

        private void ModoCrear()
        {
            idExpSel = 0; modoEdicion = false;
            lblModoExp.Text = "MODO: CREAR";
            txtNombreExp.Clear();
            txtDescExp.Clear();
            cmbDificultad.SelectedIndex = 0;
            nudRecompensa.Value = 100;
            if (cmbCiudadExp.Items.Count > 0) cmbCiudadExp.SelectedIndex = 0;
        }




        private void FrmExpediciones_Load(object sender, EventArgs e)
        {

        }

        private void dgvExpediciones_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            idExpSel = Convert.ToInt32(dgvExpediciones.Rows[e.RowIndex].Cells["id_expedicion"].Value);
            EExpedicion obj = objNegocio.ObtenerPorId(idExpSel);
            if (obj == null) return;

            txtNombreExp.Text = obj.NombreExpedicion;
            txtDescExp.Text = obj.Descripcion;
            cmbDificultad.SelectedItem = obj.Dificultad;
            nudRecompensa.Value = obj.RecompensaExp;
            cmbCiudadExp.SelectedValue = obj.IdCiudad;

            modoEdicion = true;
            lblModoExp.Text = "MODO: VER";
        }

        private void btnGuardarExp_Click(object sender, EventArgs e)
        {
            try
            {
                EExpedicion obj = new EExpedicion
                {
                    IdExpedicion = idExpSel,
                    NombreExpedicion = txtNombreExp.Text.Trim(),
                    Descripcion = txtDescExp.Text.Trim(),
                    Dificultad = cmbDificultad.SelectedItem.ToString(),
                    RecompensaExp = Convert.ToInt32(nudRecompensa.Value),
                    IdCiudad = Convert.ToInt32(cmbCiudadExp.SelectedValue)
                };

                int r = objNegocio.InsertarExpedicion(obj);

                if (r > 0)
                {
                    MessageBox.Show("✅ Expedición creada correctamente.", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarGridExpediciones();
                    CargarComboExpediciones(); // actualizar combo Tab 2
                    ModoCrear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLimpiarExp_Click(object sender, EventArgs e) => ModoCrear();

        // ══════════════════════════════════════════
        // TAB 2 — INSCRIPCIONES (lógica N:M)
        // ══════════════════════════════════════════
        private void CargarGridInscripciones()
        {
            dgvInscripciones.DataSource = objNegocio.ListarInscripciones();
            dgvInscripciones.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvInscripciones.ReadOnly = true;
            dgvInscripciones.AllowUserToAddRows = false;
        }

        private void btnInscribir_Click(object sender, EventArgs e)
        {
            try
            {
                EJugadorExpedicion obj = new EJugadorExpedicion
                {
                    IdJugador = Convert.ToInt32(cmbJugador.SelectedValue),
                    IdExpedicion = Convert.ToInt32(cmbExpedicion.SelectedValue)
                };

                objNegocio.Inscribir(obj);
                MessageBox.Show("✅ Jugador inscrito en la expedición.", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarGridInscripciones();
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnIniciar_Click(object sender, EventArgs e)
        {
            try
            {
                int idJugador = Convert.ToInt32(cmbJugador.SelectedValue);
                int idExpedicion = Convert.ToInt32(cmbExpedicion.SelectedValue);

                objNegocio.RegistrarInicio(idJugador, idExpedicion);
                MessageBox.Show("✅ Inicio de expedición registrado.", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarGridInscripciones();
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void btnFinalizar_Click(object sender, EventArgs e)
        {
            try
            {
                int idJugador = Convert.ToInt32(cmbJugador.SelectedValue);
                int idExpedicion = Convert.ToInt32(cmbExpedicion.SelectedValue);
                string resultado = cmbResultado.SelectedItem.ToString();

                var confirm = MessageBox.Show(
                    $"¿Finalizar expedición con resultado: {resultado}?",
                    "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirm == DialogResult.Yes)
                {
                    objNegocio.RegistrarFin(idJugador, idExpedicion, resultado);
                    MessageBox.Show("✅ Expedición finalizada correctamente.", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarGridInscripciones();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnFiltrarJugador_Click(object sender, EventArgs e)
        {
            int idJugador = Convert.ToInt32(cmbJugador.SelectedValue);
            dgvInscripciones.DataSource = objNegocio.ListarPorJugador(idJugador);
        }

        private void btnVerTodos_Click(object sender, EventArgs e) => CargarGridInscripciones();
        }
    }