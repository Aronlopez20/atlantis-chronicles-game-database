using System;

namespace CapaEntidades
{
    public class EJugadorMision
    {
        public int IdJugador { get; set; }
        public int IdMision { get; set; }
        public DateTime? FechaCompletada { get; set; }
        public string Estado { get; set; }

        // Para mostrar en grid
        public string NombrePersonaje { get; set; }
        public string NombreMision { get; set; }
        public string Recompensa { get; set; }
        public string Dificultad { get; set; }
    }
}