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
    public class DMundo
    {
        private CD_Conexion conexion = new CD_Conexion();

        // ══════════════════════════════════════════
        // CIUDADES
        // ══════════════════════════════════════════

        public DataTable ListarCiudades()
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                string query = @"SELECT id_ciudad, nombre_ciudad, region, nivel_peligro
                                 FROM Ciudad_Atlante ORDER BY nombre_ciudad";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                da.Fill(dt);
            }
            return dt;
        }

        public DataTable ListarCiudadesCombo()
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                string query = "SELECT id_ciudad, nombre_ciudad FROM Ciudad_Atlante ORDER BY nombre_ciudad";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                da.Fill(dt);
            }
            return dt;
        }

        public ECiudad ObtenerCiudadPorId(int id)
        {
            ECiudad obj = null;
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT * FROM Ciudad_Atlante WHERE id_ciudad = @id", con);
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                    obj = new ECiudad
                    {
                        IdCiudad = Convert.ToInt32(dr["id_ciudad"]),
                        NombreCiudad = dr["nombre_ciudad"].ToString(),
                        Region = dr["region"].ToString(),
                        NivelPeligro = dr["nivel_peligro"].ToString()
                    };
            }
            return obj;
        }

        public int InsertarCiudad(ECiudad obj)
        {
            int resultado = 0;
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                string query = @"INSERT INTO Ciudad_Atlante (nombre_ciudad, region, nivel_peligro)
                                 VALUES (@nombre, @region, @peligro)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@nombre", obj.NombreCiudad);
                cmd.Parameters.AddWithValue("@region", obj.Region);
                cmd.Parameters.AddWithValue("@peligro", obj.NivelPeligro);
                con.Open();
                resultado = cmd.ExecuteNonQuery();

                if (resultado > 0)
                    new DAuditoria().Registrar(
                        SesionActual.IdUsuario,
                        "INSERT - Nueva ciudad: " + obj.NombreCiudad + " | Peligro: " + obj.NivelPeligro,
                        "Ciudad_Atlante");
            }
            return resultado;
        }

        public int ActualizarCiudad(ECiudad obj)
        {
            int resultado = 0;
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                string query = @"UPDATE Ciudad_Atlante SET
                                    nombre_ciudad = @nombre,
                                    region        = @region,
                                    nivel_peligro = @peligro
                                 WHERE id_ciudad  = @id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@nombre", obj.NombreCiudad);
                cmd.Parameters.AddWithValue("@region", obj.Region);
                cmd.Parameters.AddWithValue("@peligro", obj.NivelPeligro);
                cmd.Parameters.AddWithValue("@id", obj.IdCiudad);
                con.Open();
                resultado = cmd.ExecuteNonQuery();

                if (resultado > 0)
                    new DAuditoria().Registrar(
                        SesionActual.IdUsuario,
                        "UPDATE - Editó ciudad: " + obj.NombreCiudad + " | ID: " + obj.IdCiudad,
                        "Ciudad_Atlante");
            }
            return resultado;
        }

        // ══════════════════════════════════════════
        // GUARDIANES
        // ══════════════════════════════════════════

        public DataTable ListarGuardianes()
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                string query = @"SELECT g.id_guardian, g.nombre_guardian, g.tipo, g.nivel,
                                        c.nombre_ciudad
                                 FROM Guardian g
                                 INNER JOIN Ciudad_Atlante c ON g.id_ciudad = c.id_ciudad
                                 ORDER BY c.nombre_ciudad, g.nivel DESC";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                da.Fill(dt);
            }
            return dt;
        }

        public DataTable ListarGuardianesXCiudad(int idCiudad)
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                string query = @"SELECT g.id_guardian, g.nombre_guardian, g.tipo, g.nivel,
                                        c.nombre_ciudad
                                 FROM Guardian g
                                 INNER JOIN Ciudad_Atlante c ON g.id_ciudad = c.id_ciudad
                                 WHERE g.id_ciudad = @id ORDER BY g.nivel DESC";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", idCiudad);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            return dt;
        }

        public EGuardian ObtenerGuardianPorId(int id)
        {
            EGuardian obj = null;
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                string query = @"SELECT g.*, c.nombre_ciudad FROM Guardian g
                                 INNER JOIN Ciudad_Atlante c ON g.id_ciudad = c.id_ciudad
                                 WHERE g.id_guardian = @id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                    obj = new EGuardian
                    {
                        IdGuardian = Convert.ToInt32(dr["id_guardian"]),
                        NombreGuardian = dr["nombre_guardian"].ToString(),
                        Tipo = dr["tipo"].ToString(),
                        Nivel = Convert.ToInt32(dr["nivel"]),
                        IdCiudad = Convert.ToInt32(dr["id_ciudad"]),
                        NombreCiudad = dr["nombre_ciudad"].ToString()
                    };
            }
            return obj;
        }

        public int InsertarGuardian(EGuardian obj)
        {
            int resultado = 0;
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                string query = @"INSERT INTO Guardian (nombre_guardian, tipo, nivel, id_ciudad)
                                 VALUES (@nombre, @tipo, @nivel, @id_ciudad)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@nombre", obj.NombreGuardian);
                cmd.Parameters.AddWithValue("@tipo", obj.Tipo);
                cmd.Parameters.AddWithValue("@nivel", obj.Nivel);
                cmd.Parameters.AddWithValue("@id_ciudad", obj.IdCiudad);
                con.Open();
                resultado = cmd.ExecuteNonQuery();

                if (resultado > 0)
                    new DAuditoria().Registrar(
                        SesionActual.IdUsuario,
                        "INSERT - Nuevo guardián: " + obj.NombreGuardian + " | Nivel: " + obj.Nivel,
                        "Guardian");
            }
            return resultado;
        }

        public int ActualizarGuardian(EGuardian obj)
        {
            int resultado = 0;
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                string query = @"UPDATE Guardian SET
                                    nombre_guardian = @nombre,
                                    tipo            = @tipo,
                                    nivel           = @nivel,
                                    id_ciudad       = @id_ciudad
                                 WHERE id_guardian  = @id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@nombre", obj.NombreGuardian);
                cmd.Parameters.AddWithValue("@tipo", obj.Tipo);
                cmd.Parameters.AddWithValue("@nivel", obj.Nivel);
                cmd.Parameters.AddWithValue("@id_ciudad", obj.IdCiudad);
                cmd.Parameters.AddWithValue("@id", obj.IdGuardian);
                con.Open();
                resultado = cmd.ExecuteNonQuery();

                if (resultado > 0)
                    new DAuditoria().Registrar(
                        SesionActual.IdUsuario,
                        "UPDATE - Editó guardián: " + obj.NombreGuardian + " | ID: " + obj.IdGuardian,
                        "Guardian");
            }
            return resultado;
        }

        // ══════════════════════════════════════════
        // EVENTOS
        // ══════════════════════════════════════════

        public DataTable ListarEventos()
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                string query = @"SELECT e.id_evento, e.nombre_evento, e.descripcion,
                                        e.fecha_inicio, e.fecha_fin, c.nombre_ciudad,
                                        CASE 
                                            WHEN GETDATE() < e.fecha_inicio THEN 'Próximo'
                                            WHEN GETDATE() BETWEEN e.fecha_inicio AND e.fecha_fin THEN 'Activo'
                                            ELSE 'Finalizado'
                                        END AS estado_evento
                                 FROM Evento e
                                 INNER JOIN Ciudad_Atlante c ON e.id_ciudad = c.id_ciudad
                                 ORDER BY e.fecha_inicio DESC";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                da.Fill(dt);
            }
            return dt;
        }

        public DataTable ListarEventosActivos()
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                string query = @"SELECT e.id_evento, e.nombre_evento, e.descripcion,
                                        e.fecha_inicio, e.fecha_fin, c.nombre_ciudad,
                                        'Activo' AS estado_evento
                                 FROM Evento e
                                 INNER JOIN Ciudad_Atlante c ON e.id_ciudad = c.id_ciudad
                                 WHERE GETDATE() BETWEEN e.fecha_inicio AND e.fecha_fin
                                 ORDER BY e.fecha_fin ASC";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                da.Fill(dt);
            }
            return dt;
        }

        public EEvento ObtenerEventoPorId(int id)
        {
            EEvento obj = null;
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                string query = @"SELECT e.*, c.nombre_ciudad,
                                    CASE 
                                        WHEN GETDATE() < e.fecha_inicio THEN 'Próximo'
                                        WHEN GETDATE() BETWEEN e.fecha_inicio AND e.fecha_fin THEN 'Activo'
                                        ELSE 'Finalizado'
                                    END AS estado_evento
                                 FROM Evento e
                                 INNER JOIN Ciudad_Atlante c ON e.id_ciudad = c.id_ciudad
                                 WHERE e.id_evento = @id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                    obj = new EEvento
                    {
                        IdEvento = Convert.ToInt32(dr["id_evento"]),
                        NombreEvento = dr["nombre_evento"].ToString(),
                        Descripcion = dr["descripcion"].ToString(),
                        FechaInicio = Convert.ToDateTime(dr["fecha_inicio"]),
                        FechaFin = Convert.ToDateTime(dr["fecha_fin"]),
                        IdCiudad = Convert.ToInt32(dr["id_ciudad"]),
                        NombreCiudad = dr["nombre_ciudad"].ToString(),
                        EstadoEvento = dr["estado_evento"].ToString()
                    };
            }
            return obj;
        }

        public int InsertarEvento(EEvento obj)
        {
            int resultado = 0;
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                string query = @"INSERT INTO Evento (nombre_evento, descripcion, fecha_inicio, fecha_fin, id_ciudad)
                                 VALUES (@nombre, @desc, @inicio, @fin, @id_ciudad)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@nombre", obj.NombreEvento);
                cmd.Parameters.AddWithValue("@desc", obj.Descripcion);
                cmd.Parameters.AddWithValue("@inicio", obj.FechaInicio);
                cmd.Parameters.AddWithValue("@fin", obj.FechaFin);
                cmd.Parameters.AddWithValue("@id_ciudad", obj.IdCiudad);
                con.Open();
                resultado = cmd.ExecuteNonQuery();

                if (resultado > 0)
                    new DAuditoria().Registrar(
                        SesionActual.IdUsuario,
                        "INSERT - Nuevo evento: " + obj.NombreEvento,
                        "Evento");
            }
            return resultado;
        }

        public int ActualizarEvento(EEvento obj)
        {
            int resultado = 0;
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                string query = @"UPDATE Evento SET
                                    nombre_evento = @nombre,
                                    descripcion   = @desc,
                                    fecha_inicio  = @inicio,
                                    fecha_fin     = @fin,
                                    id_ciudad     = @id_ciudad
                                 WHERE id_evento  = @id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@nombre", obj.NombreEvento);
                cmd.Parameters.AddWithValue("@desc", obj.Descripcion);
                cmd.Parameters.AddWithValue("@inicio", obj.FechaInicio);
                cmd.Parameters.AddWithValue("@fin", obj.FechaFin);
                cmd.Parameters.AddWithValue("@id_ciudad", obj.IdCiudad);
                cmd.Parameters.AddWithValue("@id", obj.IdEvento);
                con.Open();
                resultado = cmd.ExecuteNonQuery();

                if (resultado > 0)
                    new DAuditoria().Registrar(
                        SesionActual.IdUsuario,
                        "UPDATE - Editó evento: " + obj.NombreEvento + " | ID: " + obj.IdEvento,
                        "Evento");
            }
            return resultado;
        }
    }
}