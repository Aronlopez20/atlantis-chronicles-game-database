namespace CapaEntidades
{
    public class EArtefacto
    {
        public int IdArtefacto { get; set; }
        public string NombreArtefacto { get; set; }
        public string Descripcion { get; set; }
        public int Valor { get; set; }
        public int NivelRequerido { get; set; }
        public int? IdCristal { get; set; }

        // Para mostrar en grid
        public string NombreCristal { get; set; }
        public string RarezaCristal { get; set; }
        public int PoderCristal { get; set; }
    }
}