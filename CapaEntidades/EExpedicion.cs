namespace CapaEntidades
{
    public class EExpedicion
    {
        public int IdExpedicion { get; set; }
        public string NombreExpedicion { get; set; }
        public string Descripcion { get; set; }
        public string Dificultad { get; set; }
        public int RecompensaExp { get; set; }
        public int IdCiudad { get; set; }

        // Para mostrar en grid
        public string NombreCiudad { get; set; }
    }
}