using System;

namespace CAPA_ENTDIDAD_
{
    public class ent_PrePreparacion
    {
        public int idPrePreparacion { get; set; }
        public DateTime fecha { get; set; }
        public int idInsumo { get; set; }
        public string insumo { get; set; }
        public string unidadMedida { get; set; }
        public decimal cantidad { get; set; }
        public int idUsuario { get; set; }
        public string usuario { get; set; }
        public string observacion { get; set; }
        public string estado { get; set; }
    }
}