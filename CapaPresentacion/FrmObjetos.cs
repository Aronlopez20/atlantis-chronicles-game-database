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


///✅ Listar cristales	Un método como ListarCristales() que cargue un DataGridView o similar.
///✅ Listar artefactos	Un método como ListarArtefactos().
///✅ Relación cristal → artefacto	Que cada artefacto tenga un IdCristal (o similar) y se pueda seleccionar un cristal al crear/editar un artefacto.
///✅ Ver rareza / poder	Que se muestren los campos Rareza y Poder (en controles o en el DataGridView).

namespace CapaPresentacion
{
    public partial class FrmObjetos : Form
    {
        NObjetos objNegocio = new NObjetos();
        int idCristalSel = 0, idArtefactoSel = 0;
        bool modoCristal = false, modoArtefacto = false;
        public FrmObjetos()
        {
            InitializeComponent();

            // Tipos de cristal
            cmbTipoCristal.Items.AddRange(new string[]
                { "Elemental", "Arcano", "Oscuro", "Sagrado", "Neutro" });
            cmbTipoCristal.SelectedIndex = 0;

            // Rareza (compartido cristal y filtros)
            string[] rarezas = { "Común", "Poco común", "Raro", "Épico", "Legendario" };
            cmbRareza.Items.AddRange(rarezas);
            cmbRareza.SelectedIndex = 0;
            cmbFiltroRareza.Items.AddRange(rarezas);
            cmbFiltroRareza.SelectedIndex = 0;

            // NumericUpDown
            nudPoder.Minimum = 1; nudPoder.Maximum = 9999; nudPoder.Value = 100;
            nudValor.Minimum = 0; nudValor.Maximum = 99999; nudValor.Value = 100;
            nudNivelReq.Minimum = 1; nudNivelReq.Maximum = 100; nudNivelReq.Value = 1;

            lblInfoCristal.Text = "Cristal seleccionado: (Sin cristal)";

            CargarComboCristales();
            CargarComboFiltroCristal();
            CargarGridCristales();
            CargarGridArtefactos();
            ModoCristalCrear();
            ModoArtefactoCrear();
        }

        // ══════════════════════════════════════════
        // COMBOS
        // ══════════════════════════════════════════
        private void CargarComboCristales()
        {
            cmbCristalArtefacto.DataSource = objNegocio.ListarCristalesCombo();
            cmbCristalArtefacto.DisplayMember = "nombre_cristal";
            cmbCristalArtefacto.ValueMember = "id_cristal";
        }


        private void CargarComboFiltroCristal()
        {
            // Solo cristales reales (sin la opción "Sin cristal")
            var dt = objNegocio.ListarCristales();
            cmbFiltroCristal.DataSource = dt;
            cmbFiltroCristal.DisplayMember = "nombre_cristal";
            cmbFiltroCristal.ValueMember = "id_cristal";
        }

        // ══════════════════════════════════════════
        // TAB 1 — CRISTALES
        // ══════════════════════════════════════════
        private void CargarGridCristales()
        {
            dgvCristales.DataSource = objNegocio.ListarCristales();
            dgvCristales.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCristales.ReadOnly = true;
            dgvCristales.AllowUserToAddRows = false;
        }

        private void ModoCristalCrear()
        {
            idCristalSel = 0; modoCristal = false;
            lblModoCristal.Text = "MODO: CREAR";
            txtNombreCristal.Clear();
            cmbTipoCristal.SelectedIndex = 0;
            nudPoder.Value = 100;
            cmbRareza.SelectedIndex = 0;
        }


        private void dgvCristales_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            idCristalSel = Convert.ToInt32(dgvCristales.Rows[e.RowIndex].Cells["id_cristal"].Value);
            ECristal obj = objNegocio.ObtenerCristalPorId(idCristalSel);
            if (obj == null) return;

            txtNombreCristal.Text = obj.NombreCristal;
            cmbTipoCristal.SelectedItem = obj.Tipo;
            nudPoder.Value = obj.Poder;
            cmbRareza.SelectedItem = obj.Rareza;
            modoCristal = true;
            lblModoCristal.Text = "MODO: EDITAR";
        }


        private void FrmObjetos_Load(object sender, EventArgs e)
        {

        }

