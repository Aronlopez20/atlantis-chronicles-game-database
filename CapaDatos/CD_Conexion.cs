// Importa las clases necesarias para trabajar con SQL Server.
// SqlConnection pertenece a este espacio de nombres.
using System.Data.SqlClient;

// Define el espacio de nombres (namespace) de la capa de datos.
// Sirve para organizar las clases del proyecto.
namespace CapaDatos
{
    // Clase encargada de administrar la conexión con la base de datos.
    public class CD_Conexion
    {
        // Variable privada que almacena la cadena de conexión.
        // readonly significa que solo puede asignarse una vez.
        // private indica que solo puede ser utilizada dentro de esta clase.
        private readonly string _cadena =
            // Server=localhost       -> El servidor SQL está en la misma computadora.
            // Database=AtlantisChronicles -> Nombre de la base de datos.
            // Trusted_Connection=True -> Utiliza las credenciales de Windows para conectarse.
            @"Server=localhost;Database=AtlantisChronicles;Trusted_Connection=True;";

        // Método público que devuelve un objeto SqlConnection.
        // Otros componentes del sistema podrán llamar a este método para obtener una conexión.
        public SqlConnection ObtenerConexion()
        {
            // Crea un nuevo objeto SqlConnection usando la cadena de conexión almacenada en _cadena.
            // En este punto la conexión aún NO está abierta, solo se crea el objeto.
            return new SqlConnection(_cadena);
        }
    }
}