using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidades
{
    // =============================================
    // ENTIDAD: Incidencia
    // =============================================
    public class Incidencia
    {
        public int IdIncidencia { get; set; }
        public int IdAsignacion { get; set; }
        public int? IdSeguimiento { get; set; }

        public string TipoIncidencia { get; set; }
        public string Descripcion { get; set; }
        public string Gravedad { get; set; }
        public string Estado { get; set; }

        public DateTime FechaReporte { get; set; }
        public DateTime? FechaResolucion { get; set; }
        public string Solucion { get; set; }
        public string ReportadoPor { get; set; }

        public Incidencia()
        {
            FechaReporte = DateTime.Now;
            Estado = "Reportada";
        }
    }
}
