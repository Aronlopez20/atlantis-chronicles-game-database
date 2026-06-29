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
    public class DInventario
    {
        private CD_Conexion conexion = new CD_Conexion();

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

        public DataTable ListarArtefactosCombo()
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                string query = @"SELECT a.id_artefacto, a.nombre_artefacto,
                                        a.nivel_requerido,
                                        ISNULL(c.nombre_cristal, 'Sin cristal') AS cristal
                                 FROM Artefacto a
                                 LEFT JOIN Cristal c ON a.id_cristal = c.id_cristal
                                 ORDER BY a.nombre_artefacto";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                da.Fill(dt);
            }
            return dt;
        }

        public DataTable ListarInventario()
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                string query = @"SELECT i.id_inventario, j.nombre_personaje,
                                        a.nombre_artefacto, a.valor, a.nivel_requerido,
                                        ISNULL(c.nombre_cristal, 'Sin cristal') AS nombre_cristal,
                                        i.cantidad
                                 FROM Inventario i
                                 INNER JOIN Jugador   j ON i.id_jugador   = j.id_jugador
                                 INNER JOIN Artefacto a ON i.id_artefacto = a.id_artefacto
                                 LEFT  JOIN Cristal   c ON a.id_cristal   = c.id_cristal
                                 ORDER BY j.nombre_personaje, a.nombre_artefacto";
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
                string query = @"SELECT i.id_inventario, a.nombre_artefacto,
                                        a.valor, a.nivel_requerido,
                                        ISNULL(c.nombre_cristal, 'Sin cristal') AS nombre_cristal,
                                        i.cantidad
                                 FROM Inventario i
                                 INNER JOIN Artefacto a ON i.id_artefacto = a.id_artefacto
                                 LEFT  JOIN Cristal   c ON a.id_cristal   = c.id_cristal
                                 WHERE i.id_jugador = @id
                                 ORDER BY a.nombre_artefacto";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", idJugador);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            return dt;
        }

        public int ObtenerIdInventario(int idJugador, int idArtefacto)
        {
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand(
                    @"SELECT id_inventario FROM Inventario
                      WHERE id_jugador = @idJ AND id_artefacto = @idA", con);
                cmd.Parameters.AddWithValue("@idJ", idJugador);
                cmd.Parameters.AddWithValue("@idA", idArtefacto);
                con.Open();
                object res = cmd.ExecuteScalar();
                return res != null ? Convert.ToInt32(res) : 0;
            }
        }

        public int ObtenerCantidad(int idJugador, int idArtefacto)
        {
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand(
                    @"SELECT ISNULL(cantidad, 0) FROM Inventario
                      WHERE id_jugador = @idJ AND id_artefacto = @idA", con);
                cmd.Parameters.AddWithValue("@idJ", idJugador);
                cmd.Parameters.AddWithValue("@idA", idArtefacto);
                con.Open();
                object res = cmd.ExecuteScalar();
                return res != null ? Convert.ToInt32(res) : 0;
            }
        }

        public int AgregarObjeto(int idJugador, int idArtefacto, int cantidad)
        {
            int idExistente = ObtenerIdInventario(idJugador, idArtefacto);
            int resultado = 0;

            using (SqlConnection con = conexion.ObtenerConexion())
            {
                con.Open();
                SqlCommand cmd;

                if (idExistente > 0)
                {
                    cmd = new SqlCommand(
                        "UPDATE Inventario SET cantidad = cantidad + @cant WHERE id_inventario = @id", con);
                    cmd.Parameters.AddWithValue("@cant", cantidad);
                    cmd.Parameters.AddWithValue("@id", idExistente);
                }
                else
                {
                    cmd = new SqlCommand(
                        @"INSERT INTO Inventario (id_jugador, id_artefacto, cantidad)
                          VALUES (@idJ, @idA, @cant)", con);
                    cmd.Parameters.AddWithValue("@idJ", idJugador);
                    cmd.Parameters.AddWithValue("@idA", idArtefacto);
                    cmd.Parameters.AddWithValue("@cant", cantidad);
                }

                resultado = cmd.ExecuteNonQuery();

                if (resultado > 0)
                    new DAuditoria().Registrar(
                        SesionActual.IdUsuario,
                        "INSERT - Agregó " + cantidad + " objeto(s) al inventario | Jugador ID " + idJugador + " | Artefacto ID " + idArtefacto,
                        "Inventario");
            }
            return resultado;
        }

        public int QuitarObjeto(int idJugador, int idArtefacto, int cantidad)
        {
            int idExistente = ObtenerIdInventario(idJugador, idArtefacto);
            if (idExistente == 0) return 0;

            int resultado = 0;
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                con.Open();
                SqlCommand cmdCheck = new SqlCommand(
                    "SELECT cantidad FROM Inventario WHERE id_inventario = @id", con);
                cmdCheck.Parameters.AddWithValue("@id", idExistente);
                int cantidadActual = Convert.ToInt32(cmdCheck.ExecuteScalar());

                SqlCommand cmd;
                string accionLog;

                if (cantidad >= cantidadActual)
                {
                    cmd = new SqlCommand(
                        "DELETE FROM Inventario WHERE id_inventario = @id", con);
                    cmd.Parameters.AddWithValue("@id", idExistente);
                    accionLog = "DELETE - Eliminó artefacto ID " + idArtefacto + " del inventario | Jugador ID " + idJugador;
                }
                else
                {
                    cmd = new SqlCommand(
                        "UPDATE Inventario SET cantidad = cantidad - @cant WHERE id_inventario = @id", con);
                    cmd.Parameters.AddWithValue("@cant", cantidad);
                    cmd.Parameters.AddWithValue("@id", idExistente);
                    accionLog = "DELETE - Quitó " + cantidad + " objeto(s) | Jugador ID " + idJugador + " | Artefacto ID " + idArtefacto;
                }

                resultado = cmd.ExecuteNonQuery();

                if (resultado > 0)
                    new DAuditoria().Registrar(SesionActual.IdUsuario, accionLog, "Inventario");
            }
            return resultado;
        }

        public int VaciarInventario(int idJugador)
        {
            int resultado = 0;
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand(
                    "DELETE FROM Inventario WHERE id_jugador = @id", con);
                cmd.Parameters.AddWithValue("@id", idJugador);
                con.Open();
                resultado = cmd.ExecuteNonQuery();

                if (resultado > 0)
                    new DAuditoria().Registrar(
                        SesionActual.IdUsuario,
                        "DELETE - Vació inventario completo | Jugador ID " + idJugador,
                        "Inventario");
            }
            return resultado;
        }
    }
}