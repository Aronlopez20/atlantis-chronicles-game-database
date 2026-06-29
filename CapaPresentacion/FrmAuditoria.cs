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

namespace CapaPresentacion
{
    public partial class FrmAuditoria : Form
    {
        NAuditoria objNegocio = new NAuditoria();
        public FrmAuditoria()
        {
            InitializeComponent();
        }


        // ══════════════════════════════════════════
        // HELPERS
        // ══════════════════════════════════════════
        private void CargarComboUsuarios()
        {
            cmbFiltroUsuario.DataSource = objNegocio.ListarUsuariosCombo();
            cmbFiltroUsuario.DisplayMember = "username";
            cmbFiltroUsuario.ValueMember = "id_usuario";
        }

        private void CargarGrid(DataTable dt)
        {
            try
            {
                // Desconectar eventos para evitar conflictos
                dgvAuditoria.DataSource = null;
                dgvAuditoria.Rows.Clear();
                dgvAuditoria.Columns.Clear();

                // Propiedades base del grid
                dgvAuditoria.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvAuditoria.ReadOnly = true;
                dgvAuditoria.AllowUserToAddRows = false;
                dgvAuditoria.MultiSelect = false;
                dgvAuditoria.RowHeadersVisible = false;
                dgvAuditoria.AutoGenerateColumns = true;

                // Asignar datos
                dgvAuditoria.DataSource = dt;

                // Actualizar contador
                lblTotal.Text = "Total registros: " + dt.Rows.Count;

                // Configurar columnas DESPUÉS de asignar datos
                ConfigurarColumnas();

                // Colorear filas al final
                ColorearFilas();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar datos: " + ex.Message);
            }
        }

        // Colorear todas las filas al cargar
        private void ColorearFilas()
        {
            // ✅ Si no existe la columna accion (ej: vista Resumen) no colorear
            if (!dgvAuditoria.Columns.Contains("accion")) return;

            foreach (DataGridViewRow fila in dgvAuditoria.Rows)
            {
                if (fila.Cells["accion"].Value == null) continue;
                string accion = fila.Cells["accion"].Value.ToString().ToUpper();

                if (accion.Contains("INSERT"))
                {
                    fila.DefaultCellStyle.BackColor = Color.FromArgb(220, 255, 220);
                    fila.DefaultCellStyle.ForeColor = Color.DarkGreen;
                }
                else if (accion.Contains("UPDATE"))
                {
                    fila.DefaultCellStyle.BackColor = Color.FromArgb(255, 255, 200);
                    fila.DefaultCellStyle.ForeColor = Color.DarkOrange;
                }
                else if (accion.Contains("DELETE"))
                {
                    fila.DefaultCellStyle.BackColor = Color.FromArgb(255, 220, 220);
                    fila.DefaultCellStyle.ForeColor = Color.DarkRed;
                }
                else if (accion.Contains("LOGIN"))
                {
                    fila.DefaultCellStyle.BackColor = Color.FromArgb(220, 220, 255);
                    fila.DefaultCellStyle.ForeColor = Color.DarkBlue;
                }
            }

        }


        private void FrmAuditoria_Load(object sender, EventArgs e)
        {
            // ✅ AGREGA ESTA LÍNEA — conecta el evento del grid
            dgvAuditoria.CellClick += dgvAuditoria_CellClick;

            // ... resto de tu código igual
            cmbFiltroTabla.Items.AddRange(new string[]
            {
        "Usuario", "Jugador", "Ciudad_Atlante", "Guardian",
        "Evento", "Expedicion", "Jugador_Expedicion",
        "Mision", "Jugador_Mision", "Inventario",
        "Cristal", "Artefacto"
            });
            cmbFiltroTabla.SelectedIndex = 0;

            cmbFiltroAccion.Items.AddRange(new string[]
                { "INSERT", "UPDATE", "DELETE" });
            cmbFiltroAccion.SelectedIndex = 0;

            dtpDesde.Value = DateTime.Now.AddDays(-7);
            dtpHasta.Value = DateTime.Now;

            lblSesion.Text = "👤 Usuario activo: " + SesionActual.Username;
            lblFiltroActivo.Text = "Filtro activo: Todos los registros";
            lblDetalle.Text = "👆 Haz clic en una fila para ver el detalle...";

            CargarComboUsuarios();
            CargarGrid(objNegocio.ListarTodo());
        }

