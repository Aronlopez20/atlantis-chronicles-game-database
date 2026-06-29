using System;
using System.Data;
using System.Data.SqlClient;
using CapaEntidades;

namespace CapaDatos
{
        public class DUsuario
        {
            // Objeto para obtener la conexión a la base de datos
            private CD_Conexion conexion = new CD_Conexion();

            // INSERTAR
            public int Insertar(EUsuario obj)
            {
                int resultado = 0;

                using (SqlConnection con = conexion.ObtenerConexion())
                {
                    string query = @"INSERT INTO Usuario
                                (username, correo, password_hash, estado)
                                VALUES
                                (@username, @correo, @password_hash, @estado)";

                    SqlCommand cmd = new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue("@username", obj.Username);
                    cmd.Parameters.AddWithValue("@correo", obj.Correo);
                    cmd.Parameters.AddWithValue("@password_hash", obj.PasswordHash);
                    cmd.Parameters.AddWithValue("@estado", obj.Estado);

                    con.Open();
                    resultado = cmd.ExecuteNonQuery();
                }

                return resultado;
            }

            // ACTUALIZAR
            public int Actualizar(EUsuario obj)
            {
                int resultado = 0;

                using (SqlConnection con = conexion.ObtenerConexion())
                {
                    string query = @"UPDATE Usuario
                                 SET username = @username,
                                     correo = @correo,
                                     estado = @estado
                                 WHERE id_usuario = @id";

                    SqlCommand cmd = new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue("@username", obj.Username);
                    cmd.Parameters.AddWithValue("@correo", obj.Correo);
                    cmd.Parameters.AddWithValue("@estado", obj.Estado);
                    cmd.Parameters.AddWithValue("@id", obj.IdUsuario);

                    con.Open();
                    resultado = cmd.ExecuteNonQuery();
                }

                return resultado;
            }

            // CAMBIAR ESTADO
            public int CambiarEstado(int idUsuario, string nuevoEstado)
            {
                int resultado = 0;

                using (SqlConnection con = conexion.ObtenerConexion())
                {
                    string query = @"UPDATE Usuario
                                 SET estado = @estado
                                 WHERE id_usuario = @id";

                    SqlCommand cmd = new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue("@estado", nuevoEstado);
                    cmd.Parameters.AddWithValue("@id", idUsuario);

                    con.Open();
                    resultado = cmd.ExecuteNonQuery();
                }

                return resultado;
            }

            // LISTAR
            public DataTable Listar()
            {
                DataTable dt = new DataTable();

                using (SqlConnection con = conexion.ObtenerConexion())
                {
                    string query = @"SELECT
                                    id_usuario,
                                    username,
                                    correo,
                                    fecha_registro,
                                    estado
                                 FROM Usuario";

                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    da.Fill(dt);
                }

                return dt;
            }

            // OBTENER POR ID
            public EUsuario ObtenerPorId(int id)
            {
                EUsuario obj = null;

                using (SqlConnection con = conexion.ObtenerConexion())
                {
                    string query = @"SELECT *
                                 FROM Usuario
                                 WHERE id_usuario = @id";

                    SqlCommand cmd = new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue("@id", id);

                    con.Open();

                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.Read())
                    {
                        obj = new EUsuario
                        {
                            IdUsuario = Convert.ToInt32(dr["id_usuario"]),
                            Username = dr["username"].ToString(),
                            Correo = dr["correo"].ToString(),
                            PasswordHash = dr["password_hash"].ToString(),
                            FechaRegistro = Convert.ToDateTime(dr["fecha_registro"]),
                            Estado = dr["estado"].ToString()
                        };
                    }

                    dr.Close();
                }

                return obj;
            }
        }
    }