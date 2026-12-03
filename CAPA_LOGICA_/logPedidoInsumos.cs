using System;
using System.Collections.Generic;
using System.Data;
using CAPA_DATOS_;
using CAPA_ENTDIDAD_;

namespace CAPA_LOGICA_
{
    /// <summary>
    /// Lógica de negocio para Pedidos/Solicitudes de Insumos y Notas de Insumos.
    /// </summary>
    public class logPedidoInsumos
    {
        private static readonly logPedidoInsumos _instancia = new logPedidoInsumos();
        public static logPedidoInsumos Instancia => _instancia;

        public DataTable ListarInsumosActivos() => datPedidoInsumos.Instancia.ListarInsumosActivos();
        public DataTable ListarInsumosBajoMinimoCocina() => datPedidoInsumos.Instancia.ListarInsumosBajoMinimoCocina();
        public List<entPedidoInsumos> ListarPedidosInsumos() => datPedidoInsumos.Instancia.ListarPedidosInsumos();
        public List<entDetallePedidoInsumos> ListarDetallePedidoInsumos(int idPedidoInsumos) => datPedidoInsumos.Instancia.ListarDetallePedidoInsumos(idPedidoInsumos);

        public int RegistrarPedidoInsumos(entPedidoInsumos ped)
        {
            if (ped == null) throw new ArgumentNullException(nameof(ped));
            if (ped.Detalles == null || ped.Detalles.Count == 0)
                throw new ArgumentException("Debe agregar al menos un insumo al pedido.");

            foreach (var d in ped.Detalles)
            {
                if (d.cantidadSolicitada <= 0)
                    throw new ArgumentException($"La cantidad solicitada de '{d.insumo}' debe ser mayor a cero.");
            }

            return datPedidoInsumos.Instancia.RegistrarPedidoInsumos(ped);
        }

        public bool AnularPedidoInsumos(int idPedidoInsumos)
        {
            if (idPedidoInsumos <= 0) throw new ArgumentException("Seleccione un pedido válido.");
            return datPedidoInsumos.Instancia.AnularPedidoInsumos(idPedidoInsumos);
        }

        public int RegistrarNotaInsumos(entNotaInsumos nota)
        {
            if (nota == null) throw new ArgumentNullException(nameof(nota));
            if (nota.idPedidoInsumos <= 0) throw new ArgumentException("Debe vincular un pedido de insumos válido.");
            if (nota.Detalles == null || nota.Detalles.Count == 0)
                throw new ArgumentException("No hay detalle de insumos para registrar.");

            foreach (var d in nota.Detalles)
            {
                if (d.cantidadRecibida < 0)
                    throw new ArgumentException($"La cantidad recibida de '{d.insumo}' no puede ser negativa.");
            }

            return datPedidoInsumos.Instancia.RegistrarNotaInsumos(nota);
        }
    }
}
