using CapaDatos;
using CapaEntidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaNegocio
{

    // =============================================
    // SERVICIO: Autenticación
    // =============================================
    public class AutenticacionService
    {
        private UsuarioDAO usuarioDAO = new UsuarioDAO();

        public RespuestaOperacion IniciarSesion(string nombreUsuario, string contrasenia)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(nombreUsuario))
                    return RespuestaOperacion.CrearError("Debe ingresar el nombre de usuario");

                if (string.IsNullOrWhiteSpace(contrasenia))
                    return RespuestaOperacion.CrearError("Debe ingresar la contraseña");

                var usuario = usuarioDAO.Autenticar(nombreUsuario, contrasenia);

                if (usuario == null)
                    return RespuestaOperacion.CrearError("Usuario o contraseña incorrectos");

                return RespuestaOperacion.CrearExitosa("Inicio de sesión exitoso", usuario);
            }
            catch (Exception ex)
            {
                return RespuestaOperacion.CrearError("Error al iniciar sesión", ex);
            }
        }
    }
}
