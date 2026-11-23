using II_Parcial.Data;

namespace II_Parcial.Services
{
    public class EquipoService
    {
        private EquipoRepository repo = new EquipoRepository();

        // Registrar / Agregar Equipo
        public void AgregarEquipo(string tipoEquipo, string modelo, int usuarioId)
        {
            repo.Insertar(tipoEquipo, modelo, usuarioId);
        }

        // Modificar Equipo
        public void ModificarEquipo(int id, string tipoEquipo, string modelo, int usuarioId)
        {
            repo.Actualizar(id, tipoEquipo, modelo, usuarioId);
        }

        // Borrar Equipo
        public void BorrarEquipo(int id)
        {
            repo.Eliminar(id);
        }
    }
}
