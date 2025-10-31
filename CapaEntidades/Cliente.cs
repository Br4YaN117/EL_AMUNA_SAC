// =============================================
// CAPA ENTIDADES - EL AMUNA SAC
// Clases POCO (Plain Old CLR Objects)
// =============================================

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace CapaEntidades
{
    // =============================================
    // ENTIDAD: Cliente
    // =============================================
    public class Cliente
    {
        public int IdCliente { get; set; }
        public string NombreEmpresa { get; set; }
        public string RUC { get; set; }
        public string Direccion { get; set; }
        public string Distrito { get; set; }
        public string Provincia { get; set; }
        public string Departamento { get; set; }
        public string Telefono { get; set; }
        public string Email { get; set; }
        public string TipoCliente { get; set; } // Frecuente, Ocasional, VIP
        public bool Estado { get; set; }
        public DateTime FechaRegistro { get; set; }
        public string UsuarioRegistro { get; set; }

        // Constructor
        public Cliente()
        {
            Estado = true;
            FechaRegistro = DateTime.Now;
        }
    }

}