        // ══════════════════════════════════════════════════════
        // CONFIGURAR GRID — nombres bonitos de columnas
        // ══════════════════════════════════════════════════════
        private void ConfigurarColumnas()
        {
            if (dgvAuditoria.Columns.Count == 0) return;

            try
            {
                if (dgvAuditoria.Columns.Contains("id_auditoria"))
                {
                    dgvAuditoria.Columns["id_auditoria"].HeaderText = "ID";
                    dgvAuditoria.Columns["id_auditoria"].Width = 50;
                }

                if (dgvAuditoria.Columns.Contains("usuario"))
                {
                    dgvAuditoria.Columns["usuario"].HeaderText = "Usuario";
                    dgvAuditoria.Columns["usuario"].Width = 100;
                }

                if (dgvAuditoria.Columns.Contains("accion"))
                {
                    dgvAuditoria.Columns["accion"].HeaderText = "Acción";
                    dgvAuditoria.Columns["accion"].Width = 280;
                }

                if (dgvAuditoria.Columns.Contains("tabla_afectada"))
                {
                    dgvAuditoria.Columns["tabla_afectada"].HeaderText = "Tabla";
                    dgvAuditoria.Columns["tabla_afectada"].Width = 130;
                }

                if (dgvAuditoria.Columns.Contains("fecha_hora"))
                {
                    dgvAuditoria.Columns["fecha_hora"].HeaderText = "Fecha/Hora";
                    dgvAuditoria.Columns["fecha_hora"].Width = 140;
                    dgvAuditoria.Columns["fecha_hora"]
                        .DefaultCellStyle.Format = "dd/MM/yyyy HH:mm:ss";
                }

                if (dgvAuditoria.Columns.Contains("ip_cliente"))
                {
                    dgvAuditoria.Columns["ip_cliente"].HeaderText = "IP";
                    dgvAuditoria.Columns["ip_cliente"].Width = 110;
                }
            }
            catch { }
        }


        // ══════════════════════════════════════════════════════
        // COLOREAR FILAS según tipo de acción
        // ══════════════════════════════════════════════════════
        private void dgvAuditoria_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            if (dgvAuditoria.Rows[e.RowIndex].Cells["accion"].Value == null) return;

            string accion = dgvAuditoria.Rows[e.RowIndex]
                                        .Cells["accion"].Value.ToString().ToUpper();

            if (accion.Contains("INSERT"))
            {
                // Verde claro para INSERT
                dgvAuditoria.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(220, 255, 220);
                dgvAuditoria.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.DarkGreen;
            }
            else if (accion.Contains("UPDATE"))
            {
                // Amarillo claro para UPDATE
                dgvAuditoria.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(255, 255, 200);
                dgvAuditoria.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.DarkOrange;
            }
            else if (accion.Contains("DELETE"))
            {
                // Rojo claro para DELETE
                dgvAuditoria.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(255, 220, 220);
                dgvAuditoria.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.DarkRed;
            }
            else if (accion.Contains("LOGIN"))
            {
                // Azul claro para LOGIN
                dgvAuditoria.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(220, 220, 255);
                dgvAuditoria.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.DarkBlue;
            }
        }



        // ══════════════════════════════════════════
        // FILTROS
        // ══════════════════════════════════════════
        private void btnVerTodo_Click(object sender, EventArgs e)
        {
            CargarGrid(objNegocio.ListarTodo());
            lblFiltroActivo.Text = "Filtro activo: Todos los registros";
        }

        private void btnFiltrarTabla_Click(object sender, EventArgs e)
        {
            string tabla = cmbFiltroTabla.SelectedItem.ToString();
            CargarGrid(objNegocio.FiltrarPorTabla(tabla));
            lblFiltroActivo.Text = "Filtro activo: Tabla = " + tabla;
        }

