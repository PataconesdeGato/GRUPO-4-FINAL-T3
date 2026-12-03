using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using CAPA_DATOS_;
using CAPA_ENTDIDAD_;

namespace CAPA_LOGICA_
{
    public class logReserva
    {
        #region singleton
        private static readonly logReserva _instancia = new logReserva();

        public static logReserva Instancia
        {
            get { return logReserva._instancia; }
        }
        #endregion singleton

        // El SP exige mínimo 60 minutos
        public const int DuracionMinimaMinutos = 60;

        #region metodos

        private static void ValidarRango(DateTime inicio, DateTime fin)
        {
            if (fin <= inicio)
                throw new Exception("La hora de fin debe ser posterior a la hora de inicio.");
            if ((fin - inicio).TotalMinutes < DuracionMinimaMinutos)
                throw new Exception("La reserva debe durar como mínimo 1 hora.");
            if (fin <= DateTime.Now)
                throw new Exception("El horario seleccionado ya pasó.");
        }

        public List<entMesaEstado> ListarEstadoMesasHoy(DateTime? fecha = null)
        {
            return datReserva.Instancia.ListarEstadoMesasHoy(fecha);
        }

        public List<entReservaMesaDia> ListarReservasPorMesaYFecha(int idMesa, DateTime? fecha = null)
        {
            if (idMesa <= 0)
                throw new Exception("Mesa no válida.");

            return datReserva.Instancia.ListarReservasPorMesaYFecha(idMesa, fecha);
        }

        // Mesas libres durante todo el rango [inicio, fin)
        public List<entMesas> ListarMesasDisponibles(DateTime inicio, DateTime fin)
        {
            ValidarRango(inicio, fin);
            return datReserva.Instancia.ListarMesasDisponibles(inicio, fin);
        }

        public int SumarCapacidad(IEnumerable<entMesas> mesasSeleccionadas)
        {
            return mesasSeleccionadas == null ? 0 : mesasSeleccionadas.Sum(m => m.Capacidad);
        }

        // La presentación llena: IdCliente, NumeroComensales, FechaHoraInicio,
        // FechaHoraFin e IdsMesas. Completa IdReserva y CodigoVale.
        public entReserva RegistrarReserva(entReserva res)
        {
            if (res == null)
                throw new Exception("No hay datos de reserva.");
            if (res.IdCliente <= 0)
                throw new Exception("Debe seleccionar un cliente.");
            if (res.NumeroComensales <= 0)
                throw new Exception("El número de comensales debe ser mayor a 0.");
            if (res.IdsMesas == null || res.IdsMesas.Count == 0)
                throw new Exception("Debe seleccionar al menos una mesa.");

            ValidarRango(res.FechaHoraInicio, res.FechaHoraFin);
            res.IdsMesas = res.IdsMesas.Distinct().ToList();

            bool registrada = datReserva.Instancia.RegistrarReserva(res);
            if (!registrada)
                throw new Exception("No se pudo registrar la reserva.");

            return res;
        }

        public void MarcarLlegada(int idReserva)
        {
            if (idReserva <= 0)
                throw new Exception("Reserva no válida.");

            datReserva.Instancia.MarcarLlegada(idReserva);
        }

        public void AnularReserva(int idReserva)
        {
            if (idReserva <= 0)
                throw new Exception("Reserva no válida.");

            datReserva.Instancia.AnularReserva(idReserva);
        }

        public DataRow ValidarReservaPorCodigoParaVenta(string codigoVale)
        {
            if (string.IsNullOrWhiteSpace(codigoVale))
                throw new ArgumentException("Ingrese el código de vale de la reserva.");
            DataRow row = datReserva.Instancia.BuscarReservaPorCodigoParaVenta(codigoVale);
            if (row == null)
                throw new Exception("No se encontró ninguna reserva con ese código de vale.");
            string estado = row["estado"].ToString();
            if (estado != "Registrada")
                throw new Exception($"La reserva {codigoVale} no está vigente (estado actual: {estado}).");
            return row;
        }

        #endregion metodos
    }
}
