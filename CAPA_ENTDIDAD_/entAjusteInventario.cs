using System;

namespace CAPA_ENTDIDAD_
{
    /// <summary>
    /// Entidad que representa un ajuste de inventario autorizado (core.AjusteInventario).
    /// </summary>
    public class entAjusteInventario
    {
        public int idAjusteInventario { get; set; }
        public int idReporteDiferencias { get; set; }
        public int idInsumo { get; set; }
        public string insumo { get; set; }
        public decimal cantidad { get; set; }
        public string motivo { get; set; }
        public int idUsuario { get; set; }
        public int idUsuarioAutoriza { get; set; }
        public DateTime fecha { get; set; }
        public string estado { get; set; }
    }
}
