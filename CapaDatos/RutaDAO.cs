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
    // DAO: Rutas
    // =============================================
    public class RutaDAO
    {
        public List<Ruta> ListarTodas()
        {
            List<Ruta> lista = new List<Ruta>();
            string query = "SELECT * FROM Rutas WHERE Estado = 1 ORDER BY NombreRuta";

            using (SqlConnection conn = ConexionBD.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                try
                {
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        lista.Add(new Ruta
                        {
                            IdRuta = (int)reader["IdRuta"],
                            CodigoRuta = reader["CodigoRuta"]?.ToString(),
                            NombreRuta = reader["NombreRuta"]?.ToString(),
                            CiudadOrigen = reader["CiudadOrigen"]?.ToString(),
                            CiudadDestino = reader["CiudadDestino"]?.ToString(),
                            DistanciaTotal = reader["DistanciaTotal"] != DBNull.Value ?
                                           (decimal)reader["DistanciaTotal"] : 0,
                            TiempoEstimado = reader["TiempoEstimado"] != DBNull.Value ?
                                           (decimal)reader["TiempoEstimado"] : 0,
                            TipoRuta = reader["TipoRuta"]?.ToString()
                        });
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("Error al listar rutas: " + ex.Message);
                }
            }
            return lista;
        }

        public Ruta BuscarRuta(string ciudadOrigen, string ciudadDestino)
        {
            Ruta ruta = null;
            string query = @"SELECT TOP 1 * FROM Rutas 
                            WHERE CiudadOrigen LIKE @Origen 
                            AND CiudadDestino LIKE @Destino
                            AND Estado = 1";

            using (SqlConnection conn = ConexionBD.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Origen", "%" + ciudadOrigen + "%");
                cmd.Parameters.AddWithValue("@Destino", "%" + ciudadDestino + "%");

                try
                {
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        ruta = new Ruta
                        {
                            IdRuta = (int)reader["IdRuta"],
                            CodigoRuta = reader["CodigoRuta"]?.ToString(),
                            NombreRuta = reader["NombreRuta"]?.ToString(),
                            DistanciaTotal = (decimal)reader["DistanciaTotal"],
                            TiempoEstimado = (decimal)reader["TiempoEstimado"],
                            CostoPeajesTotal = reader["CostoPeajesTotal"] != DBNull.Value ?
                                             (decimal?)reader["CostoPeajesTotal"] : null
                        };
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("Error al buscar ruta: " + ex.Message);
                }
            }
            return ruta;
        }
    }
}
