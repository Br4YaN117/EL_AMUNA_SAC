using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidades
{

    // =============================================
    // ENTIDAD: Comprobante de Venta
    // =============================================
    public class ComprobanteVenta
    {
        public int IdComprobante { get; set; }
        public int IdPedido { get; set; }
        public int? IdCotizacion { get; set; }

        public string TipoComprobante { get; set; }
        public string Serie { get; set; }
        public string Numero { get; set; }
        public string NumeroCompleto => $"{Serie}-{Numero}";

        public DateTime FechaEmision { get; set; }
        public DateTime? FechaVencimiento { get; set; }

        public decimal Subtotal { get; set; }
        public decimal IGV { get; set; }
        public decimal MontoTotal { get; set; }

        public string EstadoComprobante { get; set; }
        public string EstadoPago { get; set; }

        public DateTime FechaCreacion { get; set; }
        public string UsuarioCreacion { get; set; }

        public ComprobanteVenta()
        {
            FechaEmision = DateTime.Now;
            FechaCreacion = DateTime.Now;
            EstadoComprobante = "Emitido";
            EstadoPago = "Pendiente";
        }
    }
}
