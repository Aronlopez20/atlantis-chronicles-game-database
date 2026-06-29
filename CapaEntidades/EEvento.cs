using System;

namespace CapaEntidades
{
    public class EEvento
    {
        public int IdEvento { get; set; }
        public string NombreEvento { get; set; }
        public string Descripcion { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public int IdCiudad { get; set; }

        // Para mostrar en grid
        public string NombreCiudad { get; set; }
        public string EstadoEvento { get; set; } // Activo / Finalizado / Próximo
    }
}