using System;
using System.Data;
using System.Data.SqlClient;

namespace CapaDatos
{
    public class ReservacionDatos
    {
        private Conexion conexion = new Conexion();

        public string Insertar(int idEvento, string estado, string notas)
        {
            try
            {
                using (SqlConnection con = conexion.ObtenerConexion())
                {
                    string query = "INSERT INTO Reservaciones (IdEvento, Estado, Notas) VALUES (@IdEvento, @Estado, @Notas)";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@IdEvento", idEvento);
                        cmd.Parameters.AddWithValue("@Estado", estado);
                        cmd.Parameters.AddWithValue("@Notas", notas);
                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
                return "Reservacion registrada exitosamente";
            }
            catch (Exception ex)
            {
                return "Error al insertar reservacion: " + ex.Message;
            }
        }

        public string Actualizar(int idReservacion, int idEvento, string estado, string notas)
        {
            try
            {
                using (SqlConnection con = conexion.ObtenerConexion())
                {
                    string query = "UPDATE Reservaciones SET IdEvento = @IdEvento, Estado = @Estado, Notas = @Notas WHERE IdReservacion = @IdReservacion";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@IdReservacion", idReservacion);
                        cmd.Parameters.AddWithValue("@IdEvento", idEvento);
                        cmd.Parameters.AddWithValue("@Estado", estado);
                        cmd.Parameters.AddWithValue("@Notas", notas);
                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
                return "Reservacion actualizada exitosamente";
            }
            catch (Exception ex)
            {
                return "Error al actualizar reservacion: " + ex.Message;
            }
        }

        public string Eliminar(int idReservacion)
        {
            try
            {
                using (SqlConnection con = conexion.ObtenerConexion())
                {
                    string query = "DELETE FROM Reservaciones WHERE IdReservacion = @IdReservacion";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@IdReservacion", idReservacion);
                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
                return "Reservacion eliminada exitosamente";
            }
            catch (Exception ex)
            {
                return "Error al eliminar reservacion: " + ex.Message;
            }
        }

        public DataTable Consultar()
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = conexion.ObtenerConexion())
                {
                    string query = "SELECT * FROM Reservaciones";
                    using (SqlDataAdapter da = new SqlDataAdapter(query, con))
                    {
                        con.Open();
                        da.Fill(dt);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al consultar reservaciones: " + ex.Message);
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
                    string query = "SELECT * FROM Reservaciones WHERE Estado LIKE @Valor OR Notas LIKE @Valor";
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
                throw new Exception("Error al buscar reservaciones: " + ex.Message);
            }
            return dt;
        }
    }
}
