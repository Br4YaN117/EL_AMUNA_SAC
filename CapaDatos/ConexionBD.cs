// =============================================
// CAPA DATOS - EL AMUNA SAC
// Acceso a Base de Datos con ADO.NET
// =============================================
using System.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using CapaEntidades;

namespace CapaDatos
{
    // =============================================
    // CLASE: Conexión a Base de Datos
    // =============================================
    public class ConexionBD
    {
        private static string cadenaConexion =
            "Server=localhost;Database=TransporteELAMUNA;Integrated Security=true;";

        public static SqlConnection ObtenerConexion()
        {
            SqlConnection conexion = new SqlConnection(cadenaConexion);
            return conexion;
        }

        public static void EstablecerCadenaConexion(string nuevaCadena)
        {
            cadenaConexion = nuevaCadena;
        }

        public static bool ProbarConexion()
        {
            try
            {
                using (SqlConnection conn = ObtenerConexion())
                {
                    conn.Open();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }
    }
}