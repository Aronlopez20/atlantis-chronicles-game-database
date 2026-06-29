using CapaDatos;
using CapaEntidades;
using System;
using System.Data;
/*
namespace CapaNegocio
{
    public class ServicioAutenticacionUsuario
    {
        private AccesoDatosUsuario datos;
        public ServicioAutenticacionUsuario()
        {

            datos = new AccesoDatosUsuario();
        }

        public bool IniciarSesion(string usuario, string clave)
        {
            DataTable tabla = datos.ObtenerUsuarioParaLogin(usuario, clave);

            return tabla.Rows.Count > 0;
        }
    }
}
*/

namespace CapaNegocio
{
    public class ServicioAutenticacionUsuario
    {
        private AccesoDatosUsuario datos;

        public ServicioAutenticacionUsuario()
        {
            datos = new AccesoDatosUsuario();
        }

        public bool IniciarSesion(string usuario, string clave)
        {
            DataTable tabla = datos.ObtenerUsuarioParaLogin(usuario, clave);

            if (tabla.Rows.Count > 0)
            {
                SesionActual.Iniciar(
                    Convert.ToInt32(tabla.Rows[0]["id_usuario"]),
                    tabla.Rows[0]["username"].ToString()
                );
                return true;
            }
            return false;
        }
    }
}