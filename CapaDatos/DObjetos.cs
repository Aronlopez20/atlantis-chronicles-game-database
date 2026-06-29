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
    public class DObjetos
    {
        private CD_Conexion conexion = new CD_Conexion();

        // ══════════════════════════════════════════
        // CRISTALES
        // ══════════════════════════════════════════

        public DataTable ListarCristales()
        {
            DataTable dt = new DataTable();

            using (SqlConnection con = conexion.ObtenerConexion())
            {
                string query = @"SELECT id_cristal, nombre_cristal, tipo, poder, rareza
                                 FROM Cristal ORDER BY rareza, poder DESC";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                da.Fill(dt);
            }
            return dt;
        }

        public DataTable ListarCristalesCombo()
        {
            DataTable dt = new DataTable();

            using (SqlConnection con = conexion.ObtenerConexion())
            {
                string query = @"SELECT -1 AS id_cristal, '(Sin cristal)' AS nombre_cristal
                                 UNION ALL
                                 SELECT id_cristal, nombre_cristal FROM Cristal
                                 ORDER BY nombre_cristal";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                da.Fill(dt);
            }
            return dt;
        }

        public DataTable ListarCristalesPorRareza(string rareza)
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand(
                    @"SELECT id_cristal, nombre_cristal, tipo, poder, rareza
                      FROM Cristal WHERE rareza = @rareza ORDER BY poder DESC", con);
                cmd.Parameters.AddWithValue("@rareza", rareza);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            return dt;
        }

        public ECristal ObtenerCristalPorId(int id)
        {
            ECristal obj = null;
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT * FROM Cristal WHERE id_cristal = @id", con);
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                    obj = new ECristal
                    {
                        IdCristal = Convert.ToInt32(dr["id_cristal"]),
                        NombreCristal = dr["nombre_cristal"].ToString(),
                        Tipo = dr["tipo"].ToString(),
                        Poder = Convert.ToInt32(dr["poder"]),
                        Rareza = dr["rareza"].ToString()
                    };
            }
            return obj;
        }

        public int InsertarCristal(ECristal obj)
        {
            int resultado = 0;
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                string query = @"INSERT INTO Cristal (nombre_cristal, tipo, poder, rareza)
                                 VALUES (@nombre, @tipo, @poder, @rareza)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@nombre", obj.NombreCristal);
                cmd.Parameters.AddWithValue("@tipo", obj.Tipo);
                cmd.Parameters.AddWithValue("@poder", obj.Poder);
                cmd.Parameters.AddWithValue("@rareza", obj.Rareza);
                con.Open();
                resultado = cmd.ExecuteNonQuery();

                if (resultado > 0)
                    new DAuditoria().Registrar(
                        SesionActual.IdUsuario,
                        "INSERT - Nuevo cristal: " + obj.NombreCristal + " | Rareza: " + obj.Rareza,
                        "Cristal");
            }
            return resultado;
        }

        public int ActualizarCristal(ECristal obj)
        {
            int resultado = 0;
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                string query = @"UPDATE Cristal SET
                                    nombre_cristal = @nombre,
                                    tipo           = @tipo,
                                    poder          = @poder,
                                    rareza         = @rareza
                                 WHERE id_cristal  = @id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@nombre", obj.NombreCristal);
                cmd.Parameters.AddWithValue("@tipo", obj.Tipo);
                cmd.Parameters.AddWithValue("@poder", obj.Poder);
                cmd.Parameters.AddWithValue("@rareza", obj.Rareza);
                cmd.Parameters.AddWithValue("@id", obj.IdCristal);
                con.Open();
                resultado = cmd.ExecuteNonQuery();

                if (resultado > 0)
                    new DAuditoria().Registrar(
                        SesionActual.IdUsuario,
                        "UPDATE - Editó cristal: " + obj.NombreCristal + " | ID: " + obj.IdCristal,
                        "Cristal");
            }
            return resultado;
        }

        // ══════════════════════════════════════════
        // ARTEFACTOS
        // ══════════════════════════════════════════

        public DataTable ListarArtefactos()
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                string query = @"SELECT a.id_artefacto, a.nombre_artefacto, a.descripcion,
                                        a.valor, a.nivel_requerido,
                                        ISNULL(c.nombre_cristal, 'Sin cristal') AS nombre_cristal,
                                        ISNULL(c.rareza,         'N/A')         AS rareza_cristal,
                                        ISNULL(c.poder,          0)             AS poder_cristal
                                 FROM Artefacto a
                                 LEFT JOIN Cristal c ON a.id_cristal = c.id_cristal
                                 ORDER BY a.nivel_requerido, a.nombre_artefacto";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                da.Fill(dt);
            }
            return dt;
        }

        public DataTable ListarArtefactosPorCristal(int idCristal)
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand(
                    @"SELECT a.id_artefacto, a.nombre_artefacto, a.valor, a.nivel_requerido,
                             c.nombre_cristal, c.rareza AS rareza_cristal, c.poder AS poder_cristal
                      FROM Artefacto a
                      INNER JOIN Cristal c ON a.id_cristal = c.id_cristal
                      WHERE a.id_cristal = @id ORDER BY a.nivel_requerido", con);
                cmd.Parameters.AddWithValue("@id", idCristal);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            return dt;
        }

        public EArtefacto ObtenerArtefactoPorId(int id)
        {
            EArtefacto obj = null;
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                string query = @"SELECT a.*,
                                    ISNULL(c.nombre_cristal, 'Sin cristal') AS nombre_cristal,
                                    ISNULL(c.rareza,         'N/A')         AS rareza_cristal,
                                    ISNULL(c.poder,          0)             AS poder_cristal
                                 FROM Artefacto a
                                 LEFT JOIN Cristal c ON a.id_cristal = c.id_cristal
                                 WHERE a.id_artefacto = @id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                    obj = new EArtefacto
                    {
                        IdArtefacto = Convert.ToInt32(dr["id_artefacto"]),
                        NombreArtefacto = dr["nombre_artefacto"].ToString(),
                        Descripcion = dr["descripcion"].ToString(),
                        Valor = Convert.ToInt32(dr["valor"]),
                        NivelRequerido = Convert.ToInt32(dr["nivel_requerido"]),
                        IdCristal = dr["id_cristal"] == DBNull.Value
                                            ? (int?)null
                                            : Convert.ToInt32(dr["id_cristal"]),
                        NombreCristal = dr["nombre_cristal"].ToString(),
                        RarezaCristal = dr["rareza_cristal"].ToString(),
                        PoderCristal = Convert.ToInt32(dr["poder_cristal"])
                    };
            }
            return obj;
        }

        public int InsertarArtefacto(EArtefacto obj)
        {
            int resultado = 0;
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                string query = @"INSERT INTO Artefacto
                                    (nombre_artefacto, descripcion, valor, nivel_requerido, id_cristal)
                                 VALUES (@nombre, @desc, @valor, @nivel, @id_cristal)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@nombre", obj.NombreArtefacto);
                cmd.Parameters.AddWithValue("@desc", obj.Descripcion);
                cmd.Parameters.AddWithValue("@valor", obj.Valor);
                cmd.Parameters.AddWithValue("@nivel", obj.NivelRequerido);
                cmd.Parameters.AddWithValue("@id_cristal",
                    obj.IdCristal.HasValue && obj.IdCristal > 0
                        ? (object)obj.IdCristal.Value : DBNull.Value);
                con.Open();
                resultado = cmd.ExecuteNonQuery();

                if (resultado > 0)
                    new DAuditoria().Registrar(
                        SesionActual.IdUsuario,
                        "INSERT - Nuevo artefacto: " + obj.NombreArtefacto + " | Nivel req: " + obj.NivelRequerido,
                        "Artefacto");
            }
            return resultado;
        }

        public int ActualizarArtefacto(EArtefacto obj)
        {
            int resultado = 0;
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                string query = @"UPDATE Artefacto SET
                                    nombre_artefacto = @nombre,
                                    descripcion      = @desc,
                                    valor            = @valor,
                                    nivel_requerido  = @nivel,
                                    id_cristal       = @id_cristal
                                 WHERE id_artefacto  = @id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@nombre", obj.NombreArtefacto);
                cmd.Parameters.AddWithValue("@desc", obj.Descripcion);
                cmd.Parameters.AddWithValue("@valor", obj.Valor);
                cmd.Parameters.AddWithValue("@nivel", obj.NivelRequerido);
                cmd.Parameters.AddWithValue("@id_cristal",
                    obj.IdCristal.HasValue && obj.IdCristal > 0
                        ? (object)obj.IdCristal.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@id", obj.IdArtefacto);
                con.Open();
                resultado = cmd.ExecuteNonQuery();

                if (resultado > 0)
                    new DAuditoria().Registrar(
                        SesionActual.IdUsuario,
                        "UPDATE - Editó artefacto: " + obj.NombreArtefacto + " | ID: " + obj.IdArtefacto,
                        "Artefacto");
            }
            return resultado;
        }
    }
}