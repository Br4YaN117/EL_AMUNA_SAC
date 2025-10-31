using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidades
{
    // =============================================
    // CLASE: Resultado de Operación
    // Para retornar resultados de operaciones CRUD
    // =============================================
    public class RespuestaOperacion
    {
        public bool Exito { get; set; }
        public string Mensaje { get; set; }
        public object Datos { get; set; }
        public Exception Excepcion { get; set; }

        public RespuestaOperacion()
        {
            Exito = false;
        }

        public static RespuestaOperacion CrearExitosa(string mensaje, object datos = null)
        {
            return new RespuestaOperacion
            {
                Exito = true,
                Mensaje = mensaje,
                Datos = datos
            };
        }

        public static RespuestaOperacion CrearError(string mensaje, Exception ex = null)
        {
            return new RespuestaOperacion
            {
                Exito = false,
                Mensaje = mensaje,
                Excepcion = ex
            };
        }
    }
}

