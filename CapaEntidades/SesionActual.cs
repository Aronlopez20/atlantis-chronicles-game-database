using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

/*namespace CapaEntidades
{
    public static class SesionActual
    {
        public static int IdUsuario { get; set; }
        public static string Username { get; set; }

        public static void Iniciar(int idUsuario, string username)
        {
            IdUsuario = idUsuario;
            Username = username;
        }

        public static void Cerrar()
        {
            IdUsuario = 0;
            Username = string.Empty;
        }
    }
}
*/

// Nuevo estructura para los dashboards
namespace CapaEntidades
{
    public static class SesionActual
    {
        public static int IdUsuario { get; set; }
        public static string Username { get; set; }

        public static void Iniciar(int idUsuario, string username)
        {
            IdUsuario = idUsuario;
            Username = username;
        }

        public static void Cerrar()
        {
            IdUsuario = 0;
            Username = string.Empty;
        }
    }
}
