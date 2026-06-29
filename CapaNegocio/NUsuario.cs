using CapaDatos;
using CapaEntidades;
using System;
using System.Collections.Generic;
using System.Data;

namespace CapaNegocio
{
    public class NUsuario
    {
        DUsuario objDatos = new DUsuario();

        public int Insertar(EUsuario obj)
        {
            // Validaciones de negocio
            if (string.IsNullOrWhiteSpace(obj.Username))
                throw new Exception("El username no puede estar vacío.");
            if (string.IsNullOrWhiteSpace(obj.Correo))
                throw new Exception("El correo no puede estar vacío.");
            if (string.IsNullOrWhiteSpace(obj.PasswordHash))
                throw new Exception("La contraseña no puede estar vacía.");

            // Hash de la contraseña antes de guardar
            obj.PasswordHash = HashPassword(obj.PasswordHash);
            obj.Estado = "Activo";

            return objDatos.Insertar(obj);
        }

        public int Actualizar(EUsuario obj)
        {
            if (string.IsNullOrWhiteSpace(obj.Username))
                throw new Exception("El username no puede estar vacío.");
            if (string.IsNullOrWhiteSpace(obj.Correo))
                throw new Exception("El correo no puede estar vacío.");

            return objDatos.Actualizar(obj);
        }

        public int Activar(int idUsuario)
        {
            return objDatos.CambiarEstado(idUsuario, "Activo");
        }

        public int Desactivar(int idUsuario)
        {
            return objDatos.CambiarEstado(idUsuario, "Inactivo");
        }

        public DataTable Listar()
        {
            return objDatos.Listar();
        }

        public EUsuario ObtenerPorId(int id)
        {
            return objDatos.ObtenerPorId(id);
        }

        // Hash simple con SHA256 (puedes usar BCrypt si quieres)
        private string HashPassword(string password)
        {
            using (var sha256 = System.Security.Cryptography.SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password));
                var sb = new System.Text.StringBuilder();
                foreach (byte b in bytes)
                    sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }
    }
}