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
    public class NExpedicion
    {
        DExpedicion objDatos = new DExpedicion();

        public DataTable ListarExpediciones() => objDatos.ListarExpediciones();
        public DataTable ListarExpedicionesCombo() => objDatos.ListarExpedicionesCombo();
        public DataTable ListarJugadoresCombo() => objDatos.ListarJugadoresCombo();
        public DataTable ListarInscripciones() => objDatos.ListarInscripciones();
        public DataTable ListarPorJugador(int id) => objDatos.ListarPorJugador(id);
        public EExpedicion ObtenerPorId(int id) => objDatos.ObtenerExpedicionPorId(id);

        public int InsertarExpedicion(EExpedicion obj)
        {
            if (string.IsNullOrWhiteSpace(obj.NombreExpedicion))
                throw new Exception("El nombre de la expedición no puede estar vacío.");
            if (string.IsNullOrWhiteSpace(obj.Dificultad))
                throw new Exception("Debes seleccionar la dificultad.");
            if (obj.IdCiudad <= 0)
                throw new Exception("Debes asignar una ciudad.");
            if (obj.RecompensaExp < 0)
                throw new Exception("La recompensa no puede ser negativa.");
            return objDatos.InsertarExpedicion(obj);
        }

        public int Inscribir(EJugadorExpedicion obj)
        {
            if (obj.IdJugador <= 0)
                throw new Exception("Debes seleccionar un jugador.");
            if (obj.IdExpedicion <= 0)
                throw new Exception("Debes seleccionar una expedición.");
            if (objDatos.YaInscrito(obj.IdJugador, obj.IdExpedicion))
                throw new Exception("Este jugador ya está inscrito en esta expedición.");
            return objDatos.Inscribir(obj);
        }

        public int RegistrarInicio(int idJugador, int idExpedicion)
        {
            if (!objDatos.YaInscrito(idJugador, idExpedicion))
                throw new Exception("El jugador no está inscrito en esta expedición.");
            int r = objDatos.RegistrarInicio(idJugador, idExpedicion);
            if (r == 0)
                throw new Exception("La expedición ya fue iniciada o no existe.");
            return r;
        }

        public int RegistrarFin(int idJugador, int idExpedicion, string resultado)
        {
            if (string.IsNullOrWhiteSpace(resultado))
                throw new Exception("Debes seleccionar el resultado.");
            int r = objDatos.RegistrarFin(idJugador, idExpedicion, resultado);
            if (r == 0)
                throw new Exception("No se puede finalizar: la expedición no fue iniciada o ya terminó.");
            return r;
        }
    }
}