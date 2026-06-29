namespace CapaEntidades
{
    public class EGuardian
    {
        public int IdGuardian { get; set; }
        public string NombreGuardian { get; set; }
        public string Tipo { get; set; }
        public int Nivel { get; set; }
        public int IdCiudad { get; set; }

        // Para mostrar en grid
        public string NombreCiudad { get; set; }
    }
}