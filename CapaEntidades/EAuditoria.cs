using System;

namespace CapaEntidades
{
    public class EAuditoria
    {
        public int IdAuditoria { get; set; }
        public int? IdUsuario { get; set; }
        public string Accion { get; set; }
        public string TablaAfectada { get; set; }
        public DateTime FechaHora { get; set; }
        public string IpCliente { get; set; }

        // Para mostrar en grid
        public string Username { get; set; }
    }
}