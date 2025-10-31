using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidades
{
    // =============================================
    // ENTIDAD: Ruta
    // =============================================
    public class Ruta
    {
        public int IdRuta { get; set; }
        public string CodigoRuta { get; set; }
        public string NombreRuta { get; set; }

        // Puntos
        public string CiudadOrigen { get; set; }
        public string CiudadDestino { get; set; }

        // Métricas
        public decimal DistanciaTotal { get; set; }
        public decimal TiempoEstimado { get; set; }
        public int? NumeroPeajes { get; set; }
        public decimal? CostoPeajesTotal { get; set; }

        // Clasificación
        public string TipoRuta { get; set; }
        public string DificultadRuta { get; set; }

        public bool Estado { get; set; }
        public DateTime FechaCreacion { get; set; }

        public Ruta()
        {
            Estado = true;
            FechaCreacion = DateTime.Now;
        }
    }

}
