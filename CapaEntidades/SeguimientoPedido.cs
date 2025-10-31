using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidades
{
    // =============================================
    // ENTIDAD: Seguimiento
    // =============================================
    public class SeguimientoPedido
    {
        public int IdSeguimiento { get; set; }
        public int IdPedido { get; set; }
        public int? IdAsignacion { get; set; }

        public string EstadoActual { get; set; }
        public string UbicacionActual { get; set; }
        public decimal? Latitud { get; set; }
        public decimal? Longitud { get; set; }

        public DateTime FechaHoraRegistro { get; set; }
        public string Observaciones { get; set; }
        public string RegistradoPor { get; set; }

        // Propiedades adicionales
        public string NumeroPedido { get; set; }

        public SeguimientoPedido()
        {
            FechaHoraRegistro = DateTime.Now;
        }
    }
}
