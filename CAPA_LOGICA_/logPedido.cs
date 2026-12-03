using System;
using System.Data;
using CAPA_DATOS_;
using CAPA_ENTDIDAD_;

namespace CAPA_LOGICA_
{
    /// <summary>
    /// Lógica de negocio para el CORE de Venta a Pedido.
    /// </summary>
    public class logPedido
    {
        private static readonly logPedido _instancia = new logPedido();
        public static logPedido Instancia => _instancia;

        public DataTable ListarMesasLibres() => datPedido.Instancia.ListarMesasLibres();
        public DataTable ListarCartaProductos() => datPedido.Instancia.ListarCartaProductos();
        public DataTable ListarCategoriasProducto() => datPedido.Instancia.ListarCategoriasProducto();

        public int RegistrarYEnviarPedido(entPedido p, bool enviarACocina)
        {
            if (p == null) throw new ArgumentNullException(nameof(p));
            if (p.idMesa <= 0) throw new ArgumentException("Debe validar una reserva o seleccionar una mesa libre.");
            if (p.Detalles == null || p.Detalles.Count == 0)
                throw new ArgumentException("Debe agregar al menos un producto al pedido.");

            foreach (var d in p.Detalles)
            {
                if (d.cantidad <= 0)
                    throw new ArgumentException($"La cantidad del producto '{d.producto}' debe ser mayor a cero.");
            }

            return datPedido.Instancia.RegistrarYEnviarPedido(p, enviarACocina);
        }

        public bool AnularPedido(int idPedido)
        {
            if (idPedido <= 0) throw new ArgumentException("No hay un pedido registrado para anular.");
            return datPedido.Instancia.AnularPedido(idPedido);
        }
    }
}
