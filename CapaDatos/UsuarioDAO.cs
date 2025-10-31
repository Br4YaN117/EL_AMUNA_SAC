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
    // DAO: Usuarios
    // =============================================
    public class UsuarioDAO
    {
        public Usuario Autenticar(string nombreUsuario, string contrasenia)
        {
            Usuario usuario = null;
            string query = @"SELECT * FROM Usuarios 
                            WHERE NombreUsuario = @Usuario 
                            AND Contrasenia = @Contrasenia
                            AND Estado = 1";

            using (SqlConnection conn = ConexionBD.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Usuario", nombreUsuario);
                cmd.Parameters.AddWithValue("@Contrasenia", contrasenia);

                try
                {
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        usuario = new Usuario
                        {
                            IdUsuario = (int)reader["IdUsuario"],
                            NombreUsuario = reader["NombreUsuario"].ToString(),
                            NombresCompletos = reader["NombresCompletos"]?.ToString(),
                            Email = reader["Email"]?.ToString(),
                            Rol = reader["Rol"].ToString(),
                            Estado = (bool)reader["Estado"]
                        };

                        // Actualizar último acceso
                        ActualizarUltimoAcceso(usuario.IdUsuario);
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("Error al autenticar usuario: " + ex.Message);
                }
            }
            return usuario;
        }

        private void ActualizarUltimoAcceso(int idUsuario)
        {
            string query = "UPDATE Usuarios SET UltimoAcceso = GETDATE() WHERE IdUsuario = @Id";

            using (SqlConnection conn = ConexionBD.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", idUsuario);

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
                catch { }
            }
        }
    }
}
