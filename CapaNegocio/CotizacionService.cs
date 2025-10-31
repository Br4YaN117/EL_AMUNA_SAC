using CapaDatos;
using CapaEntidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaNegocio
{

    // =============================================
    // SERVICIO: Cotizaciones
    // =============================================
    public class CotizacionService
    {
        private CotizacionDAO cotizacionDAO = new CotizacionDAO();
        private PedidoDAO pedidoDAO = new PedidoDAO();
        private RutaDAO rutaDAO = new RutaDAO();

        public RespuestaOperacion CalcularCotizacion(int idPedido, string tipoVehiculo)
        {
            try
            {
                // Obtener pedido
                var pedido = pedidoDAO.ObtenerPorId(idPedido);
                if (pedido == null)
                    return RespuestaOperacion.CrearError("Pedido no encontrado");

                if (pedido.Estado != "Validado" && pedido.Estado != "Pendiente")
                    return RespuestaOperacion.CrearError("El pedido debe estar validado para cotizar");

                // Calcular distancia y tiempo (aquí podrías integrar API de Google Maps)
                decimal distanciaKm = 500; // Por ahora un valor fijo o calculado
                decimal tiempoHoras = 8;

                // Calcular costos
                decimal costoTransporte = CalcularCostoTransporte(tipoVehiculo, distanciaKm, pedido.PesoTotalKg);
                decimal costoPeaje = CalcularCostoPeaje(distanciaKm);
                decimal costoCombustible = CalcularCostoCombustible(distanciaKm, tipoVehiculo);
                decimal costoSeguro = pedido.RequiereSeguro ? CalcularCostoSeguro(pedido.ValorDeclarado ?? 0) : 0;

                // Crear cotización
                Cotizacion cotizacion = new Cotizacion
                {
                    IdPedido = idPedido,
                    DistanciaKm = distanciaKm,
                    TiempoEstimadoHoras = tiempoHoras,
                    CostoTransporte = costoTransporte,
                    CostoPeaje = costoPeaje,
                    CostoCombustible = costoCombustible,
                    CostoSeguro = costoSeguro,
                    UsuarioCreacion = "Sistema"
                };

                cotizacion.CalcularTotal();

                return RespuestaOperacion.CrearExitosa("Cotización calculada", cotizacion);
            }
            catch (Exception ex)
            {
                return RespuestaOperacion.CrearError("Error al calcular cotización", ex);
            }
        }

        public RespuestaOperacion GuardarCotizacion(Cotizacion cotizacion)
        {
            try
            {
                string numeroCotizacion;
                int id = cotizacionDAO.Insertar(cotizacion, out numeroCotizacion);

                if (id > 0)
                {
                    // Actualizar estado del pedido a Cotizado
                    pedidoDAO.ActualizarEstado(cotizacion.IdPedido, "Cotizado");

                    return RespuestaOperacion.CrearExitosa(
                        $"Cotización {numeroCotizacion} guardada correctamente",
                        new { IdCotizacion = id, NumeroCotizacion = numeroCotizacion }
                    );
                }
                else
                {
                    return RespuestaOperacion.CrearError("No se pudo guardar la cotización");
                }
            }
            catch (Exception ex)
            {
                return RespuestaOperacion.CrearError("Error al guardar cotización", ex);
            }
        }

        public RespuestaOperacion AceptarCotizacion(int idCotizacion)
        {
            try
            {
                bool resultado = cotizacionDAO.ActualizarEstado(idCotizacion, "Aceptada");
                if (resultado)
                    return RespuestaOperacion.CrearExitosa("Cotización aceptada");
                else
                    return RespuestaOperacion.CrearError("No se pudo aceptar la cotización");
            }
            catch (Exception ex)
            {
                return RespuestaOperacion.CrearError("Error al aceptar cotización", ex);
            }
        }

        public RespuestaOperacion ObtenerPorPedido(int idPedido)
        {
            try
            {
                var cotizacion = cotizacionDAO.ObtenerPorPedido(idPedido);
                if (cotizacion == null)
                    return RespuestaOperacion.CrearError("No hay cotización para este pedido");

                return RespuestaOperacion.CrearExitosa("Cotización encontrada", cotizacion);
            }
            catch (Exception ex)
            {
                return RespuestaOperacion.CrearError("Error al obtener cotización", ex);
            }
        }

        // Métodos auxiliares de cálculo
        private decimal CalcularCostoTransporte(string tipoVehiculo, decimal distanciaKm, decimal pesoKg)
        {
            // Tarifas base (podrían venir de la BD)
            Dictionary<string, decimal> tarifasPorKm = new Dictionary<string, decimal>
            {
                { "Camión", 3.50m },
                { "Furgoneta", 2.80m },
                { "Tráiler", 5.00m },
                { "Camioneta", 2.00m }
            };

            decimal tarifaBase = 150;
            decimal tarifaKm = tarifasPorKm.ContainsKey(tipoVehiculo) ? tarifasPorKm[tipoVehiculo] : 3.0m;
            decimal costoPorPeso = pesoKg * 0.15m;

            return tarifaBase + (distanciaKm * tarifaKm) + costoPorPeso;
        }

        private decimal CalcularCostoPeaje(decimal distanciaKm)
        {
            // Aproximación: un peaje cada 100 km a S/ 12.50
            int cantidadPeajes = (int)(distanciaKm / 100);
            return cantidadPeajes * 12.50m;
        }

        private decimal CalcularCostoCombustible(decimal distanciaKm, string tipoVehiculo)
        {
            // Consumo promedio y precio por galón
            Dictionary<string, decimal> consumoKmPorGalon = new Dictionary<string, decimal>
            {
                { "Camión", 8m },
                { "Furgoneta", 12m },
                { "Tráiler", 6m },
                { "Camioneta", 15m }
            };

            decimal precioGalon = 15.00m; // Precio promedio del combustible
            decimal consumo = consumoKmPorGalon.ContainsKey(tipoVehiculo) ? consumoKmPorGalon[tipoVehiculo] : 10m;
            decimal galones = distanciaKm / consumo;

            return galones * precioGalon;
        }

        private decimal CalcularCostoSeguro(decimal valorDeclarado)
        {
            // 2% del valor declarado
            return valorDeclarado * 0.02m;
        }
    }
}
