using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidades
{
    // =============================================
    // ENTIDAD: Vehículo
    // =============================================
    public class Vehiculo
    {
        public int IdVehiculo { get; set; }
        public string Placa { get; set; }
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public int? Anio { get; set; }
        public string Color { get; set; }

        // Clasificación
        public string TipoVehiculo { get; set; }

        // Capacidades
        public decimal CapacidadCargaKg { get; set; }
        public decimal? CapacidadVolumenM3 { get; set; }
        public int? NumeroEjes { get; set; }

        // Documentación
        public string NumeroTarjetaPropiedad { get; set; }
        public DateTime? FechaVencimientoSOAT { get; set; }
        public DateTime? FechaVencimientoRevisionTecnica { get; set; }

        // Estado
        public string Estado { get; set; }
        public decimal? KilometrajeActual { get; set; }
        public DateTime FechaRegistro { get; set; }

        // Propiedades calculadas
        public string DescripcionCompleta => $"{Marca} {Modelo} - {Placa}";
        public bool DocumentosVigentes =>
            FechaVencimientoSOAT.HasValue && FechaVencimientoSOAT.Value > DateTime.Now &&
            FechaVencimientoRevisionTecnica.HasValue && FechaVencimientoRevisionTecnica.Value > DateTime.Now;

        public Vehiculo()
        {
            Estado = "Disponible";
            FechaRegistro = DateTime.Now;
        }
    }

   
}
