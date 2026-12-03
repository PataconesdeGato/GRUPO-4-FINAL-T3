using System;
using System.Collections.Generic;
using System.Data;
using CAPA_DATOS_;
using CAPA_ENTDIDAD_;

namespace CAPA_LOGICA_
{
    /// <summary>
    /// Lógica de negocio para el CORE de Ajuste de Inventario.
    /// </summary>
    public class logAjusteInventario
    {
        private static readonly logAjusteInventario _instancia = new logAjusteInventario();
        public static logAjusteInventario Instancia => _instancia;

        public List<entReporteDiferencias> ListarReportesDiferencias() => datAjusteInventario.Instancia.ListarReportesDiferencias();
        public DataTable ListarDetalleDiferencias(int idInventarioFisico) => datAjusteInventario.Instancia.ListarDetalleDiferencias(idInventarioFisico);
        public DataTable ListarAjustes(DateTime? desde = null, DateTime? hasta = null, int? idInsumo = null) => datAjusteInventario.Instancia.ListarAjustes(desde, hasta, idInsumo);

        public void AutorizarReporte(int idReporteDiferencias, string observacion)
        {
            if (idReporteDiferencias <= 0) throw new ArgumentException("Seleccione un reporte válido.");
            datAjusteInventario.Instancia.AutorizarReporte(idReporteDiferencias, observacion);
        }

        public int RegistrarAjuste(entAjusteInventario aj, int idInventarioFisico)
        {
            if (aj == null) throw new ArgumentNullException(nameof(aj));
            if (aj.idReporteDiferencias <= 0) throw new ArgumentException("Seleccione un reporte de diferencias.");
            if (aj.idInsumo <= 0) throw new ArgumentException("Seleccione un insumo.");
            if (aj.cantidad == 0) throw new ArgumentException("La cantidad de ajuste no puede ser cero.");
            if (string.IsNullOrWhiteSpace(aj.motivo)) throw new ArgumentException("Seleccione o ingrese el motivo del ajuste.");

            return datAjusteInventario.Instancia.RegistrarAjuste(aj, idInventarioFisico);
        }

        public bool AnularAjuste(int idAjusteInventario)
        {
            if (idAjusteInventario <= 0) throw new ArgumentException("Seleccione un ajuste válido.");
            return datAjusteInventario.Instancia.AnularAjuste(idAjusteInventario);
        }
    }
}
