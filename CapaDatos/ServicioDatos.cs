using System;
using System.Data;
using System.Data.SqlClient;

namespace CapaDatos
{
    public class ServicioDatos
    {
        private Conexion conexion = new Conexion();

        public string Insertar(string nombreServicio, string descripcion, decimal precio)
        {
            try
            {
                using (SqlConnection con = conexion.ObtenerConexion())
                {
                    string query = "INSERT INTO Servicios (NombreServicio, Descripcion, Precio) VALUES (@NombreServicio, @Descripcion, @Precio)";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@NombreServicio", nombreServicio);
                        cmd.Parameters.AddWithValue("@Descripcion", descripcion);
                        cmd.Parameters.AddWithValue("@Precio", precio);
                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
                return "Servicio registrado exitosamente";
            }
            catch (Exception ex)
            {
                return "Error al insertar servicio: " + ex.Message;
            }
        }

        public string Actualizar(int idServicio, string nombreServicio, string descripcion, decimal precio)
        {
            try
            {
                using (SqlConnection con = conexion.ObtenerConexion())
                {
                    string query = "UPDATE Servicios SET NombreServicio = @NombreServicio, Descripcion = @Descripcion, Precio = @Precio WHERE IdServicio = @IdServicio";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@IdServicio", idServicio);
                        cmd.Parameters.AddWithValue("@NombreServicio", nombreServicio);
                        cmd.Parameters.AddWithValue("@Descripcion", descripcion);
                        cmd.Parameters.AddWithValue("@Precio", precio);
                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
                return "Servicio actualizado exitosamente";
            }
            catch (Exception ex)
            {
                return "Error al actualizar servicio: " + ex.Message;
            }
        }

        public string Eliminar(int idServicio)
        {
            try
            {
                using (SqlConnection con = conexion.ObtenerConexion())
                {
                    string query = "DELETE FROM Servicios WHERE IdServicio = @IdServicio";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@IdServicio", idServicio);
                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
                return "Servicio eliminado exitosamente";
            }
            catch (Exception ex)
            {
                return "Error al eliminar servicio: " + ex.Message;
            }
        }

        public DataTable Consultar()
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = conexion.ObtenerConexion())
                {
                    string query = "SELECT * FROM Servicios";
                    using (SqlDataAdapter da = new SqlDataAdapter(query, con))
                    {
                        con.Open();
                        da.Fill(dt);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al consultar servicios: " + ex.Message);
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
                    string query = "SELECT * FROM Servicios WHERE NombreServicio LIKE @Valor";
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
                throw new Exception("Error al buscar servicios: " + ex.Message);
            }
            return dt;
        }
    }
}
