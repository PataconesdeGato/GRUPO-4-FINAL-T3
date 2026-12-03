using System;
using System.Collections.Generic;
using System.Data;
using CAPA_DATOS_;
using CAPA_ENTDIDAD_;

namespace CAPA_LOGICA_
{
    /// <summary>
    /// Lógica de negocio para el CORE de Inventario Físico.
    /// </summary>
    public class logInventarioFisico
    {
        private static readonly logInventarioFisico _instancia = new logInventarioFisico();
        public static logInventarioFisico Instancia => _instancia;

        public DataTable ListarCategoriasInsumo() => datInventarioFisico.Instancia.ListarCategoriasInsumo();
        public DataTable ListarInsumosParaConteo() => datInventarioFisico.Instancia.ListarInsumosParaConteo();

        public int ProgramarInventario(DateTime fechaProgramada)
        {
            return datInventarioFisico.Instancia.ProgramarInventario(fechaProgramada);
        }

        public void GuardarConteo(int idInventarioFisico, List<entDetalleInventario> detalles)
        {
            if (idInventarioFisico <= 0) throw new ArgumentException("Debe programar un inventario físico primero.");
            datInventarioFisico.Instancia.GuardarConteoYEstado(idInventarioFisico, detalles, null, false);
        }

        public void RegistrarConforme(int idInventarioFisico, List<entDetalleInventario> detalles)
        {
            if (idInventarioFisico <= 0) throw new ArgumentException("Debe programar un inventario físico primero.");
            foreach (var d in detalles)
            {
                if (d.diferencia != 0)
                    throw new ArgumentException("Existen diferencias en el conteo; debe generar el reporte de diferencias.");
            }
            datInventarioFisico.Instancia.GuardarConteoYEstado(idInventarioFisico, detalles, "Conforme", false);
        }

        public void GenerarReporteDiferencias(int idInventarioFisico, List<entDetalleInventario> detalles)
        {
            if (idInventarioFisico <= 0) throw new ArgumentException("Debe programar un inventario físico primero.");
            bool hayDif = false;
            foreach (var d in detalles)
            {
                if (d.diferencia != 0) { hayDif = true; break; }
            }
            if (!hayDif)
                throw new ArgumentException("No existen diferencias para generar reporte.");

            datInventarioFisico.Instancia.GuardarConteoYEstado(
                idInventarioFisico, detalles, "ConDiferencias", true, "Diferencias detectadas en conteo físico.");
        }

        public bool AnularInventario(int idInventarioFisico)
        {
            if (idInventarioFisico <= 0) throw new ArgumentException("No hay inventario activo para anular.");
            return datInventarioFisico.Instancia.AnularInventario(idInventarioFisico);
        }
    }
}
