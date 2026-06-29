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
    public class DJugador
    {
        private CD_Conexion conexion = new CD_Conexion();

        public int Insertar(EJugador obj)
        {
            int resultado = 0;
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                string query = @"INSERT INTO Jugador 
                                    (id_usuario, nombre_personaje, nivel, experiencia, clase, salud, energia)
                                 VALUES 
                                    (@id_usuario, @nombre, @nivel, @exp, @clase, @salud, @energia)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id_usuario", obj.IdUsuario);
                cmd.Parameters.AddWithValue("@nombre", obj.NombrePersonaje);
                cmd.Parameters.AddWithValue("@nivel", obj.Nivel);
                cmd.Parameters.AddWithValue("@exp", obj.Experiencia);
                cmd.Parameters.AddWithValue("@clase", obj.Clase);
                cmd.Parameters.AddWithValue("@salud", obj.Salud);
                cmd.Parameters.AddWithValue("@energia", obj.Energia);
                con.Open();
                resultado = cmd.ExecuteNonQuery();

                if (resultado > 0)
                {
                    new DAuditoria().Registrar(
                        SesionActual.IdUsuario,
                        "INSERT - Nuevo personaje: " + obj.NombrePersonaje + " | Clase: " + obj.Clase,
                        "Jugador"
                    );
                }
            }
            return resultado;
        }

        public int Actualizar(EJugador obj)
        {
            int resultado = 0;
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                string query = @"UPDATE Jugador SET
                                    nombre_personaje = @nombre,
                                    nivel            = @nivel,
                                    experiencia      = @exp,
                                    clase            = @clase,
                                    salud            = @salud,
                                    energia          = @energia
                                 WHERE id_jugador = @id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@nombre", obj.NombrePersonaje);
                cmd.Parameters.AddWithValue("@nivel", obj.Nivel);
                cmd.Parameters.AddWithValue("@exp", obj.Experiencia);
                cmd.Parameters.AddWithValue("@clase", obj.Clase);
                cmd.Parameters.AddWithValue("@salud", obj.Salud);
                cmd.Parameters.AddWithValue("@energia", obj.Energia);
                cmd.Parameters.AddWithValue("@id", obj.IdJugador);
                con.Open();
                resultado = cmd.ExecuteNonQuery();

                if (resultado > 0)
                {
                    new DAuditoria().Registrar(
                        SesionActual.IdUsuario,
                        "UPDATE - Editó personaje: " + obj.NombrePersonaje + " | ID: " + obj.IdJugador,
                        "Jugador"
                    );
                }
            }
            return resultado;
        }

        public DataTable Listar()
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                string query = @"SELECT 
                                    j.id_jugador,
                                    u.username,
                                    j.nombre_personaje,
                                    j.clase,
                                    j.nivel,
                                    j.experiencia,
                                    j.salud,
                                    j.energia,
                                    j.fecha_creacion
                                 FROM Jugador j
                                 INNER JOIN Usuario u ON j.id_usuario = u.id_usuario";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                da.Fill(dt);
            }
            return dt;
        }

        public EJugador ObtenerPorId(int id)
        {
            EJugador obj = null;
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                string query = @"SELECT j.*, u.username 
                                 FROM Jugador j
                                 INNER JOIN Usuario u ON j.id_usuario = u.id_usuario
                                 WHERE j.id_jugador = @id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    obj = new EJugador
                    {
                        IdJugador = Convert.ToInt32(dr["id_jugador"]),
                        IdUsuario = Convert.ToInt32(dr["id_usuario"]),
                        Username = dr["username"].ToString(),
                        NombrePersonaje = dr["nombre_personaje"].ToString(),
                        Nivel = Convert.ToInt32(dr["nivel"]),
                        Experiencia = Convert.ToInt32(dr["experiencia"]),
                        Clase = dr["clase"].ToString(),
                        Salud = Convert.ToInt32(dr["salud"]),
                        Energia = Convert.ToInt32(dr["energia"]),
                        FechaCreacion = Convert.ToDateTime(dr["fecha_creacion"])
                    };
                }
            }
            return obj;
        }

        public DataTable ListarUsuarios()
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                string query = "SELECT id_usuario, username FROM Usuario WHERE estado = 'Activo'";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                da.Fill(dt);
            }
            return dt;
        }
    }
}