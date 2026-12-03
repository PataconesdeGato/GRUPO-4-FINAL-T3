using System;
using System.Data;
using CAPA_DATOS_;
using CAPA_ENTDIDAD_;

namespace CAPA_LOGICA_
{
    /// <summary>
    /// Lógica de negocio para el CORE de Ingreso de Insumos.
    /// </summary>
    public class logIngresoInsumos
    {
        private static readonly logIngresoInsumos _instancia = new logIngresoInsumos();
        public static logIngresoInsumos Instancia => _instancia;

        public DataTable ListarIngresosConProveedor() => datIngresoInsumos.Instancia.ListarIngresosConProveedor();

        public int RegistrarIngreso(entIngresoInsumos ing)
        {
            if (ing == null) throw new ArgumentNullException(nameof(ing));
            if (ing.idOrdenCompra <= 0) throw new ArgumentException("Debe seleccionar una orden de compra.");
            if (string.IsNullOrWhiteSpace(ing.numeroDocumento))
                throw new ArgumentException("Debe ingresar el número de factura o guía.");
            if (ing.Detalles == null || ing.Detalles.Count == 0)
                throw new ArgumentException("Debe verificar al menos un insumo recibido.");

            foreach (var d in ing.Detalles)
            {
                if (d.cantidadRecibida <= 0)
                    throw new ArgumentException($"La cantidad recibida de '{d.insumo}' debe ser mayor a cero.");
            }

            return datIngresoInsumos.Instancia.RegistrarIngreso(ing);
        }

        public bool AnularIngreso(int idIngreso)
        {
            if (idIngreso <= 0) throw new ArgumentException("Seleccione un ingreso válido.");
            return datIngresoInsumos.Instancia.AnularIngreso(idIngreso);
        }
    }
}
