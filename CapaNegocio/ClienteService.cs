// =============================================
// CAPA NEGOCIO - EL AMUNA SAC
// Lógica de Negocios y Validaciones
// =============================================
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaEntidades;
using CapaDatos;

namespace CapaNegocio
{
    // =============================================
    // SERVICIO: Clientes
    // =============================================
    public class ClienteService
    {
        private ClienteDAO clienteDAO = new ClienteDAO();

        public RespuestaOperacion ListarTodos()
        {
            try
            {
                var clientes = clienteDAO.ListarTodos();
                return RespuestaOperacion.CrearExitosa("Clientes obtenidos correctamente", clientes);
            }
            catch (Exception ex)
            {
                return RespuestaOperacion.CrearError("Error al listar clientes", ex);
            }
        }

        public RespuestaOperacion ObtenerPorId(int id)
        {
            try
            {
                if (id <= 0)
                    return RespuestaOperacion.CrearError("ID de cliente inválido");

                var cliente = clienteDAO.ObtenerPorId(id);
                if (cliente == null)
                    return RespuestaOperacion.CrearError("Cliente no encontrado");

                return RespuestaOperacion.CrearExitosa("Cliente encontrado", cliente);
            }
            catch (Exception ex)
            {
                return RespuestaOperacion.CrearError("Error al obtener cliente", ex);
            }
        }

        public RespuestaOperacion Insertar(Cliente cliente)
        {
            try
            {
                // Validaciones
                var validacion = ValidarCliente(cliente);
                if (!validacion.Exito)
                    return validacion;

                int id = clienteDAO.Insertar(cliente);
                return RespuestaOperacion.CrearExitosa("Cliente registrado correctamente", id);
            }
            catch (Exception ex)
            {
                return RespuestaOperacion.CrearError("Error al registrar cliente", ex);
            }
        }

        public RespuestaOperacion Actualizar(Cliente cliente)
        {
            try
            {
                var validacion = ValidarCliente(cliente);
                if (!validacion.Exito)
                    return validacion;

                bool resultado = clienteDAO.Actualizar(cliente);
                if (resultado)
                    return RespuestaOperacion.CrearExitosa("Cliente actualizado correctamente");
                else
                    return RespuestaOperacion.CrearError("No se pudo actualizar el cliente");
            }
            catch (Exception ex)
            {
                return RespuestaOperacion.CrearError("Error al actualizar cliente", ex);
            }
        }

        public RespuestaOperacion Eliminar(int id)
        {
            try
            {
                bool resultado = clienteDAO.Eliminar(id);
                if (resultado)
                    return RespuestaOperacion.CrearExitosa("Cliente eliminado correctamente");
                else
                    return RespuestaOperacion.CrearError("No se pudo eliminar el cliente");
            }
            catch (Exception ex)
            {
                return RespuestaOperacion.CrearError("Error al eliminar cliente", ex);
            }
        }

        public RespuestaOperacion Buscar(string criterio)
        {
            try
            {
                if (string.IsNullOrEmpty(criterio))
                    return RespuestaOperacion.CrearError("Debe ingresar un criterio de búsqueda");

                var clientes = clienteDAO.Buscar(criterio);
                return RespuestaOperacion.CrearExitosa("Búsqueda completada", clientes);
            }
            catch (Exception ex)
            {
                return RespuestaOperacion.CrearError("Error al buscar clientes", ex);
            }
        }

        private RespuestaOperacion ValidarCliente(Cliente cliente)
        {
            if (string.IsNullOrWhiteSpace(cliente.NombreEmpresa))
                return RespuestaOperacion.CrearError("El nombre de la empresa es obligatorio");

            if (cliente.NombreEmpresa.Length < 3)
                return RespuestaOperacion.CrearError("El nombre de la empresa debe tener al menos 3 caracteres");

            if (!string.IsNullOrEmpty(cliente.RUC) && cliente.RUC.Length != 11)
                return RespuestaOperacion.CrearError("El RUC debe tener 11 dígitos");

            if (!string.IsNullOrEmpty(cliente.Email) && !cliente.Email.Contains("@"))
                return RespuestaOperacion.CrearError("El email no tiene un formato válido");

            return RespuestaOperacion.CrearExitosa("Validación correcta");
        }
    }
}