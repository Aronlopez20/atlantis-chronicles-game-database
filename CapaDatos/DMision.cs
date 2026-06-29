using CapaEntidades;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatos
{
    public class DMision
    {
        private CD_Conexion conexion = new CD_Conexion();

        public DataTable ListarMisiones()
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                string query = @"SELECT id_mision, nombre_mision, descripcion, recompensa, dificultad
                                 FROM Mision ORDER BY dificultad, nombre_mision";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                da.Fill(dt);
            }
            return dt;
        }

        public DataTable ListarMisionesCombo()
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                string query = "SELECT id_mision, nombre_mision FROM Mision ORDER BY nombre_mision";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                da.Fill(dt);
            }
            return dt;
        }

        public DataTable ListarJugadoresCombo()
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                string query = "SELECT id_jugador, nombre_personaje FROM Jugador ORDER BY nombre_personaje";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                da.Fill(dt);
            }
            return dt;
        }

        public EMision ObtenerMisionPorId(int id)
        {
            EMision obj = null;
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT * FROM Mision WHERE id_mision = @id", con);
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                    obj = new EMision
                    {
                        IdMision = Convert.ToInt32(dr["id_mision"]),
                        NombreMision = dr["nombre_mision"].ToString(),
                        Descripcion = dr["descripcion"].ToString(),
                        Recompensa = dr["recompensa"].ToString(),
                        Dificultad = dr["dificultad"].ToString()
                    };
            }
            return obj;
        }

        public int InsertarMision(EMision obj)
        {
            int resultado = 0;
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                string query = @"INSERT INTO Mision (nombre_mision, descripcion, recompensa, dificultad)
                                 VALUES (@nombre, @desc, @recompensa, @dificultad)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@nombre", obj.NombreMision);
                cmd.Parameters.AddWithValue("@desc", obj.Descripcion);
                cmd.Parameters.AddWithValue("@recompensa", obj.Recompensa);
                cmd.Parameters.AddWithValue("@dificultad", obj.Dificultad);
                con.Open();
                resultado = cmd.ExecuteNonQuery();

                if (resultado > 0)
                    new DAuditoria().Registrar(
                        SesionActual.IdUsuario,
                        "INSERT - Nueva misión: " + obj.NombreMision + " | Dificultad: " + obj.Dificultad,
                        "Mision");
            }
            return resultado;
        }

        public int ActualizarMision(EMision obj)
        {
            int resultado = 0;
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                string query = @"UPDATE Mision SET
                                    nombre_mision = @nombre,
                                    descripcion   = @desc,
                                    recompensa    = @recompensa,
                                    dificultad    = @dificultad
                                 WHERE id_mision  = @id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@nombre", obj.NombreMision);
                cmd.Parameters.AddWithValue("@desc", obj.Descripcion);
                cmd.Parameters.AddWithValue("@recompensa", obj.Recompensa);
                cmd.Parameters.AddWithValue("@dificultad", obj.Dificultad);
                cmd.Parameters.AddWithValue("@id", obj.IdMision);
                con.Open();
                resultado = cmd.ExecuteNonQuery();

                if (resultado > 0)
                    new DAuditoria().Registrar(
                        SesionActual.IdUsuario,
                        "UPDATE - Editó misión: " + obj.NombreMision + " | ID: " + obj.IdMision,
                        "Mision");
            }
            return resultado;
        }

        public bool YaAsignada(int idJugador, int idMision)
        {
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand(
                    @"SELECT COUNT(*) FROM Jugador_Mision
                      WHERE id_jugador = @idJ AND id_mision = @idM", con);
                cmd.Parameters.AddWithValue("@idJ", idJugador);
                cmd.Parameters.AddWithValue("@idM", idMision);
                con.Open();
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        public int AsignarMision(EJugadorMision obj)
        {
            int resultado = 0;
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                string query = @"INSERT INTO Jugador_Mision (id_jugador, id_mision, fecha_completada, estado)
                                 VALUES (@idJ, @idM, NULL, 'Pendiente')";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@idJ", obj.IdJugador);
                cmd.Parameters.AddWithValue("@idM", obj.IdMision);
                con.Open();
                resultado = cmd.ExecuteNonQuery();

                if (resultado > 0)
                    new DAuditoria().Registrar(
                        SesionActual.IdUsuario,
                        "INSERT - Misión ID " + obj.IdMision + " asignada a jugador ID " + obj.IdJugador,
                        "Jugador_Mision");
            }
            return resultado;
        }

        public int MarcarEnProgreso(int idJugador, int idMision)
        {
            int resultado = 0;
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                string query = @"UPDATE Jugador_Mision SET estado = 'En progreso'
                                 WHERE id_jugador = @idJ AND id_mision = @idM
                                   AND estado = 'Pendiente'";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@idJ", idJugador);
                cmd.Parameters.AddWithValue("@idM", idMision);
                con.Open();
                resultado = cmd.ExecuteNonQuery();

                if (resultado > 0)
                    new DAuditoria().Registrar(
                        SesionActual.IdUsuario,
                        "UPDATE - Misión ID " + idMision + " en progreso | Jugador ID " + idJugador,
                        "Jugador_Mision");
            }
            return resultado;
        }

        public int MarcarCompletada(int idJugador, int idMision)
        {
            int resultado = 0;
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                string query = @"UPDATE Jugador_Mision SET
                                    estado           = 'Completada',
                                    fecha_completada = GETDATE()
                                 WHERE id_jugador = @idJ AND id_mision = @idM
                                   AND estado = 'Pendiente'";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@idJ", idJugador);
                cmd.Parameters.AddWithValue("@idM", idMision);
                con.Open();
                resultado = cmd.ExecuteNonQuery();

                if (resultado > 0)
                    new DAuditoria().Registrar(
                        SesionActual.IdUsuario,
                        "UPDATE - Misión ID " + idMision + " completada | Jugador ID " + idJugador,
                        "Jugador_Mision");
            }
            return resultado;
        }

        public DataTable ListarAsignaciones()
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                string query = @"SELECT j.nombre_personaje, m.nombre_mision,
                                        m.dificultad, m.recompensa,
                                        jm.estado, jm.fecha_completada,
                                        jm.id_jugador, jm.id_mision
                                 FROM Jugador_Mision jm
                                 INNER JOIN Jugador j ON jm.id_jugador = j.id_jugador
                                 INNER JOIN Mision  m ON jm.id_mision  = m.id_mision
                                 ORDER BY jm.estado, j.nombre_personaje";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                da.Fill(dt);
            }
            return dt;
        }

        public DataTable ListarPorEstado(string estado)
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                string query = @"SELECT j.nombre_personaje, m.nombre_mision,
                                        m.dificultad, m.recompensa,
                                        jm.estado, jm.fecha_completada,
                                        jm.id_jugador, jm.id_mision
                                 FROM Jugador_Mision jm
                                 INNER JOIN Jugador j ON jm.id_jugador = j.id_jugador
                                 INNER JOIN Mision  m ON jm.id_mision  = m.id_mision
                                 WHERE jm.estado = @estado
                                 ORDER BY j.nombre_personaje";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@estado", estado);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            return dt;
        }

        public DataTable ListarPorJugador(int idJugador)
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                string query = @"SELECT m.nombre_mision, m.dificultad, m.recompensa,
                                        jm.estado, jm.fecha_completada, jm.id_mision
                                 FROM Jugador_Mision jm
                                 INNER JOIN Mision m ON jm.id_mision = m.id_mision
                                 WHERE jm.id_jugador = @id ORDER BY jm.estado";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", idJugador);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            return dt;
        }
    }
}