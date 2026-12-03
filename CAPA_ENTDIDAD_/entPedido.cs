using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CAPA_ENTDIDAD_
{
    public class entPedido
    {
        public int IdPedido { get; set; }
        public int? IdReserva { get; set; }
        public int IdMesa { get; set; }
        public int? IdCliente { get; set; }
        public int IdMesero { get; set; }
        public DateTime FechaRegistro { get; set; }
        public string Estado { get; set; } // "Registrado" / "Enviado a cocina"
        public decimal Total { get; set; }
        public List<entDetallePedido> Detalles { get; set; } = new List<entDetallePedido>();
    }

    public class entDetallePedido
    {
        public int IdProducto { get; set; }
        public string NombreProducto { get; set; }
        public string Categoria { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public string Modificacion { get; set; }
        public decimal Subtotal => Cantidad * PrecioUnitario;
    }
}
