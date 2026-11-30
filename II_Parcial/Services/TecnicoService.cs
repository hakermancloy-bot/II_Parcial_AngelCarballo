using II_Parcial.Data;

namespace II_Parcial.Services
{
    public class TecnicoService
    {
        private TecnicoRepository repo = new TecnicoRepository();

        public void AgregarTecnico(string nombre, string especialidad) => repo.Insertar(nombre, especialidad);
        public void ModificarTecnico(int id, string nombre, string especialidad) => repo.Actualizar(id, nombre, especialidad);
        public void BorrarTecnico(int id) => repo.Eliminar(id);
    }
}
