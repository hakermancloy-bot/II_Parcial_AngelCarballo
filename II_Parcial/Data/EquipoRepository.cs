using System;
using System.Data.SqlClient;

namespace II_Parcial.Data
{
    public class EquipoRepository
    {
        
        private string conexionString = "Server=localhost;Database=SistemaReparacionesDB;Trusted_Connection=True;";

        // AGREGAR EQUIPO
        public void Insertar(string tipoEquipo, string modelo, int usuarioId)
        {
            using (SqlConnection conn = new SqlConnection(conexionString))
            {
                string query = "INSERT INTO Equipos (TipoEquipo, Modelo, UsuarioID) VALUES (@Tipo, @Modelo, @UsuarioID)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Tipo", tipoEquipo);
                cmd.Parameters.AddWithValue("@Modelo", modelo);
                cmd.Parameters.AddWithValue("@UsuarioID", usuarioId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // MODIFICAR EQUIPO
        public void Actualizar(int id, string tipoEquipo, string modelo, int usuarioId)
        {
            using (SqlConnection conn = new SqlConnection(conexionString))
            {
                string query = "UPDATE Equipos SET TipoEquipo = @Tipo, Modelo = @Modelo, UsuarioID = @UsuarioID WHERE EquipoID = @ID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ID", id);
                cmd.Parameters.AddWithValue("@Tipo", tipoEquipo);
                cmd.Parameters.AddWithValue("@Modelo", modelo);
                cmd.Parameters.AddWithValue("@UsuarioID", usuarioId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // BORRAR EQUIPO
        public void Eliminar(int id)
        {
            using (SqlConnection conn = new SqlConnection(conexionString))
            {
                string query = "DELETE FROM Equipos WHERE EquipoID = @ID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ID", id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
