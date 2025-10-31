using System;
using CapaNegocio;
using CapaDatos;

namespace PruebasConsola
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== PRUEBA DE ARQUITECTURA EL AMUNA SAC ===\n");

            // Prueba 1: Conexión a BD
            Console.WriteLine("1. Probando conexión a BD...");
            if (ConexionBD.ProbarConexion())
                Console.WriteLine("   ✓ Conexión exitosa\n");
            else
            {
                Console.WriteLine("   ✗ Error de conexión\n");
                Console.ReadKey();
                return;
            }

            // Prueba 2: Listar Clientes
            Console.WriteLine("2. Listando clientes...");
            ClienteService clienteService = new ClienteService();
            var resultado = clienteService.ListarTodos();

            if (resultado.Exito)
            {
                var clientes = resultado.Datos as System.Collections.Generic.List<CapaEntidades.Cliente>;
                Console.WriteLine($"   ✓ Se encontraron {clientes.Count} clientes\n");
            }
            else
            {
                Console.WriteLine($"   ✗ Error: {resultado.Mensaje}\n");
            }

            // Prueba 3: Autenticación
            Console.WriteLine("3. Probando autenticación...");
            AutenticacionService authService = new AutenticacionService();
            var login = authService.IniciarSesion("admin", "Admin123");

            if (login.Exito)
            {
                var usuario = login.Datos as CapaEntidades.Usuario;
                Console.WriteLine($"   ✓ Login exitoso: {usuario.NombresCompletos} ({usuario.Rol})\n");
            }
            else
            {
                Console.WriteLine($"   ✗ Error: {login.Mensaje}\n");
            }

            // Prueba 4: Listar Pedidos
            Console.WriteLine("4. Listando pedidos...");
            PedidoService pedidoService = new PedidoService();
            var pedidos = pedidoService.ListarTodos();

            if (pedidos.Exito)
            {
                var lista = pedidos.Datos as System.Collections.Generic.List<CapaEntidades.Pedido>;
                Console.WriteLine($"   ✓ Se encontraron {lista.Count} pedidos\n");
            }
            else
            {
                Console.WriteLine($"   ✗ Error: {pedidos.Mensaje}\n");
            }

            Console.WriteLine("\n=== PRUEBAS COMPLETADAS ===");
            Console.WriteLine("\nPresione cualquier tecla para salir...");
            Console.ReadKey();
        }
    }
}