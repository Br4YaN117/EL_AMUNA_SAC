using CapaEntidades;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatos
{
    // =============================================
    // DAO: Seguimiento
    // =============================================
    public class SeguimientoDAO
    {
        public int RegistrarSeguimiento(SeguimientoPedido seguimiento)
        {
            string query = @"INSERT INTO SeguimientoPedido 
                            (IdPedido, IdAsignacion, EstadoActual, UbicacionActual, 
                            Latitud, Longitud, Observaciones, RegistradoPor)
                            VALUES 
                            (@IdPedido, @IdAsignacion, @EstadoActual, @UbicacionActual, 
                            @Latitud, @Longitud, @Observaciones, @RegistradoPor);
                            SELECT SCOPE_IDENTITY();";

            using (SqlConnection conn = ConexionBD.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@IdPedido", seguimiento.IdPedido);
                cmd.Parameters.AddWithValue("@IdAsignacion", (object)seguimiento.IdAsignacion ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@EstadoActual", seguimiento.EstadoActual);
                cmd.Parameters.AddWithValue("@UbicacionActual", (object)seguimiento.UbicacionActual ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Latitud", (object)seguimiento.Latitud ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Longitud", (object)seguimiento.Longitud ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Observaciones", (object)seguimiento.Observaciones ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@RegistradoPor", seguimiento.RegistradoPor);

                try
                {
                    conn.Open();
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
                catch (Exception ex)
                {
                    throw new Exception("Error al registrar seguimiento: " + ex.Message);
                }
            }
        }

        public List<SeguimientoPedido> ObtenerPorPedido(int idPedido)
        {
            List<SeguimientoPedido> lista = new List<SeguimientoPedido>();
            string query = @"SELECT * FROM SeguimientoPedido 
                            WHERE IdPedido = @IdPedido 
                            ORDER BY FechaHoraRegistro DESC";

            using (SqlConnection conn = ConexionBD.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@IdPedido", idPedido);

                try
                {
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        lista.Add(new SeguimientoPedido
                        {
                            IdSeguimiento = (int)reader["IdSeguimiento"],
                            IdPedido = (int)reader["IdPedido"],
                            EstadoActual = reader["EstadoActual"]?.ToString(),
                            UbicacionActual = reader["UbicacionActual"]?.ToString(),
                            FechaHoraRegistro = (DateTime)reader["FechaHoraRegistro"],
                            Observaciones = reader["Observaciones"]?.ToString(),
                            RegistradoPor = reader["RegistradoPor"]?.ToString()
                        });
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("Error al obtener seguimiento: " + ex.Message);
                }
            }
            return lista;
        }
    }
}
