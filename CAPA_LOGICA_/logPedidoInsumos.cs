using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using CAPA_DATOS_;
using CAPA_ENTDIDAD_;

namespace CAPA_LOGICA_
{
    public class logPedidoInsumos
    {
        private static readonly logPedidoInsumos _instancia = new logPedidoInsumos();
        public static logPedidoInsumos Instancia => _instancia;

        #region Consultas

        public DataTable ListarInsumosActivos()
        {
            return datPedidoInsumos.Instancia.ListarInsumosActivos();
        }

        public DataTable ListarInsumosBajoMinimoCocina()
        {
            return datPedidoInsumos.Instancia.ListarInsumosBajoMinimoCocina();
        }

        public List<entPedidoInsumos> ListarPedidosInsumos()
        {
            return datPedidoInsumos.Instancia.ListarPedidosInsumos();
        }

        // Pedidos que almacén aún puede atender
        public List<entPedidoInsumos> ListarPedidosPendientesSalida()
        {
            return datPedidoInsumos.Instancia.ListarPedidosPendientesSalida();
        }

        public List<entDetallePedidoInsumos> ListarDetallePedidoInsumos(int idPedidoInsumos)
        {
            if (idPedidoInsumos <= 0)
                throw new ArgumentException("Seleccione un pedido de insumos.");
            return datPedidoInsumos.Instancia.ListarDetallePedidoInsumos(idPedidoInsumos);
        }

        #endregion Consultas

        #region Pedido

        public int RegistrarPedidoInsumos(entPedidoInsumos ped)
        {
            if (ped == null) throw new ArgumentNullException(nameof(ped));
            if (ped.Detalles == null || ped.Detalles.Count == 0)
                throw new ArgumentException("Agregue al menos un insumo al pedido.");

            foreach (var d in ped.Detalles)
            {
                if (d.idInsumo <= 0)
                    throw new ArgumentException("Hay una línea del pedido sin insumo.");
                if (d.cantidadSolicitada <= 0)
                    throw new ArgumentException($"La cantidad de '{d.insumo}' debe ser mayor a cero.");
            }

            // UQ_DetPedInsumos: un insumo no puede repetirse en el mismo pedido
            if (ped.Detalles.GroupBy(d => d.idInsumo).Any(g => g.Count() > 1))
                throw new ArgumentException("Hay insumos repetidos en el pedido.");

            return datPedidoInsumos.Instancia.RegistrarPedidoInsumos(ped);
        }

        public void AnularPedidoInsumos(int idPedidoInsumos)
        {
            if (idPedidoInsumos <= 0)
                throw new ArgumentException("Seleccione un pedido de insumos.");

            if (!datPedidoInsumos.Instancia.AnularPedidoInsumos(idPedidoInsumos))
                throw new InvalidOperationException(
                    "Solo se puede anular un pedido pendiente que todavía no tenga salida de almacén.");
        }

        #endregion Pedido

        #region Salida

        public void MarcarDesabastecimiento(int idPedidoInsumos)
        {
            if (idPedidoInsumos <= 0)
                throw new ArgumentException("Seleccione un pedido de insumos pendiente.");

            datPedidoInsumos.Instancia.MarcarDesabastecimiento(idPedidoInsumos);
        }

        public int RegistrarSalidaInsumos(entSalidaInsumos sal)
        {
            if (sal == null) throw new ArgumentNullException(nameof(sal));
            if (sal.idPedidoInsumos <= 0) throw new ArgumentException("Seleccione un pedido de insumos pendiente.");
            if (sal.Detalles == null || sal.Detalles.Count == 0)
                throw new ArgumentException("No hay insumos para entregar.");

            foreach (var d in sal.Detalles)
            {
                if (d.idInsumo <= 0)
                    throw new ArgumentException("Hay una línea de la salida sin insumo.");
                if (d.cantidadEntregada <= 0)
                    throw new ArgumentException($"La cantidad entregada de '{d.insumo}' debe ser mayor a cero.");
            }

            // UQ_DetalleSalida: un insumo no puede repetirse en la misma salida
            if (sal.Detalles.GroupBy(d => d.idInsumo).Any(g => g.Count() > 1))
                throw new ArgumentException("Hay insumos repetidos en la salida.");

            // Pedido pendiente, no entregar más de lo solicitado y stock suficiente:
            // lo validan los procedimientos almacenados.
            return datPedidoInsumos.Instancia.RegistrarSalidaInsumos(sal);
        }

        #endregion Salida

        #region Nota

        public int RegistrarNotaInsumos(entNotaInsumos nota)
        {
            if (nota == null) throw new ArgumentNullException(nameof(nota));
            if (nota.idPedidoInsumos <= 0) throw new ArgumentException("Ingrese el pedido de insumos a vincular.");
            if (nota.Detalles == null || nota.Detalles.Count == 0)
                throw new ArgumentException("Ingrese las cantidades recibidas.");

            foreach (var d in nota.Detalles)
            {
                if (d.idInsumo <= 0)
                    throw new ArgumentException("Hay una línea de la nota sin insumo.");
                if (d.cantidadRecibida < 0)
                    throw new ArgumentException($"La cantidad recibida de '{d.insumo}' no puede ser negativa.");
            }

            // UQ_DetalleNota: un insumo no puede repetirse en la misma nota
            if (nota.Detalles.GroupBy(d => d.idInsumo).Any(g => g.Count() > 1))
                throw new ArgumentException("Hay insumos repetidos en la nota.");

            // Pedido pendiente, salida registrada y recibido <= entregado: lo validan los procedimientos.
            return datPedidoInsumos.Instancia.RegistrarNotaInsumos(nota);
        }

        #endregion Nota
    }
}
