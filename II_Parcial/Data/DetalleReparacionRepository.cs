using System;
using System.Data.SqlClient;

namespace II_Parcial.Data
{
    public class DetalleReparacionRepository
    {
        private string conexionString = ConexionDb.Cadena;

        public void Insertar(int reparacionId, string descripcion, DateTime fechaInicio, DateTime fechaFin)
        {
            using (SqlConnection conn = new SqlConnection(conexionString))
            {
                string query = "INSERT INTO DetallesReparacion (ReparacionID, Descripcion, FechaInicio, FechaFin) VALUES (@ReparacionID, @Descripcion, @FechaInicio, @FechaFin)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ReparacionID", reparacionId);
                cmd.Parameters.AddWithValue("@Descripcion", descripcion);
                cmd.Parameters.AddWithValue("@FechaInicio", fechaInicio);
                cmd.Parameters.AddWithValue("@FechaFin", fechaFin);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Actualizar(int id, int reparacionId, string descripcion, DateTime fechaInicio, DateTime fechaFin)
        {
            using (SqlConnection conn = new SqlConnection(conexionString))
            {
                string query = "UPDATE DetallesReparacion SET ReparacionID = @ReparacionID, Descripcion = @Descripcion, FechaInicio = @FechaInicio, FechaFin = @FechaFin WHERE DetalleID = @ID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ID", id);
                cmd.Parameters.AddWithValue("@ReparacionID", reparacionId);
                cmd.Parameters.AddWithValue("@Descripcion", descripcion);
                cmd.Parameters.AddWithValue("@FechaInicio", fechaInicio);
                cmd.Parameters.AddWithValue("@FechaFin", fechaFin);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Eliminar(int id)
        {
            using (SqlConnection conn = new SqlConnection(conexionString))
            {
                string query = "DELETE FROM DetallesReparacion WHERE DetalleID = @ID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ID", id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
