using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidades
{
    // =============================================
    // ENTIDAD: Pedido
    // =============================================
    public class Pedido
    {
        public int IdPedido { get; set; }
        public string NumeroPedido { get; set; }
        public int IdCliente { get; set; }
        public DateTime FechaPedido { get; set; }
        public DateTime? FechaRequerida { get; set; }

        // Origen
        public string DireccionOrigen { get; set; }
        public string ReferenciaOrigen { get; set; }
        public string ContactoOrigen { get; set; }
        public string TelefonoOrigen { get; set; }

        // Destino
        public string DireccionDestino { get; set; }
        public string ReferenciaDestino { get; set; }
        public string ContactoDestino { get; set; }
        public string TelefonoDestino { get; set; }

        // Carga
        public string TipoMercancia { get; set; }
        public decimal PesoTotalKg { get; set; }
        public decimal? VolumenM3 { get; set; }
        public int? CantidadBultos { get; set; }
        public bool RequiereSeguro { get; set; }
        public decimal? ValorDeclarado { get; set; }

        // Control
        public string Estado { get; set; } // Pendiente, Validado, Rechazado, etc.
        public string Prioridad { get; set; } // Baja, Media, Alta, Urgente
        public string Observaciones { get; set; }
        public string MotivoRechazo { get; set; }

        // Auditoría
        public DateTime FechaCreacion { get; set; }
        public string UsuarioCreacion { get; set; }
        public DateTime? FechaModificacion { get; set; }
        public string UsuarioModificacion { get; set; }

        // Propiedades adicionales (no mapeadas a BD)
        public string NombreCliente { get; set; } // Para mostrar en grids

        public Pedido()
        {
            FechaPedido = DateTime.Now;
            FechaCreacion = DateTime.Now;
            Estado = "Pendiente";
            Prioridad = "Media";
            RequiereSeguro = false;
        }
    }   
}