        private void btnFiltrarAccion_Click(object sender, EventArgs e)
        {
            string accion = cmbFiltroAccion.SelectedItem.ToString();
            CargarGrid(objNegocio.FiltrarPorAccion(accion));
            lblFiltroActivo.Text = "Filtro activo: Acción = " + accion;
        }

        private void btnFiltrarUsuario_Click(object sender, EventArgs e)
        {
            try
            {
                int idUsuario = Convert.ToInt32(cmbFiltroUsuario.SelectedValue);
                string nombre = cmbFiltroUsuario.Text;
                CargarGrid(objNegocio.FiltrarPorUsuario(idUsuario));
                lblFiltroActivo.Text = "Filtro activo: Usuario = " + nombre;
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnFiltrarFecha_Click(object sender, EventArgs e)
        {
            try
            {
                CargarGrid(objNegocio.FiltrarPorFecha(dtpDesde.Value, dtpHasta.Value));
                lblFiltroActivo.Text = $"Filtro activo: Fecha " +
                    $"{dtpDesde.Value:dd/MM/yyyy} al {dtpHasta.Value:dd/MM/yyyy}";
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnResumen_Click(object sender, EventArgs e)
        {
            CargarGrid(objNegocio.ResumenPorTabla());
            lblTotal.Text = "Total tablas: " + dgvAuditoria.Rows.Count;
            lblFiltroActivo.Text = "Vista: Resumen por tabla";
        }

        // ══════════════════════════════════════════════════════
        // DETALLE AL HACER CLIC EN UNA FILA
        // ══════════════════════════════════════════════════════
        private void dgvAuditoria_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Ignorar clic en cabecera
            if (e.RowIndex < 0) return;

            try
            {
                DataGridViewRow fila = dgvAuditoria.Rows[e.RowIndex];

                // ── Vista RESUMEN (tiene columnas distintas) ──────────
                if (dgvAuditoria.Columns.Contains("tabla_afectada") &&
                    dgvAuditoria.Columns.Contains("total_acciones"))
                {
                    string tabla = fila.Cells["tabla_afectada"].Value?.ToString() ?? "-";
                    string total = fila.Cells["total_acciones"].Value?.ToString() ?? "0";
                    string inserts = fila.Cells["inserts"].Value?.ToString() ?? "0";
                    string updates = fila.Cells["updates"].Value?.ToString() ?? "0";
                    string deletes = fila.Cells["deletes"].Value?.ToString() ?? "0";

                    lblDetalle.Text = $"📊 Tabla: {tabla}   |   " +
                                      $"Total: {total}   |   " +
                                      $"✅ Inserts: {inserts}   |   " +
                                      $"✏️ Updates: {updates}   |   " +
                                      $"🗑️ Deletes: {deletes}";
                    return;
                }

                // ── Vista NORMAL (tiene todas las columnas) ───────────
                if (!dgvAuditoria.Columns.Contains("accion")) return;

                string usuario = fila.Cells["usuario"].Value?.ToString() ?? "Sistema";
                string accion = fila.Cells["accion"].Value?.ToString() ?? "-";
                string tabla2 = fila.Cells["tabla_afectada"].Value?.ToString() ?? "-";
                string fecha = fila.Cells["fecha_hora"].Value?.ToString() ?? "-";
                string ip = fila.Cells["ip_cliente"].Value?.ToString() ?? "-";

                // Detectar tipo de acción para el ícono
                string icono = "📋";
                if (accion.ToUpper().Contains("INSERT")) icono = "✅";
                else if (accion.ToUpper().Contains("UPDATE")) icono = "✏️";
                else if (accion.ToUpper().Contains("DELETE")) icono = "🗑️";
                else if (accion.ToUpper().Contains("LOGIN")) icono = "🔑";

                lblDetalle.Text = $"{icono} {accion}   |   " +
                                  $"👤 {usuario}   |   " +
                                  $"🗄️ {tabla2}   |   " +
                                  $"🕐 {fecha}   |   " +
                                  $"🖥️ {ip}";
            }
            catch { }
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }
    }
}
