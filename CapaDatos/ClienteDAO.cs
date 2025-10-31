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
    // DAO: Clientes
    // =============================================
    public class ClienteDAO
    {
        public List<Cliente> ListarTodos()
        {
            List<Cliente> lista = new List<Cliente>();
            string query = @"SELECT IdCliente, NombreEmpresa, RUC, Direccion, Distrito, 
                            Provincia, Departamento, Telefono, Email, TipoCliente, 
                            Estado, FechaRegistro, UsuarioRegistro
                            FROM Clientes
                            ORDER BY NombreEmpresa";

            using (SqlConnection conn = ConexionBD.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                try
                {
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        lista.Add(new Cliente
                        {
                            IdCliente = (int)reader["IdCliente"],
                            NombreEmpresa = reader["NombreEmpresa"].ToString(),
                            RUC = reader["RUC"]?.ToString(),
                            Direccion = reader["Direccion"]?.ToString(),
                            Distrito = reader["Distrito"]?.ToString(),
                            Provincia = reader["Provincia"]?.ToString(),
                            Departamento = reader["Departamento"]?.ToString(),
                            Telefono = reader["Telefono"]?.ToString(),
                            Email = reader["Email"]?.ToString(),
                            TipoCliente = reader["TipoCliente"]?.ToString(),
                            Estado = (bool)reader["Estado"],
                            FechaRegistro = (DateTime)reader["FechaRegistro"],
                            UsuarioRegistro = reader["UsuarioRegistro"]?.ToString()
                        });
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("Error al listar clientes: " + ex.Message);
                }
            }
            return lista;
        }

        public Cliente ObtenerPorId(int id)
        {
            Cliente cliente = null;
            string query = "SELECT * FROM Clientes WHERE IdCliente = @Id";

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
                        cliente = new Cliente
                        {
                            IdCliente = (int)reader["IdCliente"],
                            NombreEmpresa = reader["NombreEmpresa"].ToString(),
                            RUC = reader["RUC"]?.ToString(),
                            Direccion = reader["Direccion"]?.ToString(),
                            Telefono = reader["Telefono"]?.ToString(),
                            Email = reader["Email"]?.ToString(),
                            TipoCliente = reader["TipoCliente"]?.ToString(),
                            Estado = (bool)reader["Estado"]
                        };
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("Error al obtener cliente: " + ex.Message);
                }
            }
            return cliente;
        }

        public int Insertar(Cliente cliente)
        {
            string query = @"INSERT INTO Clientes (NombreEmpresa, RUC, Direccion, Distrito, 
                            Provincia, Departamento, Telefono, Email, TipoCliente, 
                            Estado, UsuarioRegistro)
                            VALUES (@NombreEmpresa, @RUC, @Direccion, @Distrito, 
                            @Provincia, @Departamento, @Telefono, @Email, @TipoCliente, 
                            @Estado, @UsuarioRegistro);
                            SELECT SCOPE_IDENTITY();";

            using (SqlConnection conn = ConexionBD.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@NombreEmpresa", cliente.NombreEmpresa);
                cmd.Parameters.AddWithValue("@RUC", (object)cliente.RUC ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Direccion", (object)cliente.Direccion ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Distrito", (object)cliente.Distrito ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Provincia", (object)cliente.Provincia ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Departamento", (object)cliente.Departamento ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Telefono", (object)cliente.Telefono ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Email", (object)cliente.Email ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@TipoCliente", (object)cliente.TipoCliente ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Estado", cliente.Estado);
                cmd.Parameters.AddWithValue("@UsuarioRegistro", (object)cliente.UsuarioRegistro ?? DBNull.Value);

                try
                {
                    conn.Open();
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
                catch (Exception ex)
                {
                    throw new Exception("Error al insertar cliente: " + ex.Message);
                }
            }
        }

        public bool Actualizar(Cliente cliente)
        {
            string query = @"UPDATE Clientes SET 
                            NombreEmpresa = @NombreEmpresa,
                            RUC = @RUC,
                            Direccion = @Direccion,
                            Distrito = @Distrito,
                            Provincia = @Provincia,
                            Departamento = @Departamento,
                            Telefono = @Telefono,
                            Email = @Email,
                            TipoCliente = @TipoCliente,
                            Estado = @Estado
                            WHERE IdCliente = @IdCliente";

            using (SqlConnection conn = ConexionBD.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@IdCliente", cliente.IdCliente);
                cmd.Parameters.AddWithValue("@NombreEmpresa", cliente.NombreEmpresa);
                cmd.Parameters.AddWithValue("@RUC", (object)cliente.RUC ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Direccion", (object)cliente.Direccion ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Distrito", (object)cliente.Distrito ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Provincia", (object)cliente.Provincia ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Departamento", (object)cliente.Departamento ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Telefono", (object)cliente.Telefono ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Email", (object)cliente.Email ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@TipoCliente", (object)cliente.TipoCliente ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Estado", cliente.Estado);

                try
                {
                    conn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
                catch (Exception ex)
                {
                    throw new Exception("Error al actualizar cliente: " + ex.Message);
                }
            }
        }

        public bool Eliminar(int id)
        {
            string query = "UPDATE Clientes SET Estado = 0 WHERE IdCliente = @Id";

            using (SqlConnection conn = ConexionBD.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);

                try
                {
                    conn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
                catch (Exception ex)
                {
                    throw new Exception("Error al eliminar cliente: " + ex.Message);
                }
            }
        }

        public List<Cliente> Buscar(string criterio)
        {
            List<Cliente> lista = new List<Cliente>();
            string query = @"SELECT * FROM Clientes 
                            WHERE NombreEmpresa LIKE @Criterio 
                            OR RUC LIKE @Criterio
                            ORDER BY NombreEmpresa";

            using (SqlConnection conn = ConexionBD.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Criterio", "%" + criterio + "%");

                try
                {
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        lista.Add(new Cliente
                        {
                            IdCliente = (int)reader["IdCliente"],
                            NombreEmpresa = reader["NombreEmpresa"].ToString(),
                            RUC = reader["RUC"]?.ToString(),
                            Telefono = reader["Telefono"]?.ToString(),
                            Estado = (bool)reader["Estado"]
                        });
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("Error al buscar clientes: " + ex.Message);
                }
            }
            return lista;
        }
    }
}
