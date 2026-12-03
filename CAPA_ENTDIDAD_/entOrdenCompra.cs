using System;
using System.Collections.Generic;

namespace CAPA_ENTDIDAD_
{
    /// <summary>
    /// Entidad que representa una orden de compra de insumos a proveedor (core.OrdenCompra).
    /// </summary>
    public class entOrdenCompra
    {
        public int idOrdenCompra { get; set; }
        public DateTime fecha { get; set; }
        public DateTime? fechaEstimadaEntrega { get; set; }
        public int idProveedor { get; set; }
        public string proveedor { get; set; }
        public int idUsuario { get; set; }
        public decimal total { get; set; }
        public string estado { get; set; }
        public List<entDetalleOrdenCompra> Detalles { get; set; } = new List<entDetalleOrdenCompra>();
    }

    /// <summary>
    /// Detalle de insumos solicitados en una orden de compra (core.DetalleOrdenCompra).
    /// </summary>
    public class entDetalleOrdenCompra
    {
        public int idDetalleOrdenCompra { get; set; }
        public int idOrdenCompra { get; set; }
        public int idInsumo { get; set; }
        public string insumo { get; set; }
        public string unidadMedida { get; set; }
        public decimal cantidad { get; set; }
        public decimal precioUnitario { get; set; }
        public decimal cantidadRecibida { get; set; }
        public decimal importe => cantidad * precioUnitario;
    }
}
