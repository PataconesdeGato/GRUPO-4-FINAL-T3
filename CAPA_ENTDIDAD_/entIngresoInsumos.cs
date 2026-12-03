using System;
using System.Collections.Generic;

namespace CAPA_ENTDIDAD_
{
    /// <summary>
    /// Entidad que representa un ingreso de insumos al almacén contra una orden de compra (core.IngresoInsumos).
    /// </summary>
    public class entIngresoInsumos
    {
        public int idIngreso { get; set; }
        public DateTime fecha { get; set; }
        public int idOrdenCompra { get; set; }
        public int idUsuario { get; set; }
        public string tipoDocumento { get; set; }
        public string numeroDocumento { get; set; }
        public string estado { get; set; }
        public List<entDetalleIngreso> Detalles { get; set; } = new List<entDetalleIngreso>();
        public List<entIncidencia> Incidencias { get; set; } = new List<entIncidencia>();
    }

    /// <summary>
    /// Detalle de verificación por insumo en un ingreso (core.DetalleIngreso).
    /// </summary>
    public class entDetalleIngreso
    {
        public int idDetalleIngreso { get; set; }
        public int idIngreso { get; set; }
        public int idInsumo { get; set; }
        public string insumo { get; set; }
        public decimal cantidadRecibida { get; set; }
        public decimal? peso { get; set; }
        public string resultado { get; set; }
    }

    /// <summary>
    /// Incidencia registrada por insumo rechazado en la recepción (core.Incidencia).
    /// </summary>
    public class entIncidencia
    {
        public int idIncidencia { get; set; }
        public int idIngreso { get; set; }
        public int idInsumo { get; set; }
        public string insumo { get; set; }
        public decimal cantidad { get; set; }
        public string motivo { get; set; }
        public DateTime fecha { get; set; }
    }
}
