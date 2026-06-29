using CapaEntidades;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatos
{
    public class DAuditoria
    {
        private CD_Conexion conexion = new CD_Conexion();

        // ══════════════════════════════════════════
        // REGISTRAR (se llama desde CapaDatos de
        // cada módulo después de INSERT/UPDATE/DELETE)
        // ══════════════════════════════════════════
        public void Registrar(int? idUsuario, string accion, string tablaAfectada)
        {
            try
            {
                using (SqlConnection con = conexion.ObtenerConexion())
                {
                    string query = @"INSERT INTO Auditoria 
                                        (id_usuario, accion, tabla_afectada, fecha_hora, ip_cliente)
                                     VALUES 
                                        (@id_usuario, @accion, @tabla, GETDATE(), @ip)";
                    SqlCommand cmd = new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue("@id_usuario",
                        idUsuario.HasValue ? (object)idUsuario.Value : DBNull.Value);
                    cmd.Parameters.AddWithValue("@accion", accion);
                    cmd.Parameters.AddWithValue("@tabla", tablaAfectada);
                    cmd.Parameters.AddWithValue("@ip", ObtenerIp());

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch
            {
                // La auditoría nunca debe interrumpir la operación principal
            }
        }

        // Obtener IP de la máquina local
        private string ObtenerIp()
        {
            try
            {
                string host = Dns.GetHostName();
                IPAddress[] ips = Dns.GetHostAddresses(host);
                foreach (IPAddress ip in ips)
                    if (ip.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
                        return ip.ToString();
                return "127.0.0.1";
            }
            catch { return "Desconocida"; }
        }

        // ══════════════════════════════════════════
        // CONSULTAS
        // ══════════════════════════════════════════

        // Listar todo
        public DataTable ListarTodo()
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                string query = @"SELECT 
                                    a.id_auditoria,
                                    ISNULL(u.username, 'Sistema') AS usuario,
                                    a.accion,
                                    a.tabla_afectada,
                                    a.fecha_hora,
                                    a.ip_cliente
                                 FROM Auditoria a
                                 LEFT JOIN Usuario u ON a.id_usuario = u.id_usuario
                                 ORDER BY a.fecha_hora DESC";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                da.Fill(dt);
            }
            return dt;
        }

        // Filtrar por tabla afectada
        public DataTable FiltrarPorTabla(string tabla)
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                string query = @"SELECT 
                                    a.id_auditoria,
                                    ISNULL(u.username, 'Sistema') AS usuario,
                                    a.accion,
                                    a.tabla_afectada,
                                    a.fecha_hora,
                                    a.ip_cliente
                                 FROM Auditoria a
                                 LEFT JOIN Usuario u ON a.id_usuario = u.id_usuario
                                 WHERE a.tabla_afectada = @tabla
                                 ORDER BY a.fecha_hora DESC";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@tabla", tabla);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            return dt;
        }

        // Filtrar por acción (INSERT / UPDATE / DELETE)
        public DataTable FiltrarPorAccion(string accion)
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                string query = @"SELECT 
                                    a.id_auditoria,
                                    ISNULL(u.username, 'Sistema') AS usuario,
                                    a.accion,
                                    a.tabla_afectada,
                                    a.fecha_hora,
                                    a.ip_cliente
                                 FROM Auditoria a
                                 LEFT JOIN Usuario u ON a.id_usuario = u.id_usuario
                                 WHERE a.accion LIKE '%' + @accion + '%'
                                 ORDER BY a.fecha_hora DESC";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@accion", accion);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            return dt;
        }

        // Filtrar por rango de fechas
        public DataTable FiltrarPorFecha(DateTime desde, DateTime hasta)
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                string query = @"SELECT 
                                    a.id_auditoria,
                                    ISNULL(u.username, 'Sistema') AS usuario,
                                    a.accion,
                                    a.tabla_afectada,
                                    a.fecha_hora,
                                    a.ip_cliente
                                 FROM Auditoria a
                                 LEFT JOIN Usuario u ON a.id_usuario = u.id_usuario
                                 WHERE a.fecha_hora BETWEEN @desde AND @hasta
                                 ORDER BY a.fecha_hora DESC";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@desde", desde.Date);
                cmd.Parameters.AddWithValue("@hasta", hasta.Date.AddDays(1).AddSeconds(-1));
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            return dt;
        }

        // Filtrar por usuario
        public DataTable FiltrarPorUsuario(int idUsuario)
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                string query = @"SELECT 
                                    a.id_auditoria,
                                    ISNULL(u.username, 'Sistema') AS usuario,
                                    a.accion,
                                    a.tabla_afectada,
                                    a.fecha_hora,
                                    a.ip_cliente
                                 FROM Auditoria a
                                 LEFT JOIN Usuario u ON a.id_usuario = u.id_usuario
                                 WHERE a.id_usuario = @id
                                 ORDER BY a.fecha_hora DESC";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", idUsuario);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            return dt;
        }

        // Resumen: conteo por tabla
        public DataTable ResumenPorTabla()
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                string query = @"SELECT 
                                    tabla_afectada,
                                    COUNT(*) AS total_acciones,
                                    SUM(CASE WHEN accion LIKE '%INSERT%' THEN 1 ELSE 0 END) AS inserts,
                                    SUM(CASE WHEN accion LIKE '%UPDATE%' THEN 1 ELSE 0 END) AS updates,
                                    SUM(CASE WHEN accion LIKE '%DELETE%' THEN 1 ELSE 0 END) AS deletes
                                 FROM Auditoria
                                 GROUP BY tabla_afectada
                                 ORDER BY total_acciones DESC";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                da.Fill(dt);
            }
            return dt;
        }

        // Listar usuarios para combo filtro
        public DataTable ListarUsuariosCombo()
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                string query = "SELECT id_usuario, username FROM Usuario ORDER BY username";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                da.Fill(dt);
            }
            return dt;
        }
    }
}