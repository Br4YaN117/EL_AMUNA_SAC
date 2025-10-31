using CapaEntidades;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatos
{
    // =============================================
    // DAO: Pedidos
    // =============================================
    public class PedidoDAO
    {
        public List<Pedido> ListarTodos()
        {
            List<Pedido> lista = new List<Pedido>();
            string query = @"SELECT p.*, c.NombreEmpresa
                            FROM Pedidos p
                            INNER JOIN Clientes c ON p.IdCliente = c.IdCliente
                            ORDER BY p.FechaPedido DESC";

            using (SqlConnection conn = ConexionBD.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                try
                {
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        lista.Add(MapearPedido(reader));
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("Error al listar pedidos: " + ex.Message);
                }
            }
            return lista;
        }

        public Pedido ObtenerPorId(int id)
        {
            Pedido pedido = null;
            string query = @"SELECT p.*, c.NombreEmpresa
                            FROM Pedidos p
                            INNER JOIN Clientes c ON p.IdCliente = c.IdCliente
                            WHERE p.IdPedido = @Id";

            using (SqlConnection conn = ConexionBD.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);

                try
                {
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        pedido = MapearPedido(reader);
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("Error al obtener pedido: " + ex.Message);
                }
            }
            return pedido;
        }

        public int Insertar(Pedido pedido, out string numeroPedido)
        {
            numeroPedido = "";
            string query = @"DECLARE @NumPed NVARCHAR(20);
                            EXEC sp_GenerarNumeroPedido @NumPed OUTPUT;
                            
                            INSERT INTO Pedidos (NumeroPedido, IdCliente, FechaPedido, FechaRequerida,
                            DireccionOrigen, ReferenciaOrigen, ContactoOrigen, TelefonoOrigen,
                            DireccionDestino, ReferenciaDestino, ContactoDestino, TelefonoDestino,
                            TipoMercancia, PesoTotalKg, VolumenM3, CantidadBultos,
                            RequiereSeguro, ValorDeclarado, Estado, Prioridad,
                            Observaciones, UsuarioCreacion)
                            VALUES (@NumPed, @IdCliente, @FechaPedido, @FechaRequerida,
                            @DireccionOrigen, @ReferenciaOrigen, @ContactoOrigen, @TelefonoOrigen,
                            @DireccionDestino, @ReferenciaDestino, @ContactoDestino, @TelefonoDestino,
                            @TipoMercancia, @PesoTotalKg, @VolumenM3, @CantidadBultos,
                            @RequiereSeguro, @ValorDeclarado, @Estado, @Prioridad,
                            @Observaciones, @UsuarioCreacion);
                            
                            SELECT SCOPE_IDENTITY() AS IdPedido, @NumPed AS NumeroPedido;";

            using (SqlConnection conn = ConexionBD.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                AgregarParametrosPedido(cmd, pedido);

                try
                {
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        int id = Convert.ToInt32(reader["IdPedido"]);
                        numeroPedido = reader["NumeroPedido"].ToString();
                        return id;
                    }
                    return 0;
                }
                catch (Exception ex)
                {
                    throw new Exception("Error al insertar pedido: " + ex.Message);
                }
            }
        }

        public bool ActualizarEstado(int idPedido, string nuevoEstado, string motivoRechazo = null)
        {
            string query = @"UPDATE Pedidos SET Estado = @Estado, MotivoRechazo = @Motivo
                            WHERE IdPedido = @IdPedido";

            using (SqlConnection conn = ConexionBD.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@IdPedido", idPedido);
                cmd.Parameters.AddWithValue("@Estado", nuevoEstado);
                cmd.Parameters.AddWithValue("@Motivo", (object)motivoRechazo ?? DBNull.Value);

                try
                {
                    conn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
                catch (Exception ex)
                {
                    throw new Exception("Error al actualizar estado: " + ex.Message);
                }
            }
        }

        public List<Pedido> ListarPorEstado(string estado)
        {
            List<Pedido> lista = new List<Pedido>();
            string query = @"SELECT p.*, c.NombreEmpresa
                            FROM Pedidos p
                            INNER JOIN Clientes c ON p.IdCliente = c.IdCliente
                            WHERE p.Estado = @Estado
                            ORDER BY p.FechaPedido DESC";

            using (SqlConnection conn = ConexionBD.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Estado", estado);

                try
                {
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        lista.Add(MapearPedido(reader));
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("Error al listar pedidos por estado: " + ex.Message);
                }
            }
            return lista;
        }

        private Pedido MapearPedido(SqlDataReader reader)
        {
            return new Pedido
            {
                IdPedido = (int)reader["IdPedido"],
                NumeroPedido = reader["NumeroPedido"].ToString(),
                IdCliente = (int)reader["IdCliente"],
                NombreCliente = reader["NombreEmpresa"].ToString(),
                FechaPedido = (DateTime)reader["FechaPedido"],
                FechaRequerida = reader["FechaRequerida"] != DBNull.Value ?
                                (DateTime?)reader["FechaRequerida"] : null,
                DireccionOrigen = reader["DireccionOrigen"]?.ToString(),
                DireccionDestino = reader["DireccionDestino"]?.ToString(),
                TipoMercancia = reader["TipoMercancia"]?.ToString(),
                PesoTotalKg = reader["PesoTotalKg"] != DBNull.Value ?
                             (decimal)reader["PesoTotalKg"] : 0,
                Estado = reader["Estado"].ToString(),
                Prioridad = reader["Prioridad"].ToString()
            };
        }

        private void AgregarParametrosPedido(SqlCommand cmd, Pedido p)
        {
            cmd.Parameters.AddWithValue("@IdCliente", p.IdCliente);
            cmd.Parameters.AddWithValue("@FechaPedido", p.FechaPedido);
            cmd.Parameters.AddWithValue("@FechaRequerida", (object)p.FechaRequerida ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@DireccionOrigen", p.DireccionOrigen);
            cmd.Parameters.AddWithValue("@ReferenciaOrigen", (object)p.ReferenciaOrigen ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@ContactoOrigen", (object)p.ContactoOrigen ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@TelefonoOrigen", (object)p.TelefonoOrigen ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@DireccionDestino", p.DireccionDestino);
            cmd.Parameters.AddWithValue("@ReferenciaDestino", (object)p.ReferenciaDestino ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@ContactoDestino", (object)p.ContactoDestino ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@TelefonoDestino", (object)p.TelefonoDestino ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@TipoMercancia", (object)p.TipoMercancia ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@PesoTotalKg", p.PesoTotalKg);
            cmd.Parameters.AddWithValue("@VolumenM3", (object)p.VolumenM3 ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@CantidadBultos", (object)p.CantidadBultos ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@RequiereSeguro", p.RequiereSeguro);
            cmd.Parameters.AddWithValue("@ValorDeclarado", (object)p.ValorDeclarado ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Estado", p.Estado);
            cmd.Parameters.AddWithValue("@Prioridad", p.Prioridad);
            cmd.Parameters.AddWithValue("@Observaciones", (object)p.Observaciones ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@UsuarioCreacion", (object)p.UsuarioCreacion ?? DBNull.Value);
        }
    }
}
