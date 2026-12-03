using System;

namespace CAPA_ENTDIDAD_
{
    public class ent_Preparacion
    {
        public int idPreparacion { get; set; }
        public int idPedido { get; set; }
        public int? idChef { get; set; }
        public string chef { get; set; }
        public int idUsuario { get; set; }
        public DateTime? fechaVerificacion { get; set; }
        public DateTime? fechaInicio { get; set; }
        public DateTime? fechaEmplatado { get; set; }
        public DateTime? fechaAviso { get; set; }
        public string estado { get; set; }
    }
}