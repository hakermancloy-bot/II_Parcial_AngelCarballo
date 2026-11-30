using System;
using System.Data.SqlClient;

namespace II_Parcial.Data
{
    public class AsignacionRepository
    {
        private string conexionString = ConexionDb.Cadena;

        public void Insertar(int reparacionId, int tecnicoId, DateTime fechaAsignacion)
        {
            using (SqlConnection conn = new SqlConnection(conexionString))
            {
                string query = "INSERT INTO Asignaciones (ReparacionID, TecnicoID, FechaAsignacion) VALUES (@ReparacionID, @TecnicoID, @FechaAsignacion)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ReparacionID", reparacionId);
                cmd.Parameters.AddWithValue("@TecnicoID", tecnicoId);
                cmd.Parameters.AddWithValue("@FechaAsignacion", fechaAsignacion);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Actualizar(int id, int reparacionId, int tecnicoId, DateTime fechaAsignacion)
        {
            using (SqlConnection conn = new SqlConnection(conexionString))
            {
                string query = "UPDATE Asignaciones SET ReparacionID = @ReparacionID, TecnicoID = @TecnicoID, FechaAsignacion = @FechaAsignacion WHERE AsignacionID = @ID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ID", id);
                cmd.Parameters.AddWithValue("@ReparacionID", reparacionId);
                cmd.Parameters.AddWithValue("@TecnicoID", tecnicoId);
                cmd.Parameters.AddWithValue("@FechaAsignacion", fechaAsignacion);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Eliminar(int id)
        {
            using (SqlConnection conn = new SqlConnection(conexionString))
            {
                string query = "DELETE FROM Asignaciones WHERE AsignacionID = @ID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ID", id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
