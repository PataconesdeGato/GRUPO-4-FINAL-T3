using System;
using CAPA_DATOS_;
using CAPA_ENTDIDAD_;

namespace CAPA_LOGICA_
{
    /// <summary>
    /// Lógica de negocio para el CORE de Salida de Insumos.
    /// </summary>
    public class logSalidaInsumos
    {
        private static readonly logSalidaInsumos _instancia = new logSalidaInsumos();
        public static logSalidaInsumos Instancia => _instancia;

        public void MarcarDesabastecimiento(int idPedidoInsumos)
        {
            if (idPedidoInsumos > 0)
                datSalidaInsumos.Instancia.MarcarDesabastecimiento(idPedidoInsumos);
        }

        public int RegistrarSalidaInsumos(entSalidaInsumos sal)
        {
            if (sal == null) throw new ArgumentNullException(nameof(sal));
            if (sal.idPedidoInsumos <= 0) throw new ArgumentException("Seleccione un pedido de insumos pendiente.");
            if (sal.Detalles == null || sal.Detalles.Count == 0)
                throw new ArgumentException("No hay insumos para entregar.");

            foreach (var d in sal.Detalles)
            {
                if (d.cantidadEntregada <= 0)
                    throw new ArgumentException($"La cantidad entregada de '{d.insumo}' debe ser mayor a cero.");
            }

            return datSalidaInsumos.Instancia.RegistrarSalidaInsumos(sal);
        }
    }
}
