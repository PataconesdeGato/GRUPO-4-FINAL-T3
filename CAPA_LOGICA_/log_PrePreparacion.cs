using System;
using System.Collections.Generic;
using CAPA_ENTDIDAD_;
using CAPA_DATOS_;

namespace CAPA_LOGICA_
{
    public class log_PrePreparacion
    {
        private static readonly log_PrePreparacion _instancia = new log_PrePreparacion();
        public static log_PrePreparacion Instancia
        {
            get { return log_PrePreparacion._instancia; }
        }

        public List<ent_PrePreparacion> ListarPrePreparacion()
        {
            return dat_PrePreparacion.Instancia.ListarPrePreparacion();
        }

        public void RegistrarPrePreparacion(ent_PrePreparacion pre)
        {
            if (pre.idInsumo <= 0)
                throw new Exception("Debe seleccionar un insumo válido.");
            if (pre.cantidad <= 0)
                throw new Exception("La cantidad debe ser mayor a cero.");
            if (pre.idUsuario <= 0)
                throw new Exception("Debe seleccionar un usuario responsable.");

            dat_PrePreparacion.Instancia.RegistrarPrePreparacion(pre);
        }

        public void CambiarEstadoPrePreparacion(int idPrePreparacion, string nuevoEstado)
        {
            if (idPrePreparacion <= 0)
                throw new Exception("Seleccione una fila de la tabla primero.");
            if (string.IsNullOrWhiteSpace(nuevoEstado))
                throw new Exception("Seleccione un estado válido.");

            dat_PrePreparacion.Instancia.CambiarEstadoPrePreparacion(idPrePreparacion, nuevoEstado);
        }
    }
}