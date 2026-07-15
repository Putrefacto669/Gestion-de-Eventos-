using System;
using System.Data;
using System.Data.SqlClient;

namespace CapaDatos
{
    public class ClienteDatos
    {
        private Conexion conexion = new Conexion();

        public string Insertar(string nombre, string telefono, string email, string direccion)
        {
            try
            {
                using (SqlConnection con = conexion.ObtenerConexion())
                {
                    string query = "INSERT INTO Clientes (Nombre, Telefono, Email, Direccion) VALUES (@Nombre, @Telefono, @Email, @Direccion)";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Nombre", nombre);
                        cmd.Parameters.AddWithValue("@Telefono", telefono);
                        cmd.Parameters.AddWithValue("@Email", email);
                        cmd.Parameters.AddWithValue("@Direccion", direccion);
                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
                return "Cliente registrado exitosamente";
            }
            catch (Exception ex)
            {
                return "Error al insertar cliente: " + ex.Message;
            }
        }

        public string Actualizar(int idCliente, string nombre, string telefono, string email, string direccion)
        {
            try
            {
                using (SqlConnection con = conexion.ObtenerConexion())
                {
                    string query = "UPDATE Clientes SET Nombre = @Nombre, Telefono = @Telefono, Email = @Email, Direccion = @Direccion WHERE IdCliente = @IdCliente";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@IdCliente", idCliente);
                        cmd.Parameters.AddWithValue("@Nombre", nombre);
                        cmd.Parameters.AddWithValue("@Telefono", telefono);
                        cmd.Parameters.AddWithValue("@Email", email);
                        cmd.Parameters.AddWithValue("@Direccion", direccion);
                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
                return "Cliente actualizado exitosamente";
            }
            catch (Exception ex)
            {
                return "Error al actualizar cliente: " + ex.Message;
            }
        }

        public string Eliminar(int idCliente)
        {
            try
            {
                using (SqlConnection con = conexion.ObtenerConexion())
                {
                    string query = "DELETE FROM Clientes WHERE IdCliente = @IdCliente";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@IdCliente", idCliente);
                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
                return "Cliente eliminado exitosamente";
            }
            catch (Exception ex)
            {
                return "Error al eliminar cliente: " + ex.Message;
            }
        }

        public DataTable Consultar()
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = conexion.ObtenerConexion())
                {
                    string query = "SELECT * FROM Clientes";
                    using (SqlDataAdapter da = new SqlDataAdapter(query, con))
                    {
                        con.Open();
                        da.Fill(dt);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al consultar clientes: " + ex.Message);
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
                    string query = "SELECT * FROM Clientes WHERE Nombre LIKE @Valor";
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
                throw new Exception("Error al buscar clientes: " + ex.Message);
            }
            return dt;
        }
    }
}
