using System;
using System.Collections.Generic;
using System.Linq;
using CAPA_DATOS_;
using CAPA_ENTDIDAD_;

namespace CAPA_LOGICA_
{
    /// <summary>
    /// Lógica de negocio para el mantenedor de proveedores.
    /// </summary>
    public class logProvedor
    {
        private static readonly logProvedor _instancia = new logProvedor();
        public static logProvedor Instancia
        {
            get { return _instancia; }
        }

        public List<entProveedor> ListarProveedor(bool soloActivos = false)
        {
            return datProvedor.Instancia.ListarProveedor(soloActivos);
        }

        public int InsertaProveedor(entProveedor p)
        {
            ValidarProveedor(p);
            return datProvedor.Instancia.InsertarProveedor(p);
        }

        public void EditaProveedor(entProveedor p)
        {
            if (p.idProveedor <= 0)
                throw new ArgumentException("El ID de proveedor no es válido.");
            ValidarProveedor(p);
            datProvedor.Instancia.EditarProveedor(p);
        }

        public void DeshabilitarProveedor(int idProveedor)
        {
            if (idProveedor <= 0)
                throw new ArgumentException("Debe seleccionar un proveedor válido.");
            datProvedor.Instancia.DeshabilitarProveedor(idProveedor);
        }

        private void ValidarProveedor(entProveedor p)
        {
            if (p == null)
                throw new ArgumentNullException(nameof(p));
            if (string.IsNullOrWhiteSpace(p.ruc) || p.ruc.Trim().Length != 11 || !p.ruc.Trim().All(char.IsDigit))
                throw new ArgumentException("El RUC debe tener exactamente 11 dígitos numéricos.");
            if (string.IsNullOrWhiteSpace(p.razonSocial))
                throw new ArgumentException("La Razón Social es obligatoria.");
        }
    }
}
