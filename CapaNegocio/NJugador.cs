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
    public class NJugador
    {
        DJugador objDatos = new DJugador();

        public int Insertar(EJugador obj)
        {
            if (string.IsNullOrWhiteSpace(obj.NombrePersonaje))
                throw new Exception("El nombre del personaje no puede estar vacío.");
            if (string.IsNullOrWhiteSpace(obj.Clase))
                throw new Exception("Debes seleccionar una clase.");
            if (obj.IdUsuario <= 0)
                throw new Exception("Debes asignar un usuario al personaje.");
            if (obj.Nivel < 1)
                throw new Exception("El nivel mínimo es 1.");
            if (obj.Salud < 1 || obj.Energia < 1)
                throw new Exception("Salud y energía deben ser mayores a 0.");

            return objDatos.Insertar(obj);
        }

        public int Actualizar(EJugador obj)
        {
            if (string.IsNullOrWhiteSpace(obj.NombrePersonaje))
                throw new Exception("El nombre del personaje no puede estar vacío.");
            if (string.IsNullOrWhiteSpace(obj.Clase))
                throw new Exception("Debes seleccionar una clase.");
            if (obj.Nivel < 1)
                throw new Exception("El nivel mínimo es 1.");

            return objDatos.Actualizar(obj);
        }

        public DataTable Listar()
        {
            return objDatos.Listar();
        }

        public EJugador ObtenerPorId(int id)
        {
            return objDatos.ObtenerPorId(id);
        }

        public DataTable ListarUsuarios()
        {
            return objDatos.ListarUsuarios();
        }
    }
}