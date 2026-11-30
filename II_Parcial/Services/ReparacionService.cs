using System;
using II_Parcial.Data;

namespace II_Parcial.Services
{
    public class ReparacionService
    {
        private ReparacionRepository repo = new ReparacionRepository();

        public void AgregarReparacion(int equipoId, DateTime fechaSolicitud, string estado) => repo.Insertar(equipoId, fechaSolicitud, estado);
        public void ModificarReparacion(int id, int equipoId, DateTime fechaSolicitud, string estado) => repo.Actualizar(id, equipoId, fechaSolicitud, estado);
        public void BorrarReparacion(int id) => repo.Eliminar(id);
    }
}
