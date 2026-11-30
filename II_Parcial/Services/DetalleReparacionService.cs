using System;
using II_Parcial.Data;

namespace II_Parcial.Services
{
    public class DetalleReparacionService
    {
        private DetalleReparacionRepository repo = new DetalleReparacionRepository();

        public void AgregarDetalle(int reparacionId, string descripcion, DateTime fechaInicio, DateTime fechaFin) => repo.Insertar(reparacionId, descripcion, fechaInicio, fechaFin);
        public void ModificarDetalle(int id, int reparacionId, string descripcion, DateTime fechaInicio, DateTime fechaFin) => repo.Actualizar(id, reparacionId, descripcion, fechaInicio, fechaFin);
        public void BorrarDetalle(int id) => repo.Eliminar(id);
    }
}
