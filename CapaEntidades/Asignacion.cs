using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidades
{
    // =============================================
    // ENTIDAD: Asignación
    // =============================================
    public class Asignacion
    {
        public int IdAsignacion { get; set; }
        public int IdPedido { get; set; }
        public int IdTransportista { get; set; }
        public int IdVehiculo { get; set; }
        public int? IdRutaPedido { get; set; }

        // Fechas programadas
        public DateTime FechaAsignacion { get; set; }
        public DateTime? FechaSalidaProgramada { get; set; }
        public DateTime? FechaLlegadaEstimada { get; set; }

        // Estado
        public string EstadoAsignacion { get; set; }
        public DateTime? FechaAceptacion { get; set; }
        public DateTime? FechaRechazo { get; set; }
        public string MotivoRechazo { get; set; }

        // Datos reales
        public DateTime? FechaSalidaReal { get; set; }
        public DateTime? FechaLlegadaReal { get; set; }
        public decimal? KmInicial { get; set; }
        public decimal? KmFinal { get; set; }

        // Auditoría
        public string UsuarioAsignacion { get; set; }
        public string Observaciones { get; set; }

        // Propiedades adicionales (no mapeadas)
        public string NumeroPedido { get; set; }
        public string NombreTransportista { get; set; }
        public string PlacaVehiculo { get; set; }

        public Asignacion()
        {
            FechaAsignacion = DateTime.Now;
            EstadoAsignacion = "Asignado";
        }

        public decimal? CalcularKilometrosRecorridos()
        {
            if (KmFinal.HasValue && KmInicial.HasValue)
                return KmFinal.Value - KmInicial.Value;
            return null;
        }
    }
}
