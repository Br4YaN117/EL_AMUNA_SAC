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
    // SERVICIO: Pedidos
    // =============================================
    public class PedidoService
    {
        private PedidoDAO pedidoDAO = new PedidoDAO();
        private ClienteDAO clienteDAO = new ClienteDAO();

        public RespuestaOperacion ListarTodos()
        {
            try
            {
                var pedidos = pedidoDAO.ListarTodos();
                return RespuestaOperacion.CrearExitosa("Pedidos obtenidos correctamente", pedidos);
            }
            catch (Exception ex)
            {
                return RespuestaOperacion.CrearError("Error al listar pedidos", ex);
            }
        }

        public RespuestaOperacion ObtenerPorId(int id)
        {
            try
            {
                var pedido = pedidoDAO.ObtenerPorId(id);
                if (pedido == null)
                    return RespuestaOperacion.CrearError("Pedido no encontrado");

                return RespuestaOperacion.CrearExitosa("Pedido encontrado", pedido);
            }
            catch (Exception ex)
            {
                return RespuestaOperacion.CrearError("Error al obtener pedido", ex);
            }
        }

        public RespuestaOperacion CrearPedido(Pedido pedido)
        {
            try
            {
                // Validaciones
                var validacion = ValidarPedido(pedido);
                if (!validacion.Exito)
                    return validacion;

                // Verificar que el cliente existe
                var cliente = clienteDAO.ObtenerPorId(pedido.IdCliente);
                if (cliente == null)
                    return RespuestaOperacion.CrearError("El cliente seleccionado no existe");

                if (!cliente.Estado)
                    return RespuestaOperacion.CrearError("El cliente está inactivo");

                // Insertar pedido
                string numeroPedido;
                int id = pedidoDAO.Insertar(pedido, out numeroPedido);

                if (id > 0)
                {
                    return RespuestaOperacion.CrearExitosa(
                        $"Pedido {numeroPedido} creado correctamente",
                        new { IdPedido = id, NumeroPedido = numeroPedido }
                    );
                }
                else
                {
                    return RespuestaOperacion.CrearError("No se pudo crear el pedido");
                }
            }
            catch (Exception ex)
            {
                return RespuestaOperacion.CrearError("Error al crear pedido", ex);
            }
        }

        public RespuestaOperacion ValidarPedido(int idPedido, bool aprobar, string motivo = null)
        {
            try
            {
                var pedido = pedidoDAO.ObtenerPorId(idPedido);
                if (pedido == null)
                    return RespuestaOperacion.CrearError("Pedido no encontrado");

                if (pedido.Estado != "Pendiente")
                    return RespuestaOperacion.CrearError("El pedido no está en estado Pendiente");

                string nuevoEstado = aprobar ? "Validado" : "Rechazado";
                bool resultado = pedidoDAO.ActualizarEstado(idPedido, nuevoEstado, motivo);

                if (resultado)
                    return RespuestaOperacion.CrearExitosa($"Pedido {nuevoEstado.ToLower()} correctamente");
                else
                    return RespuestaOperacion.CrearError("No se pudo actualizar el estado del pedido");
            }
            catch (Exception ex)
            {
                return RespuestaOperacion.CrearError("Error al validar pedido", ex);
            }
        }

        public RespuestaOperacion ListarPorEstado(string estado)
        {
            try
            {
                var pedidos = pedidoDAO.ListarPorEstado(estado);
                return RespuestaOperacion.CrearExitosa("Pedidos obtenidos", pedidos);
            }
            catch (Exception ex)
            {
                return RespuestaOperacion.CrearError("Error al listar pedidos", ex);
            }
        }

        public RespuestaOperacion ObtenerPedidosPendientes()
        {
            try
            {
                var pedidos = pedidoDAO.ListarPorEstado("Pendiente");
                return RespuestaOperacion.CrearExitosa("Pedidos pendientes obtenidos", pedidos);
            }
            catch (Exception ex)
            {
                return RespuestaOperacion.CrearError("Error al obtener pedidos pendientes", ex);
            }
        }

        private RespuestaOperacion ValidarPedido(Pedido pedido)
        {
            if (pedido.IdCliente <= 0)
                return RespuestaOperacion.CrearError("Debe seleccionar un cliente");

            if (string.IsNullOrWhiteSpace(pedido.DireccionOrigen))
                return RespuestaOperacion.CrearError("La dirección de origen es obligatoria");

            if (string.IsNullOrWhiteSpace(pedido.DireccionDestino))
                return RespuestaOperacion.CrearError("La dirección de destino es obligatoria");

            if (pedido.PesoTotalKg <= 0)
                return RespuestaOperacion.CrearError("El peso debe ser mayor a 0");

            if (pedido.FechaRequerida.HasValue && pedido.FechaRequerida.Value.Date < DateTime.Now.Date)
                return RespuestaOperacion.CrearError("La fecha requerida no puede ser anterior a hoy");

            return RespuestaOperacion.CrearExitosa("Validación correcta");
        }
    }
}