        private void btnGuardarCristal_Click(object sender, EventArgs e)
        {
            try
            {
                ECristal obj = new ECristal
                {
                    IdCristal = idCristalSel,
                    NombreCristal = txtNombreCristal.Text.Trim(),
                    Tipo = cmbTipoCristal.SelectedItem.ToString(),
                    Poder = Convert.ToInt32(nudPoder.Value),
                    Rareza = cmbRareza.SelectedItem.ToString()
                };

                int r = modoCristal
                    ? objNegocio.ActualizarCristal(obj)
                    : objNegocio.InsertarCristal(obj);

                if (r > 0)
                {
                    MessageBox.Show(modoCristal ? "✅ Cristal actualizado." : "✅ Cristal creado.",
                        "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarGridCristales();
                    CargarComboCristales();  // refrescar combo artefactos
                    CargarComboFiltroCristal();
                    ModoCristalCrear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ══════════════════════════════════════════
        // TAB 2 — ARTEFACTOS
        // ══════════════════════════════════════════
        private void CargarGridArtefactos()
        {
            dgvArtefactos.DataSource = objNegocio.ListarArtefactos();
            dgvArtefactos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvArtefactos.ReadOnly = true;
            dgvArtefactos.AllowUserToAddRows = false;
        }

        private void ModoArtefactoCrear()
        {
            idArtefactoSel = 0; modoArtefacto = false;
            lblModoArtefacto.Text = "MODO: CREAR";
            txtNombreArtefacto.Clear();
            txtDescArtefacto.Clear();
            nudValor.Value = 100;
            nudNivelReq.Value = 1;
            if (cmbCristalArtefacto.Items.Count > 0)
                cmbCristalArtefacto.SelectedIndex = 0;
            lblInfoCristal.Text = "Cristal seleccionado: (Sin cristal)";
        }

        // Mostrar info del cristal seleccionado en tiempo real
        private void cmbCristalArtefacto_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                int idCristal = Convert.ToInt32(cmbCristalArtefacto.SelectedValue);
                if (idCristal <= 0)
                {
                    lblInfoCristal.Text = "Cristal seleccionado: (Sin cristal)";
                    return;
                }

                ECristal c = objNegocio.ObtenerCristalPorId(idCristal);
                if (c != null)
                    lblInfoCristal.Text = $"Tipo: {c.Tipo}  |  Poder: {c.Poder}  |  Rareza: {c.Rareza}";
            }
            catch
            {
                lblInfoCristal.Text = "Cristal seleccionado: (Sin cristal)";
            }
        }

        private void btnLimpiarCristal_Click(object sender, EventArgs e) => ModoCristalCrear();

        private void btnFiltrarRareza_Click(object sender, EventArgs e)
        {
            string rareza = cmbFiltroRareza.SelectedItem.ToString();
            dgvCristales.DataSource = objNegocio.ListarCristalesPorRareza(rareza);
        }


        private void dgvArtefactos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            idArtefactoSel = Convert.ToInt32(dgvArtefactos.Rows[e.RowIndex].Cells["id_artefacto"].Value);
            EArtefacto obj = objNegocio.ObtenerArtefactoPorId(idArtefactoSel);
            if (obj == null) return;

            txtNombreArtefacto.Text = obj.NombreArtefacto;
            txtDescArtefacto.Text = obj.Descripcion;
            nudValor.Value = obj.Valor;
            nudNivelReq.Value = obj.NivelRequerido;

            // Asignar cristal en combo — si es null poner el primero (Sin cristal)
            if (obj.IdCristal.HasValue)
                cmbCristalArtefacto.SelectedValue = obj.IdCristal.Value;
            else
                cmbCristalArtefacto.SelectedIndex = 0;

            modoArtefacto = true;
            lblModoArtefacto.Text = "MODO: EDITAR";
        }

        private void btnVerTodosCristales_Click(object sender, EventArgs e) => CargarGridCristales();

        private void btnGuardarArtefacto_Click(object sender, EventArgs e)
        {
            try
            {
                int idCristalSel = Convert.ToInt32(cmbCristalArtefacto.SelectedValue);

                EArtefacto obj = new EArtefacto
                {
                    IdArtefacto = idArtefactoSel,
                    NombreArtefacto = txtNombreArtefacto.Text.Trim(),
                    Descripcion = txtDescArtefacto.Text.Trim(),
                    Valor = Convert.ToInt32(nudValor.Value),
                    NivelRequerido = Convert.ToInt32(nudNivelReq.Value),
                    IdCristal = idCristalSel > 0 ? idCristalSel : (int?)null
                };

                int r = modoArtefacto
                    ? objNegocio.ActualizarArtefacto(obj)
                    : objNegocio.InsertarArtefacto(obj);

                if (r > 0)
                {
                    MessageBox.Show(modoArtefacto ? "✅ Artefacto actualizado." : "✅ Artefacto creado.",
                        "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarGridArtefactos();
                    ModoArtefactoCrear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLimpiarArtefacto_Click(object sender, EventArgs e) => ModoArtefactoCrear();
        
            private void btnFiltrarCristal_Click(object sender, EventArgs e)
        {
            try
            {
                int idCristal = Convert.ToInt32(cmbFiltroCristal.SelectedValue);
                dgvArtefactos.DataSource = objNegocio.ListarArtefactosPorCristal(idCristal);
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
       
        private void btnVerTodosArtefactos_Click(object sender, EventArgs e) => CargarGridArtefactos();

        }
    }