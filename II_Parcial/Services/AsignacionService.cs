using System;
using II_Parcial.Data;

namespace II_Parcial.Services
{
    public class AsignacionService
    {
        private AsignacionRepository repo = new AsignacionRepository();

        public void AgregarAsignacion(int reparacionId, int tecnicoId, DateTime fechaAsignacion) => repo.Insertar(reparacionId, tecnicoId, fechaAsignacion);
        public void ModificarAsignacion(int id, int reparacionId, int tecnicoId, DateTime fechaAsignacion) => repo.Actualizar(id, reparacionId, tecnicoId, fechaAsignacion);
        public void BorrarAsignacion(int id) => repo.Eliminar(id);
    }
}