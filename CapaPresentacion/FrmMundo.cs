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

///✅ Listar ciudades	Sí	objNegocio.ListarCiudades()
///✅ Mostrar peligrosidad	Sí	NivelPeligro en cmbNivelPeligro y el DataGridView
///✅ Mostrar guardianes por ciudad	Sí	ListarGuardianesXCiudad(idCiudad)
///✅ Ver eventos activos	Sí	ListarEventosActivos()
namespace CapaPresentacion
{
    public partial class FrmMundo : Form
    {
        NMundo objNegocio = new NMundo();

        // IDs seleccionados por tab
        int idCiudadSel = 0, idGuardianSel = 0, idEventoSel = 0;
        bool modoCiudad = false, modoGuardian = false, modoEvento = false;
        public FrmMundo()
        {
            InitializeComponent();

            // Nivel peligro
            cmbNivelPeligro.Items.AddRange(new string[] { "Bajo", "Medio", "Alto", "Extremo" });
            cmbNivelPeligro.SelectedIndex = 0;

            // Tipo guardián
            cmbTipoGuardian.Items.AddRange(new string[] { "Acuático", "Terrestre", "Aéreo", "Arcano", "Mecánico" });
            cmbTipoGuardian.SelectedIndex = 0;

            // Nivel guardián
            nudNivelGuardian.Minimum = 1;
            nudNivelGuardian.Maximum = 100;
            nudNivelGuardian.Value = 1;

            // DateTimePickers
            dtpFechaInicio.Value = DateTime.Now;
            dtpFechaFin.Value = DateTime.Now.AddDays(7);

            CargarComboCiudades();
            CargarGridCiudades();
            CargarGridGuardianes();
            CargarGridEventos();

            ModoCiudadCrear();
            ModoGuardianCrear();
            ModoEventoCrear();
        }

