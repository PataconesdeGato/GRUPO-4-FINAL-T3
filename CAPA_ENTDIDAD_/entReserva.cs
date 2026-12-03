using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CAPA_ENTDIDAD_
{
    public class entReserva
    {
        public int IdReserva { get; set; }
        public string CodigoVale { get; set; }
        public int IdCliente { get; set; }
        public int NumeroComensales { get; set; }
        public DateTime FechaHoraInicio { get; set; }
        public DateTime FechaHoraFin { get; set; }
        public string Estado { get; set; }
        public DateTime FechaRegistro { get; set; }

        // Mesas a fusionar (1 o varias). Se envían al SP como "1,2,3"
        public List<int> IdsMesas { get; set; } = new List<int>();
    }
}
