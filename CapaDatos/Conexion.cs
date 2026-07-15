using System.Data;
using System.Data.SqlClient;

namespace CapaDatos
{
    public class Conexion
    {
        private string cadenaConexion = "Server=LAB-ITI-2;Database=SistemaEventos;Integrated Security=true;";

        public SqlConnection ObtenerConexion()
        {
            return new SqlConnection(cadenaConexion);
        }
    }
}
