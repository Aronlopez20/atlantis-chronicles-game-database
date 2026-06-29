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
    public class NMundo
    {
        DMundo objDatos = new DMundo();

        // ── CIUDADES ──────────────────────────────
        public DataTable ListarCiudades() => objDatos.ListarCiudades();
        public DataTable ListarCiudadesCombo() => objDatos.ListarCiudadesCombo();
        public ECiudad ObtenerCiudadPorId(int id) => objDatos.ObtenerCiudadPorId(id);

        public int InsertarCiudad(ECiudad obj)
        {
            if (string.IsNullOrWhiteSpace(obj.NombreCiudad))
                throw new Exception("El nombre de la ciudad no puede estar vacío.");
            if (string.IsNullOrWhiteSpace(obj.NivelPeligro))
                throw new Exception("Debes seleccionar el nivel de peligro.");
            return objDatos.InsertarCiudad(obj);
        }

        public int ActualizarCiudad(ECiudad obj)
        {
            if (string.IsNullOrWhiteSpace(obj.NombreCiudad))
                throw new Exception("El nombre de la ciudad no puede estar vacío.");
            return objDatos.ActualizarCiudad(obj);
        }

        // ── GUARDIANES ────────────────────────────
        public DataTable ListarGuardianes() => objDatos.ListarGuardianes();
        public DataTable ListarGuardianesXCiudad(int idCiudad) => objDatos.ListarGuardianesXCiudad(idCiudad);
        public EGuardian ObtenerGuardianPorId(int id) => objDatos.ObtenerGuardianPorId(id);

        public int InsertarGuardian(EGuardian obj)
        {
            if (string.IsNullOrWhiteSpace(obj.NombreGuardian))
                throw new Exception("El nombre del guardián no puede estar vacío.");
            if (string.IsNullOrWhiteSpace(obj.Tipo))
                throw new Exception("Debes seleccionar el tipo de guardián.");
            if (obj.IdCiudad <= 0)
                throw new Exception("Debes asignar una ciudad al guardián.");
            if (obj.Nivel < 1)
                throw new Exception("El nivel mínimo es 1.");
            return objDatos.InsertarGuardian(obj);
        }

        public int ActualizarGuardian(EGuardian obj)
        {
            if (string.IsNullOrWhiteSpace(obj.NombreGuardian))
                throw new Exception("El nombre del guardián no puede estar vacío.");
            return objDatos.ActualizarGuardian(obj);
        }

        // ── EVENTOS ───────────────────────────────
        public DataTable ListarEventos() => objDatos.ListarEventos();
        public DataTable ListarEventosActivos() => objDatos.ListarEventosActivos();
        public EEvento ObtenerEventoPorId(int id) => objDatos.ObtenerEventoPorId(id);

        public int InsertarEvento(EEvento obj)
        {
            if (string.IsNullOrWhiteSpace(obj.NombreEvento))
                throw new Exception("El nombre del evento no puede estar vacío.");
            if (obj.IdCiudad <= 0)
                throw new Exception("Debes asignar una ciudad al evento.");
            if (obj.FechaFin <= obj.FechaInicio)
                throw new Exception("La fecha de fin debe ser posterior a la fecha de inicio.");
            return objDatos.InsertarEvento(obj);
        }

        public int ActualizarEvento(EEvento obj)
        {
            if (string.IsNullOrWhiteSpace(obj.NombreEvento))
                throw new Exception("El nombre del evento no puede estar vacío.");
            if (obj.FechaFin <= obj.FechaInicio)
                throw new Exception("La fecha de fin debe ser posterior a la fecha de inicio.");
            return objDatos.ActualizarEvento(obj);
        }
    }
}