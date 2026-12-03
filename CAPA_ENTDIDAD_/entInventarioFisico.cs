using System;
using System.Collections.Generic;

namespace CAPA_ENTDIDAD_
{
    /// <summary>
    /// Entidad que representa un inventario físico de almacén (core.InventarioFisico).
    /// </summary>
    public class entInventarioFisico
    {
        public int idInventarioFisico { get; set; }
        public DateTime fechaProgramada { get; set; }
        public DateTime? fechaRealizacion { get; set; }
        public int idUsuario { get; set; }
        public string usuario { get; set; }
        public string estado { get; set; }
        public List<entDetalleInventario> Detalles { get; set; } = new List<entDetalleInventario>();
    }

    /// <summary>
    /// Detalle de conteo por insumo en un inventario físico (core.DetalleInventario).
    /// </summary>
    public class entDetalleInventario
    {
        public int idDetalleInventario { get; set; }
        public int idInventarioFisico { get; set; }
        public int idInsumo { get; set; }
        public string insumo { get; set; }
        public decimal stockRegistrado { get; set; }
        public decimal stockContado { get; set; }
        public decimal diferencia => stockContado - stockRegistrado;
        public string causa { get; set; }
    }

    /// <summary>
    /// Reporte de diferencias generado a partir de un inventario físico (core.ReporteDiferencias).
    /// </summary>
    public class entReporteDiferencias
    {
        public int idReporteDiferencias { get; set; }
        public int idInventarioFisico { get; set; }
        public DateTime fecha { get; set; }
        public int idUsuario { get; set; }
        public int? idUsuarioAdministrador { get; set; }
        public DateTime? fechaRevision { get; set; }
        public string decision { get; set; }
        public string observacion { get; set; }
        public string DescripcionCombo => $"Rep #{idReporteDiferencias} (Inv #{idInventarioFisico} - {fecha:dd/MM/yyyy})";
    }
}
