using System;
using System.Collections.Generic;

namespace CAPA_ENTDIDAD_
{
    /// <summary>
    /// Entidad que representa un pedido de cliente en salón (core.Pedido).
    /// </summary>
    public class entPedido
    {
        public int idPedido { get; set; }
        public DateTime fecha { get; set; }
        public DateTime? fechaEnvio { get; set; }
        public int idMesa { get; set; }
        public int numeroMesa { get; set; }
        public int? idReserva { get; set; }
        public int? idCliente { get; set; }
        public string cliente { get; set; }
        public int idUsuario { get; set; }
        public string estado { get; set; }
        public List<entDetallePedido> Detalles { get; set; } = new List<entDetallePedido>();
    }

    /// <summary>
    /// Detalle de productos solicitados en un pedido (core.DetallePedido).
    /// </summary>
    public class entDetallePedido
    {
        public int idDetallePedido { get; set; }
        public int idPedido { get; set; }
        public int idProducto { get; set; }
        public string producto { get; set; }
        public int cantidad { get; set; }
        public decimal precioUnitario { get; set; }
        public string modificacion { get; set; }
        public decimal subtotal => cantidad * precioUnitario;
    }
}
