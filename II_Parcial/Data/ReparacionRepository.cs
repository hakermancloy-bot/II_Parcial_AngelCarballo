using System;
using System.Data.SqlClient;

namespace II_Parcial.Data
{
    public class ReparacionRepository
    {
        private string conexionString = ConexionDb.Cadena;

        public void Insertar(int equipoId, DateTime fechaSolicitud, string estado)
        {
            using (SqlConnection conn = new SqlConnection(conexionString))
            {
                string query = "INSERT INTO Reparaciones (EquipoID, FechaSolicitud, Estado) VALUES (@EquipoID, @FechaSolicitud, @Estado)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@EquipoID", equipoId);
                cmd.Parameters.AddWithValue("@FechaSolicitud", fechaSolicitud);
                cmd.Parameters.AddWithValue("@Estado", estado);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Actualizar(int id, int equipoId, DateTime fechaSolicitud, string estado)
        {
            using (SqlConnection conn = new SqlConnection(conexionString))
            {
                string query = "UPDATE Reparaciones SET EquipoID = @EquipoID, FechaSolicitud = @FechaSolicitud, Estado = @Estado WHERE ReparacionID = @ID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ID", id);
                cmd.Parameters.AddWithValue("@EquipoID", equipoId);
                cmd.Parameters.AddWithValue("@FechaSolicitud", fechaSolicitud);
                cmd.Parameters.AddWithValue("@Estado", estado);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Eliminar(int id)
        {
            using (SqlConnection conn = new SqlConnection(conexionString))
            {
                string query = "DELETE FROM Reparaciones WHERE ReparacionID = @ID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ID", id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}