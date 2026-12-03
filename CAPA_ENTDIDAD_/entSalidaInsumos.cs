using System;
using System.Collections.Generic;

namespace CAPA_ENTDIDAD_
{
    /// <summary>
    /// Pedido o solicitud de insumos de Cocina hacia Almacén (core.PedidoInsumos).
    /// </summary>
    public class entPedidoInsumos
    {
        public int idPedidoInsumos { get; set; }
        public DateTime fecha { get; set; }
        public int idUsuario { get; set; }
        public string usuario { get; set; }
        public int? idOrdenCompra { get; set; }
        public string estado { get; set; }
        public List<entDetallePedidoInsumos> Detalles { get; set; } = new List<entDetallePedidoInsumos>();
    }

    public class entDetallePedidoInsumos
    {
        public int idDetallePedidoInsumos { get; set; }
        public int idPedidoInsumos { get; set; }
        public int idInsumo { get; set; }
        public string insumo { get; set; }
        public string unidadMedida { get; set; }
        public decimal stockAlmacen { get; set; }
        public decimal cantidadSolicitada { get; set; }
    }

    /// <summary>
    /// Salida de insumos desde Almacén hacia Cocina (core.SalidaInsumos).
    /// </summary>
    public class entSalidaInsumos
    {
        public int idSalidaInsumos { get; set; }
        public int idPedidoInsumos { get; set; }
        public DateTime fecha { get; set; }
        public int idUsuario { get; set; }
        public List<entDetalleSalida> Detalles { get; set; } = new List<entDetalleSalida>();
    }

    public class entDetalleSalida
    {
        public int idDetalleSalida { get; set; }
        public int idSalidaInsumos { get; set; }
        public int idInsumo { get; set; }
        public string insumo { get; set; }
        public decimal cantidadEntregada { get; set; }
    }

    /// <summary>
    /// Nota de recepción de insumos en Cocina (core.NotaInsumos).
    /// </summary>
    public class entNotaInsumos
    {
        public int idNotaInsumos { get; set; }
        public int idPedidoInsumos { get; set; }
        public DateTime fecha { get; set; }
        public int idUsuario { get; set; }
        public string estado { get; set; }
        public List<entDetalleNotaInsumos> Detalles { get; set; } = new List<entDetalleNotaInsumos>();
    }

    public class entDetalleNotaInsumos
    {
        public int idDetalleNota { get; set; }
        public int idNotaInsumos { get; set; }
        public int idInsumo { get; set; }
        public string insumo { get; set; }
        public decimal cantidadRecibida { get; set; }
    }
}