        private void btnGuardarCiudad_Click(object sender, EventArgs e)
        {
            try
            {
                ECiudad obj = new ECiudad
                {
                    IdCiudad = idCiudadSel,
                    NombreCiudad = txtNombreCiudad.Text.Trim(),
                    Region = txtRegion.Text.Trim(),
                    NivelPeligro = cmbNivelPeligro.SelectedItem.ToString()
                };

                int r = modoCiudad ? objNegocio.ActualizarCiudad(obj) : objNegocio.InsertarCiudad(obj);

                if (r > 0)
                {
                    MessageBox.Show(modoCiudad ? "✅ Ciudad actualizada." : "✅ Ciudad creada.",
                        "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarGridCiudades();
                    CargarComboCiudades(); // refrescar combos
                    ModoCiudadCrear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void dgvCiudades_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            idCiudadSel = Convert.ToInt32(dgvCiudades.Rows[e.RowIndex].Cells["id_ciudad"].Value);
            ECiudad obj = objNegocio.ObtenerCiudadPorId(idCiudadSel);
            if (obj == null) return;

            txtNombreCiudad.Text = obj.NombreCiudad;
            txtRegion.Text = obj.Region;
            cmbNivelPeligro.SelectedItem = obj.NivelPeligro;
            modoCiudad = true;
            lblModoCiudad.Text = "MODO: EDITAR";
        }

        private void btnLimpiarCiudad_Click(object sender, EventArgs e) => ModoCiudadCrear();
            // ══════════════════════════════════════════
            // TAB 2 — GUARDIANES
            // ══════════════════════════════════════════
        private void CargarGridGuardianes()
        {
            dgvGuardianes.DataSource = objNegocio.ListarGuardianes();
            dgvGuardianes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvGuardianes.ReadOnly = true;
            dgvGuardianes.AllowUserToAddRows = false;
        }

        private void ModoGuardianCrear()
        {
            idGuardianSel = 0; modoGuardian = false;
            lblModoGuardian.Text = "MODO: CREAR";
            txtNombreGuardian.Clear();
            cmbTipoGuardian.SelectedIndex = 0;
            nudNivelGuardian.Value = 1;
            if (cmbCiudadGuardian.Items.Count > 0) cmbCiudadGuardian.SelectedIndex = 0;
        }

        private void btnGuardarGuardian_Click(object sender, EventArgs e)
        {
            try
            {
                EGuardian obj = new EGuardian
                {
                    IdGuardian = idGuardianSel,
                    NombreGuardian = txtNombreGuardian.Text.Trim(),
                    Tipo = cmbTipoGuardian.SelectedItem.ToString(),
                    Nivel = Convert.ToInt32(nudNivelGuardian.Value),
                    IdCiudad = Convert.ToInt32(cmbCiudadGuardian.SelectedValue)
                };

                int r = modoGuardian ? objNegocio.ActualizarGuardian(obj) : objNegocio.InsertarGuardian(obj);

                if (r > 0)
                {
                    MessageBox.Show(modoGuardian ? "✅ Guardián actualizado." : "✅ Guardián creado.",
                        "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarGridGuardianes();
                    ModoGuardianCrear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void dgvGuardianes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            idGuardianSel = Convert.ToInt32(dgvGuardianes.Rows[e.RowIndex].Cells["id_guardian"].Value);
            EGuardian obj = objNegocio.ObtenerGuardianPorId(idGuardianSel);
            if (obj == null) return;

            txtNombreGuardian.Text = obj.NombreGuardian;
            cmbTipoGuardian.SelectedItem = obj.Tipo;
            nudNivelGuardian.Value = obj.Nivel;
            cmbCiudadGuardian.SelectedValue = obj.IdCiudad;
            modoGuardian = true;
            lblModoGuardian.Text = "MODO: EDITAR";
        }

        private void btnLimpiarGuardian_Click(object sender, EventArgs e) => ModoGuardianCrear();
     
            // Filtro guardianes por ciudad
        private void btnFiltrarGuardianes_Click(object sender, EventArgs e)
        {
            if (cmbCiudadGuardian.SelectedValue == null) return;
            int idCiudad = Convert.ToInt32(cmbCiudadGuardian.SelectedValue);
            dgvGuardianes.DataSource = objNegocio.ListarGuardianesXCiudad(idCiudad);
        }

        private void btnFiltrarGuardianes_Click_1(object sender, EventArgs e)
        {
            if (cmbCiudadGuardian.SelectedValue == null) return;
            int idCiudad = Convert.ToInt32(cmbCiudadGuardian.SelectedValue);
            dgvGuardianes.DataSource = objNegocio.ListarGuardianesXCiudad(idCiudad);
        }

        private void btnVerTodosGuardianes_Click(object sender, EventArgs e) => CargarGridGuardianes();

        // ══════════════════════════════════════════
        // TAB 3 — EVENTOS
        // ══════════════════════════════════════════
        private void CargarGridEventos()
        {
            dgvEventos.DataSource = objNegocio.ListarEventos();
            dgvEventos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEventos.ReadOnly = true;
            dgvEventos.AllowUserToAddRows = false;
        }

        private void ModoEventoCrear()
        {
            idEventoSel = 0; modoEvento = false;
            lblModoEvento.Text = "MODO: CREAR";
            txtNombreEvento.Clear();
            txtDescEvento.Clear();
            dtpFechaInicio.Value = DateTime.Now;
            dtpFechaFin.Value = DateTime.Now.AddDays(7);
            if (cmbCiudadEvento.Items.Count > 0) cmbCiudadEvento.SelectedIndex = 0;
        }

        private void btnGuardarEvento_Click(object sender, EventArgs e)
        {
            try
            {
                EEvento obj = new EEvento
                {
                    IdEvento = idEventoSel,
                    NombreEvento = txtNombreEvento.Text.Trim(),
                    Descripcion = txtDescEvento.Text.Trim(),
                    FechaInicio = dtpFechaInicio.Value,
                    FechaFin = dtpFechaFin.Value,
                    IdCiudad = Convert.ToInt32(cmbCiudadEvento.SelectedValue)
                };

                int r = modoEvento ? objNegocio.ActualizarEvento(obj) : objNegocio.InsertarEvento(obj);

                if (r > 0)
                {
                    MessageBox.Show(modoEvento ? "✅ Evento actualizado." : "✅ Evento creado.",
                        "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarGridEventos();
                    ModoEventoCrear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvEventos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            idEventoSel = Convert.ToInt32(dgvEventos.Rows[e.RowIndex].Cells["id_evento"].Value);
            EEvento obj = objNegocio.ObtenerEventoPorId(idEventoSel);
            if (obj == null) return;

            txtNombreEvento.Text = obj.NombreEvento;
            txtDescEvento.Text = obj.Descripcion;
            dtpFechaInicio.Value = obj.FechaInicio;
            dtpFechaFin.Value = obj.FechaFin;
            cmbCiudadEvento.SelectedValue = obj.IdCiudad;
            modoEvento = true;
            lblModoEvento.Text = "MODO: EDITAR";
        }

        private void btnLimpiarEvento_Click(object sender, EventArgs e) => ModoEventoCrear();
        

        private void btnVerActivos_Click(object sender, EventArgs e)
        {
            dgvEventos.DataSource = objNegocio.ListarEventosActivos();
        }

        private void btnVerTodosEventos_Click(object sender, EventArgs e) => CargarGridEventos();
        



        // ══════════════════════════════════════════
        // COMBO CIUDADES (compartido por Guardian y Evento)
        // ══════════════════════════════════════════
        private void CargarComboCiudades()
        {
            var dt = objNegocio.ListarCiudadesCombo();
            cmbCiudadGuardian.DataSource = dt;
            cmbCiudadGuardian.DisplayMember = "nombre_ciudad";
            cmbCiudadGuardian.ValueMember = "id_ciudad";

            // Clonar DataTable para el segundo combo
            var dt2 = objNegocio.ListarCiudadesCombo();
            cmbCiudadEvento.DataSource = dt2;
            cmbCiudadEvento.DisplayMember = "nombre_ciudad";
            cmbCiudadEvento.ValueMember = "id_ciudad";
        }

        // ══════════════════════════════════════════
        // TAB 1 — CIUDADES
        // ══════════════════════════════════════════
        private void CargarGridCiudades()
        {
            dgvCiudades.DataSource = objNegocio.ListarCiudades();
            dgvCiudades.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCiudades.ReadOnly = true;
            dgvCiudades.AllowUserToAddRows = false;
        }

        private void ModoCiudadCrear()
        {
            idCiudadSel = 0; modoCiudad = false;
            lblModoCiudad.Text = "MODO: CREAR";
            txtNombreCiudad.Clear();
            txtRegion.Clear();
            cmbNivelPeligro.SelectedIndex = 0;
        }


        private void FrmMundo_Load(object sender, EventArgs e)
        {

        }
    }
}
