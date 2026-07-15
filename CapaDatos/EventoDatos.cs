using System;
using System.Data;
using System.Data.SqlClient;

namespace CapaDatos
{
    public class EventoDatos
    {
        private Conexion conexion = new Conexion();

        public string Insertar(int idCliente, string tipoEvento, DateTime fechaEvento, string horaInicio, string horaFin, string lugar, string descripcion, string estado)
        {
            try
            {
                using (SqlConnection con = conexion.ObtenerConexion())
                {
                    string query = "INSERT INTO Eventos (IdCliente, TipoEvento, FechaEvento, HoraInicio, HoraFin, Lugar, Descripcion, Estado) VALUES (@IdCliente, @TipoEvento, @FechaEvento, @HoraInicio, @HoraFin, @Lugar, @Descripcion, @Estado)";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@IdCliente", idCliente);
                        cmd.Parameters.AddWithValue("@TipoEvento", tipoEvento);
                        cmd.Parameters.AddWithValue("@FechaEvento", fechaEvento);
                        cmd.Parameters.AddWithValue("@HoraInicio", horaInicio);
                        cmd.Parameters.AddWithValue("@HoraFin", horaFin);
                        cmd.Parameters.AddWithValue("@Lugar", lugar);
                        cmd.Parameters.AddWithValue("@Descripcion", descripcion);
                        cmd.Parameters.AddWithValue("@Estado", estado);
                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
                return "Evento registrado exitosamente";
            }
            catch (Exception ex)
            {
                return "Error al insertar evento: " + ex.Message;
            }
        }

        public string Actualizar(int idEvento, int idCliente, string tipoEvento, DateTime fechaEvento, string horaInicio, string horaFin, string lugar, string descripcion, string estado)
        {
            try
            {
                using (SqlConnection con = conexion.ObtenerConexion())
                {
                    string query = "UPDATE Eventos SET IdCliente = @IdCliente, TipoEvento = @TipoEvento, FechaEvento = @FechaEvento, HoraInicio = @HoraInicio, HoraFin = @HoraFin, Lugar = @Lugar, Descripcion = @Descripcion, Estado = @Estado WHERE IdEvento = @IdEvento";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@IdEvento", idEvento);
                        cmd.Parameters.AddWithValue("@IdCliente", idCliente);
                        cmd.Parameters.AddWithValue("@TipoEvento", tipoEvento);
                        cmd.Parameters.AddWithValue("@FechaEvento", fechaEvento);
                        cmd.Parameters.AddWithValue("@HoraInicio", horaInicio);
                        cmd.Parameters.AddWithValue("@HoraFin", horaFin);
                        cmd.Parameters.AddWithValue("@Lugar", lugar);
                        cmd.Parameters.AddWithValue("@Descripcion", descripcion);
                        cmd.Parameters.AddWithValue("@Estado", estado);
                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
                return "Evento actualizado exitosamente";
            }
            catch (Exception ex)
            {
                return "Error al actualizar evento: " + ex.Message;
            }
        }

        public string Eliminar(int idEvento)
        {
            try
            {
                using (SqlConnection con = conexion.ObtenerConexion())
                {
                    string query = "DELETE FROM Eventos WHERE IdEvento = @IdEvento";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@IdEvento", idEvento);
                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
                return "Evento eliminado exitosamente";
            }
            catch (Exception ex)
            {
                return "Error al eliminar evento: " + ex.Message;
            }
        }

        public DataTable Consultar()
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = conexion.ObtenerConexion())
                {
                    string query = "SELECT * FROM Eventos";
                    using (SqlDataAdapter da = new SqlDataAdapter(query, con))
                    {
                        con.Open();
                        da.Fill(dt);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al consultar eventos: " + ex.Message);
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
                    string query = "SELECT * FROM Eventos WHERE TipoEvento LIKE @Valor OR Lugar LIKE @Valor";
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
                throw new Exception("Error al buscar eventos: " + ex.Message);
            }
            return dt;
        }
    }
}
