using System.Data.SqlClient;

namespace II_Parcial.Data
{
    public class UsuarioRepository
    {
        private string conexionString = ConexionDb.Cadena;

        public void Insertar(string nombre, string correo, string telefono)
        {
            using (SqlConnection conn = new SqlConnection(conexionString))
            {
                string query = "INSERT INTO Usuarios (Nombre, CorreoElectronico, Telefono) VALUES (@Nombre, @Correo, @Telefono)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Nombre", nombre);
                cmd.Parameters.AddWithValue("@Correo", correo);
                cmd.Parameters.AddWithValue("@Telefono", telefono);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Actualizar(int id, string nombre, string correo, string telefono)
        {
            using (SqlConnection conn = new SqlConnection(conexionString))
            {
                string query = "UPDATE Usuarios SET Nombre = @Nombre, CorreoElectronico = @Correo, Telefono = @Telefono WHERE UsuarioID = @ID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ID", id);
                cmd.Parameters.AddWithValue("@Nombre", nombre);
                cmd.Parameters.AddWithValue("@Correo", correo);
                cmd.Parameters.AddWithValue("@Telefono", telefono);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Eliminar(int id)
        {
            using (SqlConnection conn = new SqlConnection(conexionString))
            {
                string query = "DELETE FROM Usuarios WHERE UsuarioID = @ID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ID", id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}