using System;

namespace CapaEntidades
{
    public class EJugadorExpedicion
    {
        public int IdJugador { get; set; }
        public int IdExpedicion { get; set; }
        public DateTime? FechaInicio { get; set; }
        public DateTime? FechaFin { get; set; }
        public string Resultado { get; set; }

        // Para mostrar en grid
        public string NombrePersonaje { get; set; }
        public string NombreExpedicion { get; set; }
        public string NombreCiudad { get; set; }
        public string Dificultad { get; set; }
    }
}