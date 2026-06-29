using CapaDatos;
using CapaEntidades;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaNegocio
{
    public class NMision
    {
        DMision objDatos = new DMision();

        public DataTable ListarMisiones() => objDatos.ListarMisiones();
        public DataTable ListarMisionesCombo() => objDatos.ListarMisionesCombo();
        public DataTable ListarJugadoresCombo() => objDatos.ListarJugadoresCombo();
        public DataTable ListarAsignaciones() => objDatos.ListarAsignaciones();
        public DataTable ListarPorJugador(int id) => objDatos.ListarPorJugador(id);
        public EMision ObtenerPorId(int id) => objDatos.ObtenerMisionPorId(id);

        public DataTable ListarPorEstado(string estado)
        {
            if (string.IsNullOrWhiteSpace(estado))
                throw new Exception("Debes seleccionar un estado.");
            return objDatos.ListarPorEstado(estado);
        }

        public int InsertarMision(EMision obj)
        {
            if (string.IsNullOrWhiteSpace(obj.NombreMision))
                throw new Exception("El nombre de la misión no puede estar vacío.");
            if (string.IsNullOrWhiteSpace(obj.Dificultad))
                throw new Exception("Debes seleccionar la dificultad.");
            if (string.IsNullOrWhiteSpace(obj.Recompensa))
                throw new Exception("La recompensa no puede estar vacía.");
            return objDatos.InsertarMision(obj);
        }

        public int ActualizarMision(EMision obj)
        {
            if (string.IsNullOrWhiteSpace(obj.NombreMision))
                throw new Exception("El nombre de la misión no puede estar vacío.");
            if (string.IsNullOrWhiteSpace(obj.Recompensa))
                throw new Exception("La recompensa no puede estar vacía.");
            return objDatos.ActualizarMision(obj);
        }

        public int AsignarMision(EJugadorMision obj)
        {
            if (obj.IdJugador <= 0)
                throw new Exception("Debes seleccionar un jugador.");
            if (obj.IdMision <= 0)
                throw new Exception("Debes seleccionar una misión.");
            if (objDatos.YaAsignada(obj.IdJugador, obj.IdMision))
                throw new Exception("Esta misión ya fue asignada a este jugador.");
            return objDatos.AsignarMision(obj);
        }

        public int MarcarEnProgreso(int idJugador, int idMision)
        {
            if (!objDatos.YaAsignada(idJugador, idMision))
                throw new Exception("Esta misión no está asignada al jugador.");
            int r = objDatos.MarcarEnProgreso(idJugador, idMision);
            if (r == 0)
                throw new Exception("La misión ya fue iniciada o completada.");
            return r;
        }

        public int MarcarCompletada(int idJugador, int idMision)
        {
            if (!objDatos.YaAsignada(idJugador, idMision))
                throw new Exception("Esta misión no está asignada al jugador.");
            int r = objDatos.MarcarCompletada(idJugador, idMision);
            if (r == 0)
                throw new Exception("La misión ya fue completada o no está en estado Pendiente.");
            return r;
        }
    }
}