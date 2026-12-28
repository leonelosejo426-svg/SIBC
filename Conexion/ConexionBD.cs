using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SIBC.Conexion
{
    class ConexionBD
    {
        private static readonly string cadenaConexion =
           "Server=SRV-SQL01-BC\\BENCAFEDBSRV; Database=Estadistica1; User Id=sa; Password=sa; TrustServerCertificate=True;";

        // Método para obtener y abrir la conexión
        public static SqlConnection ObtenerConexion()
        {
            SqlConnection conexion = new SqlConnection(cadenaConexion);

            if (conexion.State == ConnectionState.Closed)
            {
                conexion.Open();
            }

            return conexion;
        }

        // Método explícito para cerrar la conexión de forma segura
        public static void CerrarConexion(SqlConnection conexion)
        {
            if (conexion != null && conexion.State == ConnectionState.Open)
            {
                conexion.Close();
                conexion.Dispose(); // Libera la memoria de la conexión
            }
        }

        // Agrega este método dentro de tu clase ConexionBD
        public static bool ProbarConexion(out string mensajeError)
        {
            mensajeError = string.Empty;
            SqlConnection con = null;

            try
            {
                con = ObtenerConexion(); // Intenta abrir la conexión
                return true;             // Si llega aquí, hubo éxito
            }
            catch (Exception ex)
            {
                mensajeError = ex.Message; // Guarda el motivo exacto del fallo
                return false;
            }
            finally
            {
                CerrarConexion(con); // Cierra la prueba inmediatamente
            }
        }

        public static string EncryptText(string source)
        {
            if (string.IsNullOrEmpty(source))
                return source;

            // Importante: En .NET moderno (.NET 5/6/8/9/10), hay que registrar Windows-1252 
            // para que coincida 100% con el Asc() y Chr$() clásico de Visual Basic
         
            Encoding win1252 = Encoding.GetEncoding(1252);

            byte[] bytesOrigen = win1252.GetBytes(source);
            int len = bytesOrigen.Length;
            byte[] bytesDestino = new byte[len];

            for (int i = 0; i < len; i++)
            {
                // En VB el índice 'I' iba de 1 a Len, por eso usamos (i + 1)
                int vbIndex = i + 1;
                int charOpuesto = bytesOrigen[len - 1 - i];

                bytesDestino[i] = (byte)((270 + vbIndex - charOpuesto) & 255);
            }

            return win1252.GetString(bytesDestino);
        }
    }
}
