namespace CapaEntidades
{
    public class EInventario
    {
        public int IdInventario { get; set; }
        public int IdJugador { get; set; }
        public int IdArtefacto { get; set; }
        public int Cantidad { get; set; }

        // Para mostrar en grid
        public string NombrePersonaje { get; set; }
        public string NombreArtefacto { get; set; }
        public string TipoArtefacto { get; set; }
        public int NivelRequerido { get; set; }
        public int Valor { get; set; }
        public string NombreCristal { get; set; }
    }
}