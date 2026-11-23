using II_Parcial.Data;

namespace II_Parcial.Services {
    public class UsuarioService {
        private UsuarioRepository repo = new UsuarioRepository();

        // Registrar / Agregar Usuario
        public void AgregarUsuario(string nombre, string correo, string telefono) {
            repo.Insertar(nombre, correo, telefono);
        }

        // Modificar Usuario
        public void ModificarUsuario(int id, string nombre, string correo, string telefono) {
            repo.Actualizar(id, nombre, correo, telefono);
        }

        // Borrar Usuario
        public void BorrarUsuario(int id) {
            repo.Eliminar(id);
        }
    }
}
