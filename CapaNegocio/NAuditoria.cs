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
    public class NAuditoria
    {
        DAuditoria objDatos = new DAuditoria();

        // Método central — todos los módulos llaman este
        public void Registrar(int? idUsuario, string accion, string tabla)
        {
            objDatos.Registrar(idUsuario, accion, tabla);
        }

        public DataTable ListarTodo() => objDatos.ListarTodo();
        public DataTable FiltrarPorTabla(string tabla) => objDatos.FiltrarPorTabla(tabla);
        public DataTable FiltrarPorAccion(string accion) => objDatos.FiltrarPorAccion(accion);
        public DataTable FiltrarPorUsuario(int idUsuario) => objDatos.FiltrarPorUsuario(idUsuario);
        public DataTable ResumenPorTabla() => objDatos.ResumenPorTabla();
        public DataTable ListarUsuariosCombo() => objDatos.ListarUsuariosCombo();

        public DataTable FiltrarPorFecha(DateTime desde, DateTime hasta)
        {
            if (desde > hasta)
                throw new Exception("La fecha de inicio no puede ser mayor a la fecha fin.");
            return objDatos.FiltrarPorFecha(desde, hasta);
        }
    }
}