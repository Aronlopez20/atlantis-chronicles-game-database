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
    public class NInventario
    {
        DInventario objDatos = new DInventario();

        public DataTable ListarJugadoresCombo() => objDatos.ListarJugadoresCombo();
        public DataTable ListarArtefactosCombo() => objDatos.ListarArtefactosCombo();
        public DataTable ListarInventario() => objDatos.ListarInventario();
        public DataTable ListarPorJugador(int id) => objDatos.ListarPorJugador(id);

        public int AgregarObjeto(int idJugador, int idArtefacto, int cantidad)
        {
            if (idJugador <= 0)
                throw new Exception("Debes seleccionar un jugador.");
            if (idArtefacto <= 0)
                throw new Exception("Debes seleccionar un artefacto.");
            if (cantidad <= 0)
                throw new Exception("La cantidad debe ser mayor a 0.");
            if (cantidad > 99)
                throw new Exception("No puedes agregar más de 99 unidades a la vez.");

            return objDatos.AgregarObjeto(idJugador, idArtefacto, cantidad);
        }

        public int QuitarObjeto(int idJugador, int idArtefacto, int cantidad)
        {
            if (idJugador <= 0)
                throw new Exception("Debes seleccionar un jugador.");
            if (idArtefacto <= 0)
                throw new Exception("Debes seleccionar un artefacto.");
            if (cantidad <= 0)
                throw new Exception("La cantidad debe ser mayor a 0.");

            int cantidadActual = objDatos.ObtenerCantidad(idJugador, idArtefacto);
            if (cantidadActual == 0)
                throw new Exception("El jugador no tiene ese artefacto en su inventario.");

            return objDatos.QuitarObjeto(idJugador, idArtefacto, cantidad);
        }

        public int VaciarInventario(int idJugador)
        {
            if (idJugador <= 0)
                throw new Exception("Debes seleccionar un jugador.");
            return objDatos.VaciarInventario(idJugador);
        }

        public int ObtenerCantidadActual(int idJugador, int idArtefacto)
        {
            return objDatos.ObtenerCantidad(idJugador, idArtefacto);
        }
    }
}