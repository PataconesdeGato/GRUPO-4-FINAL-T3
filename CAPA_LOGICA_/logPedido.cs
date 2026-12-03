using CAPA_ENTDIDAD_;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CAPA_LOGICA_
{
    public class logPedido
    {
        // Simula validación de reserva vigente (conecta a BD según tu esquema)
        public bool ValidarReserva(string codigoReserva, out int idReserva, out int idMesa, out int? idCliente, out string infoReserva)
        {
            idReserva = 0;
            idMesa = 0;
            idCliente = null;
            infoReserva = string.Empty;

            if (string.IsNullOrWhiteSpace(codigoReserva))
                return false;

            // Ejemplo de prueba: "VAL-0047" -> Mesa 4
            if (codigoReserva.Trim().Equals("VAL-0047", StringComparison.OrdinalIgnoreCase))
            {
                idReserva = 47;
                idMesa = 4;
                idCliente = 1;
                infoReserva = "Reserva vigente · Mesa 4";
                return true;
            }

            return false;
        }

        // Graba pedido y notifica a cocina (reemplazar por llamada a CAPA_DATOS_)
        public bool RegistrarPedido(entPedido pedido, out string mensaje)
        {
            if (pedido == null || pedido.Detalles.Count == 0)
            {
                mensaje = "Debe agregar al menos un producto al pedido.";
                return false;
            }

            if (pedido.IdMesa <= 0)
            {
                mensaje = "Debe validar una reserva o seleccionar una mesa libre.";
                return false;
            }

            pedido.FechaRegistro = DateTime.Now;
            pedido.Estado = "Enviado a cocina";
            mensaje = $"Pedido #{pedido.IdPedido} grabado y notificado a cocina.";
            return true;
        }
    }
}
