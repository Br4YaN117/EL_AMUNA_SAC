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
    // DAO: Asignaciones
    // =============================================
    public class AsignacionDAO
    {
        public int Insertar(Asignacion asignacion)
        {
            int idAsignacion = 0;

            using (SqlConnection conn = ConexionBD.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("sp_CrearAsignacion", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@IdPedido", asignacion.IdPedido);
                cmd.Parameters.AddWithValue("@IdTransportista", asignacion.IdTransportista);
                cmd.Parameters.AddWithValue("@IdVehiculo", asignacion.IdVehiculo);
                cmd.Parameters.AddWithValue("@IdRutaPedido", (object)asignacion.IdRutaPedido ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@FechaSalidaProgramada", asignacion.FechaSalidaProgramada);
                cmd.Parameters.AddWithValue("@FechaLlegadaEstimada", asignacion.FechaLlegadaEstimada);
                cmd.Parameters.AddWithValue("@UsuarioAsignacion", asignacion.UsuarioAsignacion);

                SqlParameter paramSalida = new SqlParameter("@IdAsignacion", SqlDbType.Int);
                paramSalida.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(paramSalida);

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    idAsignacion = (int)paramSalida.Value;
                }
                catch (Exception ex)
                {
                    throw new Exception("Error al crear asignación: " + ex.Message);
                }
            }
            return idAsignacion;
        }

        public List<Asignacion> ListarActivas()
        {
            List<Asignacion> lista = new List<Asignacion>();
            string query = "SELECT * FROM vw_AsignacionesActivas";

            using (SqlConnection conn = ConexionBD.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                try
                {
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        lista.Add(new Asignacion
                        {
                            IdAsignacion = (int)reader["IdAsignacion"],
                            NumeroPedido = reader["NumeroPedido"].ToString(),
                            NombreTransportista = reader["Transportista"].ToString(),
                            PlacaVehiculo = reader["Placa"].ToString(),
                            FechaSalidaProgramada = reader["FechaSalidaProgramada"] != DBNull.Value ?
                                                    (DateTime?)reader["FechaSalidaProgramada"] : null,
                            FechaLlegadaEstimada = reader["FechaLlegadaEstimada"] != DBNull.Value ?
                                                   (DateTime?)reader["FechaLlegadaEstimada"] : null,
                            EstadoAsignacion = reader["EstadoAsignacion"].ToString()
                        });
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("Error al listar asignaciones activas: " + ex.Message);
                }
            }
            return lista;
        }
    }
}
