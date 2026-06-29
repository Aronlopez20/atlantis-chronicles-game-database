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

///✅ Ver inventario del jugador	Sí	ListarPorJugador(idJugador)
///✅ Agregar objetos	Sí	AgregarObjeto()
///✅ Quitar objetos	Sí	QuitarObjeto()
///✅ Control de cantidades	Sí	ObtenerCantidadActual(), nudCantidad y validaciones
namespace CapaPresentacion
{
    public partial class FrmInventario : Form
    {
        NInventario objNegocio = new NInventario();
        public FrmInventario()
        {
            InitializeComponent();

            nudCantidad.Minimum = 1;
            nudCantidad.Maximum = 99;
            nudCantidad.Value = 1;

            lblCantidadActual.Text = "Stock actual: -";

            CargarComboJugadores();
            CargarComboArtefactos();
            CargarGridTodo();
            ConfigurarGrid();
        }


        // ══════════════════════════════════════════
        // COMBOS
        // ══════════════════════════════════════════
        private void CargarComboJugadores()
        {
            cmbJugadorInv.DataSource = objNegocio.ListarJugadoresCombo();
            cmbJugadorInv.DisplayMember = "nombre_personaje";
            cmbJugadorInv.ValueMember = "id_jugador";
        }

        private void CargarComboArtefactos()
        {
            cmbArtefacto.DataSource = objNegocio.ListarArtefactosCombo();
            cmbArtefacto.DisplayMember = "nombre_artefacto";
            cmbArtefacto.ValueMember = "id_artefacto";
        }

        private void ConfigurarGrid()
        {
            dgvInventario.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvInventario.ReadOnly = true;
            dgvInventario.AllowUserToAddRows = false;
        }

        // ══════════════════════════════════════════
        // MOSTRAR STOCK ACTUAL al cambiar selección
        // ══════════════════════════════════════════
        private void ActualizarStockActual()
        {
            try
            {
                if (cmbJugadorInv.SelectedValue == null || cmbArtefacto.SelectedValue == null) return;

                int idJugador = Convert.ToInt32(cmbJugadorInv.SelectedValue);
                int idArtefacto = Convert.ToInt32(cmbArtefacto.SelectedValue);
                int stock = objNegocio.ObtenerCantidadActual(idJugador, idArtefacto);

                lblCantidadActual.Text = stock > 0
                    ? $"Stock actual: {stock} unidad(es)"
                    : "Stock actual: No tiene este artefacto";
            }
            catch { lblCantidadActual.Text = "Stock actual: -"; }
        }

        private void cmbJugadorInv_SelectedIndexChanged(object sender, EventArgs e)
            => ActualizarStockActual();

        private void cmbArtefacto_SelectedIndexChanged(object sender, EventArgs e)
            => ActualizarStockActual();

        // ══════════════════════════════════════════
        // GRIDS
        // ══════════════════════════════════════════
        private void CargarGridTodo()
        {
            dgvInventario.DataSource = objNegocio.ListarInventario();
        }


        private void FrmInventario_Load(object sender, EventArgs e)
        {

        }

        private void btnVerInventario_Click(object sender, EventArgs e)
        {
            if (cmbJugadorInv.SelectedValue == null) return;
            int idJugador = Convert.ToInt32(cmbJugadorInv.SelectedValue);
            dgvInventario.DataSource = objNegocio.ListarPorJugador(idJugador);
        }

        private void btnVerTodo_Click(object sender, EventArgs e) => CargarGridTodo();

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                int idJugador = Convert.ToInt32(cmbJugadorInv.SelectedValue);
                int idArtefacto = Convert.ToInt32(cmbArtefacto.SelectedValue);
                int cantidad = Convert.ToInt32(nudCantidad.Value);

                objNegocio.AgregarObjeto(idJugador, idArtefacto, cantidad);
                MessageBox.Show($"✅ {cantidad} objeto(s) agregado(s) al inventario.", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                ActualizarStockActual();
                btnVerInventario_Click(sender, e); // refrescar grid del jugador
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnQuitar_Click(object sender, EventArgs e)
        {
            try
            {
                int idJugador = Convert.ToInt32(cmbJugadorInv.SelectedValue);
                int idArtefacto = Convert.ToInt32(cmbArtefacto.SelectedValue);
                int cantidad = Convert.ToInt32(nudCantidad.Value);

                int stockActual = objNegocio.ObtenerCantidadActual(idJugador, idArtefacto);
                if (stockActual == 0)
                {
                    MessageBox.Show("❌ El jugador no tiene ese artefacto.", "Aviso",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string msg = cantidad >= stockActual
                    ? $"¿Quitar TODO ({stockActual} unidades)? El registro se eliminará."
                    : $"¿Quitar {cantidad} unidad(es)? Quedarán {stockActual - cantidad}.";

                var confirm = MessageBox.Show(msg, "Confirmar",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirm == DialogResult.Yes)
                {
                    objNegocio.QuitarObjeto(idJugador, idArtefacto, cantidad);
                    MessageBox.Show("✅ Objeto(s) quitado(s) del inventario.", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    ActualizarStockActual();
                    btnVerInventario_Click(sender, e);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnVaciar_Click(object sender, EventArgs e)
        {
            try
            {
                int idJugador = Convert.ToInt32(cmbJugadorInv.SelectedValue);
                string nombre = cmbJugadorInv.Text;

                var confirm = MessageBox.Show(
                    $"¿Vaciar TODO el inventario de {nombre}? Esta acción no se puede deshacer.",
                    "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (confirm == DialogResult.Yes)
                {
                    int r = objNegocio.VaciarInventario(idJugador);
                    MessageBox.Show(r > 0
                        ? $"✅ Inventario de {nombre} vaciado."
                        : $"ℹ️ {nombre} no tenía objetos en el inventario.",
                        "Resultado", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    ActualizarStockActual();
                    CargarGridTodo();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}