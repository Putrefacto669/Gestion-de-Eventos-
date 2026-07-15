using System;
using System.Data;
using System.Data.SqlClient;

namespace CapaDatos
{
    public class ContratoDatos
    {
        private Conexion conexion = new Conexion();

        public string Insertar(int idEvento, decimal montoTotal, string estado, string condiciones)
        {
            try
            {
                using (SqlConnection con = conexion.ObtenerConexion())
                {
                    string query = "INSERT INTO Contratos (IdEvento, MontoTotal, Estado, Condiciones) VALUES (@IdEvento, @MontoTotal, @Estado, @Condiciones)";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@IdEvento", idEvento);
                        cmd.Parameters.AddWithValue("@MontoTotal", montoTotal);
                        cmd.Parameters.AddWithValue("@Estado", estado);
                        cmd.Parameters.AddWithValue("@Condiciones", condiciones);
                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
                return "Contrato registrado exitosamente";
            }
            catch (Exception ex)
            {
                return "Error al insertar contrato: " + ex.Message;
            }
        }

        public string Actualizar(int idContrato, int idEvento, decimal montoTotal, string estado, string condiciones)
        {
            try
            {
                using (SqlConnection con = conexion.ObtenerConexion())
                {
                    string query = "UPDATE Contratos SET IdEvento = @IdEvento, MontoTotal = @MontoTotal, Estado = @Estado, Condiciones = @Condiciones WHERE IdContrato = @IdContrato";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@IdContrato", idContrato);
                        cmd.Parameters.AddWithValue("@IdEvento", idEvento);
                        cmd.Parameters.AddWithValue("@MontoTotal", montoTotal);
                        cmd.Parameters.AddWithValue("@Estado", estado);
                        cmd.Parameters.AddWithValue("@Condiciones", condiciones);
                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
                return "Contrato actualizado exitosamente";
            }
            catch (Exception ex)
            {
                return "Error al actualizar contrato: " + ex.Message;
            }
        }

        public string Eliminar(int idContrato)
        {
            try
            {
                using (SqlConnection con = conexion.ObtenerConexion())
                {
                    string query = "DELETE FROM Contratos WHERE IdContrato = @IdContrato";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@IdContrato", idContrato);
                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
                return "Contrato eliminado exitosamente";
            }
            catch (Exception ex)
            {
                return "Error al eliminar contrato: " + ex.Message;
            }
        }

        public DataTable Consultar()
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = conexion.ObtenerConexion())
                {
                    string query = "SELECT * FROM Contratos";
                    using (SqlDataAdapter da = new SqlDataAdapter(query, con))
                    {
                        con.Open();
                        da.Fill(dt);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al consultar contratos: " + ex.Message);
            }
            return dt;
        }

        public DataTable Buscar(string valor)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = conexion.ObtenerConexion())
                {
                    string query = "SELECT * FROM Contratos WHERE Estado LIKE @Valor OR Condiciones LIKE @Valor";
                    using (SqlDataAdapter da = new SqlDataAdapter(query, con))
                    {
                        da.SelectCommand.Parameters.AddWithValue("@Valor", "%" + valor + "%");
                        con.Open();
                        da.Fill(dt);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al buscar contratos: " + ex.Message);
            }
            return dt;
        }
    }
}
