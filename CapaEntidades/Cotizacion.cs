using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidades
{
    // =============================================
    // ENTIDAD: Cotización
    // =============================================
    public class Cotizacion
    {
        public int IdCotizacion { get; set; }
        public int IdPedido { get; set; }
        public string NumeroCotizacion { get; set; }

        // Cálculos
        public decimal DistanciaKm { get; set; }
        public decimal TiempoEstimadoHoras { get; set; }

        // Costos
        public decimal CostoTransporte { get; set; }
        public decimal CostoPeaje { get; set; }
        public decimal CostoCombustible { get; set; }
        public decimal CostoSeguro { get; set; }
        public decimal CostoAdicional { get; set; }
        public decimal DescuentoAplicado { get; set; }
        public decimal MontoTotal { get; set; }

        // Estado
        public string EstadoCotizacion { get; set; }
        public DateTime? FechaEnvio { get; set; }
        public DateTime? FechaRespuesta { get; set; }
        public string MotivoRechazo { get; set; }

        // Validez
        public DateTime? FechaValidezDesde { get; set; }
        public DateTime? FechaValidezHasta { get; set; }

        // Auditoría
        public DateTime FechaCreacion { get; set; }
        public string UsuarioCreacion { get; set; }

        // Propiedades adicionales
        public string NumeroPedido { get; set; }

        public Cotizacion()
        {
            FechaCreacion = DateTime.Now;
            EstadoCotizacion = "Pendiente";
            DescuentoAplicado = 0;
            CostoAdicional = 0;
        }

        public void CalcularTotal()
        {
            MontoTotal = CostoTransporte + CostoPeaje + CostoCombustible +
                        CostoSeguro + CostoAdicional - DescuentoAplicado;
        }
    }
}
