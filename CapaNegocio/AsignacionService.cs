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
    // SERVICIO: Asignaciones
    // =============================================
    public class AsignacionService
    {
        private AsignacionDAO asignacionDAO = new AsignacionDAO();
        private TransportistaDAO transportistaDAO = new TransportistaDAO();
        private VehiculoDAO vehiculoDAO = new VehiculoDAO();
        private PedidoDAO pedidoDAO = new PedidoDAO();

        public RespuestaOperacion CrearAsignacion(Asignacion asignacion)
        {
            try
            {
                // Validaciones
                var validacion = ValidarAsignacion(asignacion);
                if (!validacion.Exito)
                    return validacion;

                // Verificar disponibilidad
                var disponibilidad = VerificarDisponibilidad(
                    asignacion.IdTransportista,
                    asignacion.IdVehiculo,
                    asignacion.FechaSalidaProgramada ?? DateTime.Now,
                    asignacion.FechaLlegadaEstimada ?? DateTime.Now.AddDays(1)
                );

                if (!disponibilidad.Exito)
                    return disponibilidad;

                // Crear asignación
                int id = asignacionDAO.Insertar(asignacion);

                if (id > 0)
                    return RespuestaOperacion.CrearExitosa("Asignación creada correctamente", id);
                else
                    return RespuestaOperacion.CrearError("No se pudo crear la asignación");
            }
            catch (Exception ex)
            {
                return RespuestaOperacion.CrearError("Error al crear asignación", ex);
            }
        }

        public RespuestaOperacion ListarActivas()
        {
            try
            {
                var asignaciones = asignacionDAO.ListarActivas();
                return RespuestaOperacion.CrearExitosa("Asignaciones activas obtenidas", asignaciones);
            }
            catch (Exception ex)
            {
                return RespuestaOperacion.CrearError("Error al listar asignaciones", ex);
            }
        }

        public RespuestaOperacion ObtenerRecursosDisponibles(DateTime fechaInicio, DateTime fechaFin)
        {
            try
            {
                var transportistas = transportistaDAO.ListarDisponibles(fechaInicio, fechaFin);
                var vehiculos = vehiculoDAO.ListarDisponibles(fechaInicio, fechaFin);

                return RespuestaOperacion.CrearExitosa("Recursos disponibles obtenidos", new
                {
                    Transportistas = transportistas,
                    Vehiculos = vehiculos
                });
            }
            catch (Exception ex)
            {
                return RespuestaOperacion.CrearError("Error al obtener recursos disponibles", ex);
            }
        }

        private RespuestaOperacion ValidarAsignacion(Asignacion asignacion)
        {
            if (asignacion.IdPedido <= 0)
                return RespuestaOperacion.CrearError("Debe seleccionar un pedido");

            if (asignacion.IdTransportista <= 0)
                return RespuestaOperacion.CrearError("Debe seleccionar un transportista");

            if (asignacion.IdVehiculo <= 0)
                return RespuestaOperacion.CrearError("Debe seleccionar un vehículo");

            if (!asignacion.FechaSalidaProgramada.HasValue)
                return RespuestaOperacion.CrearError("Debe especificar la fecha de salida");

            if (!asignacion.FechaLlegadaEstimada.HasValue)
                return RespuestaOperacion.CrearError("Debe especificar la fecha de llegada estimada");

            if (asignacion.FechaSalidaProgramada >= asignacion.FechaLlegadaEstimada)
                return RespuestaOperacion.CrearError("La fecha de llegada debe ser posterior a la de salida");

            return RespuestaOperacion.CrearExitosa("Validación correcta");
        }

        private RespuestaOperacion VerificarDisponibilidad(int idTransportista, int idVehiculo,
                                                          DateTime fechaInicio, DateTime fechaFin)
        {
            var transportistas = transportistaDAO.ListarDisponibles(fechaInicio, fechaFin);
            if (!transportistas.Any(t => t.IdTransportista == idTransportista))
                return RespuestaOperacion.CrearError("El transportista no está disponible en esas fechas");

            var vehiculos = vehiculoDAO.ListarDisponibles(fechaInicio, fechaFin);
            if (!vehiculos.Any(v => v.IdVehiculo == idVehiculo))
                return RespuestaOperacion.CrearError("El vehículo no está disponible en esas fechas");

            return RespuestaOperacion.CrearExitosa("Recursos disponibles");
        }
    }
}
