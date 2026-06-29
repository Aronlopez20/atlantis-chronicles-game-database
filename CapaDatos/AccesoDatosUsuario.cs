using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatos
{
    public class AccesoDatosUsuario
    {
        //Objeto para obtener la conexión
        private CD_Conexion conexion = new CD_Conexion();

        //Método para validar el login
        public DataTable ObtenerUsuarioParaLogin(string usuario, string clave)
        {
            //Tabla donde se guardará el resultado
            DataTable tabla = new DataTable();

            using (SqlConnection cn = conexion.ObtenerConexion())
            {
                string sql = @"SELECT id_usuario,
                                      username
                               FROM Usuario
                               WHERE username = @usuario
                               AND password_hash = @clave
                               AND estado = 'Activo'";

                SqlCommand cmd = new SqlCommand(sql, cn);

                cmd.Parameters.AddWithValue("@usuario", usuario);
                cmd.Parameters.AddWithValue("@clave", clave);

                SqlDataAdapter da = new SqlDataAdapter(cmd);

                da.Fill(tabla);
            }

            return tabla;
        }
    }
}