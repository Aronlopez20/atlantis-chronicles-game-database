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
    public class DExpedicion
    {
        private CD_Conexion conexion = new CD_Conexion();

        public DataTable ListarExpediciones()
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                string query = @"SELECT e.id_expedicion, e.nombre_expedicion, e.descripcion,
                                        e.dificultad, e.recompensa_exp, c.nombre_ciudad
                                 FROM Expedicion e
                                 INNER JOIN Ciudad_Atlante c ON e.id_ciudad = c.id_ciudad
                                 ORDER BY e.dificultad";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                da.Fill(dt);
            }
            return dt;
        }

        public DataTable ListarExpedicionesCombo()
        {
            DataTable dt = new DataTable();
            using(SqlConnection con = conexion.ObtenerConexion())
            {
                string query = "SELECT id_expedicion, nombre_expedicion FROM Expedicion ORDER BY nombre_expedicion";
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

        public EExpedicion ObtenerExpedicionPorId(int id)
        {
            EExpedicion obj = null;
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                string query = @"SELECT e.*, c.nombre_ciudad FROM Expedicion e
                                 INNER JOIN Ciudad_Atlante c ON e.id_ciudad = c.id_ciudad
                                 WHERE e.id_expedicion = @id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                    obj = new EExpedicion
                    {
                        IdExpedicion = Convert.ToInt32(dr["id_expedicion"]),
                        NombreExpedicion = dr["nombre_expedicion"].ToString(),
                        Descripcion = dr["descripcion"].ToString(),
                        Dificultad = dr["dificultad"].ToString(),
                        RecompensaExp = Convert.ToInt32(dr["recompensa_exp"]),
                        IdCiudad = Convert.ToInt32(dr["id_ciudad"]),
                        NombreCiudad = dr["nombre_ciudad"].ToString()
                    };
            }
            return obj;
        }

        public int InsertarExpedicion(EExpedicion obj)
        {
            int resultado = 0;
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                string query = @"INSERT INTO Expedicion
                                    (nombre_expedicion, descripcion, dificultad, recompensa_exp, id_ciudad)
                                 VALUES (@nombre, @desc, @dificultad, @recompensa, @id_ciudad)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@nombre", obj.NombreExpedicion);
                cmd.Parameters.AddWithValue("@desc", obj.Descripcion);
                cmd.Parameters.AddWithValue("@dificultad", obj.Dificultad);
                cmd.Parameters.AddWithValue("@recompensa", obj.RecompensaExp);
                cmd.Parameters.AddWithValue("@id_ciudad", obj.IdCiudad);
                con.Open();
                resultado = cmd.ExecuteNonQuery();

                if (resultado > 0)
                    new DAuditoria().Registrar(
                        SesionActual.IdUsuario,
                        "INSERT - Nueva expedición: " + obj.NombreExpedicion + " | Dificultad: " + obj.Dificultad,
                        "Expedicion");
            }
            return resultado;
        }

        public bool YaInscrito(int idJugador, int idExpedicion)
        {
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand(
                    @"SELECT COUNT(*) FROM Jugador_Expedicion
                      WHERE id_jugador = @idJ AND id_expedicion = @idE", con);
                cmd.Parameters.AddWithValue("@idJ", idJugador);
                cmd.Parameters.AddWithValue("@idE", idExpedicion);
                con.Open();
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        public int Inscribir(EJugadorExpedicion obj)
        {
            int resultado = 0;
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                string query = @"INSERT INTO Jugador_Expedicion
                                    (id_jugador, id_expedicion, fecha_inicio, resultado)
                                 VALUES (@idJ, @idE, NULL, 'Pendiente')";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@idJ", obj.IdJugador);
                cmd.Parameters.AddWithValue("@idE", obj.IdExpedicion);
                con.Open();
                resultado = cmd.ExecuteNonQuery();

                if (resultado > 0)
                    new DAuditoria().Registrar(
                        SesionActual.IdUsuario,
                        "INSERT - Jugador ID " + obj.IdJugador + " inscrito en expedición ID " + obj.IdExpedicion,
                        "Jugador_Expedicion");
            }
            return resultado;
        }

        public int RegistrarInicio(int idJugador, int idExpedicion)
        {
            int resultado = 0;
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                string query = @"UPDATE Jugador_Expedicion SET
                                    fecha_inicio = GETDATE(),
                                    resultado    = 'En progreso'
                                 WHERE id_jugador    = @idJ
                                   AND id_expedicion = @idE
                                   AND fecha_inicio IS NULL";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@idJ", idJugador);
                cmd.Parameters.AddWithValue("@idE", idExpedicion);
                con.Open();
                resultado = cmd.ExecuteNonQuery();

                if (resultado > 0)
                    new DAuditoria().Registrar(
                        SesionActual.IdUsuario,
                        "UPDATE - Inició expedición ID " + idExpedicion + " | Jugador ID " + idJugador,
                        "Jugador_Expedicion");
            }
            return resultado;
        }

        public int RegistrarFin(int idJugador, int idExpedicion, string resultado)
        {
            int res = 0;
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                string query = @"UPDATE Jugador_Expedicion SET
                                    fecha_fin = GETDATE(),
                                    resultado = @resultado
                                 WHERE id_jugador    = @idJ
                                   AND id_expedicion = @idE
                                   AND fecha_inicio IS NOT NULL
                                   AND fecha_fin IS NULL";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@resultado", resultado);
                cmd.Parameters.AddWithValue("@idJ", idJugador);
                cmd.Parameters.AddWithValue("@idE", idExpedicion);
                con.Open();
                res = cmd.ExecuteNonQuery();

                if (res > 0)
                    new DAuditoria().Registrar(
                        SesionActual.IdUsuario,
                        "UPDATE - Finalizó expedición ID " + idExpedicion + " | Resultado: " + resultado,
                        "Jugador_Expedicion");
            }
            return res;
        }

        public DataTable ListarInscripciones()
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                string query = @"SELECT j.nombre_personaje, e.nombre_expedicion,
                                        c.nombre_ciudad, e.dificultad, e.recompensa_exp,
                                        je.fecha_inicio, je.fecha_fin, je.resultado,
                                        je.id_jugador, je.id_expedicion
                                 FROM Jugador_Expedicion je
                                 INNER JOIN Jugador j        ON je.id_jugador    = j.id_jugador
                                 INNER JOIN Expedicion e     ON je.id_expedicion = e.id_expedicion
                                 INNER JOIN Ciudad_Atlante c ON e.id_ciudad      = c.id_ciudad
                                 ORDER BY je.fecha_inicio DESC";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                da.Fill(dt);
            }
            return dt;
        }

        public DataTable ListarPorJugador(int idJugador)
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                string query = @"SELECT e.nombre_expedicion, c.nombre_ciudad,
                                        e.dificultad, e.recompensa_exp,
                                        je.fecha_inicio, je.fecha_fin, je.resultado,
                                        je.id_expedicion
                                 FROM Jugador_Expedicion je
                                 INNER JOIN Expedicion e     ON je.id_expedicion = e.id_expedicion
                                 INNER JOIN Ciudad_Atlante c ON e.id_ciudad      = c.id_ciudad
                                 WHERE je.id_jugador = @id
                                 ORDER BY je.fecha_inicio DESC";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", idJugador);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            return dt;
        }
    }
}