using System;

namespace CapaEntidades
{
    public class EJugador
    {
        public int IdJugador { get; set; }
        public int IdUsuario { get; set; }
        public string NombrePersonaje { get; set; }
        public int Nivel { get; set; }
        public int Experiencia { get; set; }
        public string Clase { get; set; }
        public int Salud { get; set; }
        public int Energia { get; set; }
        public DateTime FechaCreacion { get; set; }

        // Para mostrar en el grid el username del usuario
        public string Username { get; set; }
    }
}