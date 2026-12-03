using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CAPA_ENTDIDAD_
{
    public class entReservaMesaDia
    {
        public int IdReserva { get; set; }
        public string CodigoVale { get; set; }
        public string DocumentoIdentidad { get; set; }
        public string Cliente { get; set; }
        public int NumeroComensales { get; set; }
        public string Horario { get; set; }
        public DateTime FechaHoraInicio { get; set; }
        public DateTime FechaHoraFin { get; set; }
        public string Estado { get; set; }
        public bool EsPrincipal { get; set; }
        public int TotalMesasFusionadas { get; set; }
        public bool PuedeAnular { get; set; }            // true si pasaron 15 min y sigue "Registrada"
    }
}
