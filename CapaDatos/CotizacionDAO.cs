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
    // DAO: Cotizaciones
    // =============================================
    public class CotizacionDAO
    {
        public int Insertar(Cotizacion cotizacion, out string numeroCotizacion)
        {
            numeroCotizacion = "";
            int idCotizacion = 0;

            using (SqlConnection conn = ConexionBD.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("sp_CrearCotizacion", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@IdPedido", cotizacion.IdPedido);
                cmd.Parameters.AddWithValue("@DistanciaKm", cotizacion.DistanciaKm);
                cmd.Parameters.AddWithValue("@TiempoEstimadoHoras", cotizacion.TiempoEstimadoHoras);
                cmd.Parameters.AddWithValue("@CostoTransporte", cotizacion.CostoTransporte);
                cmd.Parameters.AddWithValue("@CostoPeaje", cotizacion.CostoPeaje);
                cmd.Parameters.AddWithValue("@CostoCombustible", cotizacion.CostoCombustible);
                cmd.Parameters.AddWithValue("@CostoSeguro", cotizacion.CostoSeguro);
                cmd.Parameters.AddWithValue("@UsuarioCreacion", cotizacion.UsuarioCreacion);

                SqlParameter paramId = new SqlParameter("@IdCotizacion", SqlDbType.Int);
                paramId.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(paramId);

                try
                {
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        idCotizacion = Convert.ToInt32(reader["IdCotizacion"]);
                        numeroCotizacion = reader["NumeroCotizacion"].ToString();
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("Error al crear cotización: " + ex.Message);
                }
            }
            return idCotizacion;
        }

        public Cotizacion ObtenerPorPedido(int idPedido)
        {
            Cotizacion cotizacion = null;
            string query = @"SELECT TOP 1 * FROM Cotizaciones 
                            WHERE IdPedido = @IdPedido 
                            ORDER BY FechaCreacion DESC";

            using (SqlConnection conn = ConexionBD.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@IdPedido", idPedido);

                try
                {
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        cotizacion = new Cotizacion
                        {
                            IdCotizacion = (int)reader["IdCotizacion"],
                            IdPedido = (int)reader["IdPedido"],
                            NumeroCotizacion = reader["NumeroCotizacion"]?.ToString(),
                            DistanciaKm = (decimal)reader["DistanciaKm"],
                            TiempoEstimadoHoras = (decimal)reader["TiempoEstimadoHoras"],
                            CostoTransporte = (decimal)reader["CostoTransporte"],
                            CostoPeaje = (decimal)reader["CostoPeaje"],
                            CostoCombustible = (decimal)reader["CostoCombustible"],
                            CostoSeguro = (decimal)reader["CostoSeguro"],
                            MontoTotal = (decimal)reader["MontoTotal"],
                            EstadoCotizacion = reader["EstadoCotizacion"]?.ToString()
                        };
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("Error al obtener cotización: " + ex.Message);
                }
            }
            return cotizacion;
        }

        public bool ActualizarEstado(int idCotizacion, string nuevoEstado)
        {
            string query = @"UPDATE Cotizaciones 
                            SET EstadoCotizacion = @Estado,
                                FechaRespuesta = GETDATE()
                            WHERE IdCotizacion = @Id";

            using (SqlConnection conn = ConexionBD.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", idCotizacion);
                cmd.Parameters.AddWithValue("@Estado", nuevoEstado);

                try
                {
                    conn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
                catch (Exception ex)
                {
                    throw new Exception("Error al actualizar estado de cotización: " + ex.Message);
                }
            }
        }
    }
}
