using Oracle.ManagedDataAccess.Client;
using System;
using System.Configuration;

namespace hardwareStore.Datos
{
    public class Conexion
    {
        static OracleConnection conn = new OracleConnection();

        public static OracleConnection Conectar()
        {
            string cadenaConexion = ConfigurationManager.ConnectionStrings["OracleDb"]?.ConnectionString;
            if (string.IsNullOrWhiteSpace(cadenaConexion))
            {
                throw new InvalidOperationException("La cadena de conexión 'OracleDb' no está configurada.");
            }

            try
            {
                conn = new OracleConnection(cadenaConexion);
                conn.Open();
                return conn;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al conectar a la base de datos: " + ex.Message);
            }
        }
    }
}
