using System;

namespace CAPA_ENTDIDAD_
{
    /// <summary>
    /// Entidad que representa a un proveedor de insumos del restaurante.
    /// </summary>
    public class entProveedor
    {
        public int idProveedor { get; set; }
        public string ruc { get; set; }
        public string razonSocial { get; set; }
        public string telefono { get; set; }
        public string correo { get; set; }
        public string direccion { get; set; }
        public bool estado { get; set; }
    }
}
