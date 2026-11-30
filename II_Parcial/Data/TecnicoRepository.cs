using System.Data.SqlClient;

namespace II_Parcial.Data
{
    public class TecnicoRepository
    {
        private string conexionString = ConexionDb.Cadena;

        public void Insertar(string nombre, string especialidad)
        {
            using (SqlConnection conn = new SqlConnection(conexionString))
            {
                string query = "INSERT INTO Tecnicos (Nombre, Especialidad) VALUES (@Nombre, @Especialidad)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Nombre", nombre);
                cmd.Parameters.AddWithValue("@Especialidad", especialidad);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Actualizar(int id, string nombre, string especialidad)
        {
            using (SqlConnection conn = new SqlConnection(conexionString))
            {
                string query = "UPDATE Tecnicos SET Nombre = @Nombre, Especialidad = @Especialidad WHERE TecnicoID = @ID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ID", id);
                cmd.Parameters.AddWithValue("@Nombre", nombre);
                cmd.Parameters.AddWithValue("@Especialidad", especialidad);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Eliminar(int id)
        {
            using (SqlConnection conn = new SqlConnection(conexionString))
            {
                string query = "DELETE FROM Tecnicos WHERE TecnicoID = @ID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ID", id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
