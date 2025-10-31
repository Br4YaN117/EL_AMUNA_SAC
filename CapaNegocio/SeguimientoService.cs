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
    // SERVICIO: Seguimiento
    // =============================================
    public class SeguimientoService
    {
        private SeguimientoDAO seguimientoDAO = new SeguimientoDAO();

        public RespuestaOperacion RegistrarSeguimiento(SeguimientoPedido seguimiento)
        {
            try
            {
                if (seguimiento.IdPedido <= 0)
                    return RespuestaOperacion.CrearError("Debe especificar el pedido");

                if (string.IsNullOrWhiteSpace(seguimiento.EstadoActual))
                    return RespuestaOperacion.CrearError("Debe especificar el estado actual");

                int id = seguimientoDAO.RegistrarSeguimiento(seguimiento);

                if (id > 0)
                    return RespuestaOperacion.CrearExitosa("Seguimiento registrado correctamente", id);
                else
                    return RespuestaOperacion.CrearError("No se pudo registrar el seguimiento");
            }
            catch (Exception ex)
            {
                return RespuestaOperacion.CrearError("Error al registrar seguimiento", ex);
            }
        }

        public RespuestaOperacion ObtenerPorPedido(int idPedido)
        {
            try
            {
                var seguimientos = seguimientoDAO.ObtenerPorPedido(idPedido);
                return RespuestaOperacion.CrearExitosa("Seguimientos obtenidos", seguimientos);
            }
            catch (Exception ex)
            {
                return RespuestaOperacion.CrearError("Error al obtener seguimientos", ex);
            }
        }
    }
}
