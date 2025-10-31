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
    // DAO: Transportistas
    // =============================================
    public class TransportistaDAO
    {
        public List<Transportista> ListarTodos()
        {
            List<Transportista> lista = new List<Transportista>();
            string query = "SELECT * FROM Transportistas ORDER BY Apellidos, Nombres";

            using (SqlConnection conn = ConexionBD.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                try
                {
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        lista.Add(MapearTransportista(reader));
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("Error al listar transportistas: " + ex.Message);
                }
            }
            return lista;
        }

        public List<Transportista> ListarDisponibles(DateTime fechaInicio, DateTime fechaFin)
        {
            List<Transportista> lista = new List<Transportista>();

            using (SqlConnection conn = ConexionBD.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("sp_ObtenerTransportistasDisponibles", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@FechaInicio", fechaInicio);
                cmd.Parameters.AddWithValue("@FechaFin", fechaFin);

                try
                {
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        lista.Add(new Transportista
                        {
                            IdTransportista = (int)reader["IdTransportista"],
                            Nombres = reader["NombreCompleto"].ToString().Split(' ')[0],
                            Apellidos = reader["NombreCompleto"].ToString().Split(' ')[1],
                            NumeroLicencia = reader["NumeroLicencia"]?.ToString(),
                            Telefono = reader["Telefono"]?.ToString(),
                            Calificacion = reader["Calificacion"] != DBNull.Value ?
                                          (decimal?)reader["Calificacion"] : null,
                            Estado = reader["Estado"].ToString()
                        });
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("Error al listar transportistas disponibles: " + ex.Message);
                }
            }
            return lista;
        }

        private Transportista MapearTransportista(SqlDataReader reader)
        {
            return new Transportista
            {
                IdTransportista = (int)reader["IdTransportista"],
                Codigo = reader["Codigo"]?.ToString(),
                Nombres = reader["Nombres"].ToString(),
                Apellidos = reader["Apellidos"].ToString(),
                DNI = reader["DNI"]?.ToString(),
                NumeroLicencia = reader["NumeroLicencia"]?.ToString(),
                CategoriaLicencia = reader["CategoriaLicencia"]?.ToString(),
                FechaVencimientoLicencia = reader["FechaVencimientoLicencia"] != DBNull.Value ?
                                          (DateTime?)reader["FechaVencimientoLicencia"] : null,
                Telefono = reader["Telefono"]?.ToString(),
                Email = reader["Email"]?.ToString(),
                Calificacion = reader["Calificacion"] != DBNull.Value ?
                              (decimal?)reader["Calificacion"] : null,
                Estado = reader["Estado"].ToString()
            };
        }
    }
}
