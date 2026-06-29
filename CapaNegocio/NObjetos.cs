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
    public class NObjetos
    {
        DObjetos objDatos = new DObjetos();

        // ── CRISTALES ──────────────────────────────
        public DataTable ListarCristales() => objDatos.ListarCristales();
        public DataTable ListarCristalesCombo() => objDatos.ListarCristalesCombo();
        public DataTable ListarCristalesPorRareza(string rareza) => objDatos.ListarCristalesPorRareza(rareza);
        public ECristal ObtenerCristalPorId(int id) => objDatos.ObtenerCristalPorId(id);

        public int InsertarCristal(ECristal obj)
        {
            if (string.IsNullOrWhiteSpace(obj.NombreCristal))
                throw new Exception("El nombre del cristal no puede estar vacío.");
            if (string.IsNullOrWhiteSpace(obj.Tipo))
                throw new Exception("Debes seleccionar el tipo.");
            if (string.IsNullOrWhiteSpace(obj.Rareza))
                throw new Exception("Debes seleccionar la rareza.");
            if (obj.Poder < 1)
                throw new Exception("El poder debe ser mayor a 0.");
            return objDatos.InsertarCristal(obj);
        }

        public int ActualizarCristal(ECristal obj)
        {
            if (string.IsNullOrWhiteSpace(obj.NombreCristal))
                throw new Exception("El nombre del cristal no puede estar vacío.");
            if (obj.Poder < 1)
                throw new Exception("El poder debe ser mayor a 0.");
            return objDatos.ActualizarCristal(obj);
        }

        // ── ARTEFACTOS ────────────────────────────
        public DataTable ListarArtefactos() => objDatos.ListarArtefactos();
        public DataTable ListarArtefactosPorCristal(int idCristal) => objDatos.ListarArtefactosPorCristal(idCristal);
        public EArtefacto ObtenerArtefactoPorId(int id) => objDatos.ObtenerArtefactoPorId(id);

        public int InsertarArtefacto(EArtefacto obj)
        {
            if (string.IsNullOrWhiteSpace(obj.NombreArtefacto))
                throw new Exception("El nombre del artefacto no puede estar vacío.");
            if (obj.Valor < 0)
                throw new Exception("El valor no puede ser negativo.");
            if (obj.NivelRequerido < 1)
                throw new Exception("El nivel requerido mínimo es 1.");
            return objDatos.InsertarArtefacto(obj);
        }

        public int ActualizarArtefacto(EArtefacto obj)
        {
            if (string.IsNullOrWhiteSpace(obj.NombreArtefacto))
                throw new Exception("El nombre del artefacto no puede estar vacío.");
            if (obj.Valor < 0)
                throw new Exception("El valor no puede ser negativo.");
            if (obj.NivelRequerido < 1)
                throw new Exception("El nivel requerido mínimo es 1.");
            return objDatos.ActualizarArtefacto(obj);
        }
    }
}