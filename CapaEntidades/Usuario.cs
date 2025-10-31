using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidades
{

    // =============================================
    // ENTIDAD: Usuario
    // =============================================
    public class Usuario
    {
        public int IdUsuario { get; set; }
        public string NombreUsuario { get; set; }
        public string Contrasenia { get; set; }
        public string NombresCompletos { get; set; }
        public string Email { get; set; }
        public string Rol { get; set; }
        public bool Estado { get; set; }
        public DateTime FechaCreacion { get; set; }
        public DateTime? UltimoAcceso { get; set; }

        public Usuario()
        {
            Estado = true;
            FechaCreacion = DateTime.Now;
            Rol = "Operador";
        }
    }
}
