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
    // DAO: Vehículos
    // =============================================
    public class VehiculoDAO
    {
        public List<Vehiculo> ListarTodos()
        {
            List<Vehiculo> lista = new List<Vehiculo>();
            string query = "SELECT * FROM Vehiculos ORDER BY Placa";

            using (SqlConnection conn = ConexionBD.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                try
                {
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        lista.Add(MapearVehiculo(reader));
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("Error al listar vehículos: " + ex.Message);
                }
            }
            return lista;
        }

        public List<Vehiculo> ListarDisponibles(DateTime fechaInicio, DateTime fechaFin)
        {
            List<Vehiculo> lista = new List<Vehiculo>();

            using (SqlConnection conn = ConexionBD.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("sp_ObtenerVehiculosDisponibles", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@FechaInicio", fechaInicio);
                cmd.Parameters.AddWithValue("@FechaFin", fechaFin);

                try
                {
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        lista.Add(MapearVehiculo(reader));
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("Error al listar vehículos disponibles: " + ex.Message);
                }
            }
            return lista;
        }

        private Vehiculo MapearVehiculo(SqlDataReader reader)
        {
            return new Vehiculo
            {
                IdVehiculo = (int)reader["IdVehiculo"],
                Placa = reader["Placa"].ToString(),
                Marca = reader["Marca"]?.ToString(),
                Modelo = reader["Modelo"]?.ToString(),
                TipoVehiculo = reader["TipoVehiculo"]?.ToString(),
                CapacidadCargaKg = reader["CapacidadCargaKg"] != DBNull.Value ?
                                   (decimal)reader["CapacidadCargaKg"] : 0,
                Estado = reader["Estado"].ToString()
            };
        }
    }
}
