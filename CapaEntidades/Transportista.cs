using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidades
{
    // =============================================
    // ENTIDAD: Transportista
    // =============================================
    public class Transportista
    {
        public int IdTransportista { get; set; }
        public string Codigo { get; set; }
        public string Nombres { get; set; }
        public string Apellidos { get; set; }
        public string DNI { get; set; }

        // Licencia
        public string NumeroLicencia { get; set; }
        public string CategoriaLicencia { get; set; }
        public DateTime? FechaVencimientoLicencia { get; set; }

        // Contacto
        public string Telefono { get; set; }
        public string TelefonoEmergencia { get; set; }
        public string Email { get; set; }
        public string Direccion { get; set; }

        // Experiencia
        public int? AniosExperiencia { get; set; }
        public decimal? Calificacion { get; set; }

        // Estado
        public string TipoContrato { get; set; }
        public string Estado { get; set; }
        public DateTime? FechaIngreso { get; set; }
        public DateTime FechaRegistro { get; set; }

        // Propiedades calculadas
        public string NombreCompleto => $"{Nombres} {Apellidos}";
        public bool LicenciaVigente => FechaVencimientoLicencia.HasValue &&
                                       FechaVencimientoLicencia.Value > DateTime.Now;

        public Transportista()
        {
            Estado = "Disponible";
            FechaRegistro = DateTime.Now;
            Calificacion = 0;
        }
    }
}
