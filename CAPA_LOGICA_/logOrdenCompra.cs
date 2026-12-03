using System;
using System.Collections.Generic;
using System.Data;
using CAPA_DATOS_;
using CAPA_ENTDIDAD_;

namespace CAPA_LOGICA_
{
    /// <summary>
    /// Lógica de negocio para el CORE de Órdenes de Compra (Abastecimiento).
    /// </summary>
    public class logOrdenCompra
    {
        private static readonly logOrdenCompra _instancia = new logOrdenCompra();
        public static logOrdenCompra Instancia => _instancia;

        public DataTable ListarInsumosBajoMinimo() => datOrdenCompra.Instancia.ListarInsumosBajoMinimo();
        public List<entOrdenCompra> ListarOrdenesCompra() => datOrdenCompra.Instancia.ListarOrdenesCompra();
        public List<entDetalleOrdenCompra> ListarDetalleOrdenCompra(int idOrdenCompra) => datOrdenCompra.Instancia.ListarDetalleOrdenCompra(idOrdenCompra);

        public int RegistrarOrdenCompra(entOrdenCompra oc)
        {
            if (oc == null) throw new ArgumentNullException(nameof(oc));
            if (oc.idProveedor <= 0) throw new ArgumentException("Debe seleccionar un proveedor activo.");
            if (oc.Detalles == null || oc.Detalles.Count == 0)
                throw new ArgumentException("Debe incluir al menos un insumo en la orden de compra.");

            decimal total = 0;
            foreach (var d in oc.Detalles)
            {
                if (d.cantidad <= 0)
                    throw new ArgumentException($"La cantidad del insumo '{d.insumo}' debe ser mayor a cero.");
                if (d.precioUnitario < 0)
                    throw new ArgumentException($"El precio unitario de '{d.insumo}' no puede ser negativo.");
                total += d.importe;
            }
            oc.total = total;

            return datOrdenCompra.Instancia.RegistrarOrdenCompra(oc);
        }

        public bool AnularOrdenCompra(int idOrdenCompra)
        {
            if (idOrdenCompra <= 0) throw new ArgumentException("Seleccione una orden de compra válida.");
            return datOrdenCompra.Instancia.AnularOrdenCompra(idOrdenCompra);
        }
    }
}
