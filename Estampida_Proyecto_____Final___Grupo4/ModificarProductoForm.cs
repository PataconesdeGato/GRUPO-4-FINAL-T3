using System;
using System.Windows.Forms;
using CAPA_ENTDIDAD_;

namespace Estampida_Proyecto_____Final___Grupo4
{
    public partial class ModificarProductoForm : Form
    {
        private readonly int _stockMaximo;
        public entDetallePedido DetalleResultante { get; private set; }

        public ModificarProductoForm(entDetallePedido item, int stockMaximo = 50)
        {
            InitializeComponent();
            _stockMaximo = Math.Max(1, stockMaximo);

            DetalleResultante = new entDetallePedido
            {
                idProducto = item.idProducto,
                producto = item.producto,
                precioUnitario = item.precioUnitario,
                cantidad = item.cantidad <= 0 ? 1 : Math.Min(item.cantidad, _stockMaximo),
                modificacion = item.modificacion ?? string.Empty
            };

            lblNombrePlato.Text = DetalleResultante.producto;
            lblPrecioUnitario.Text = $"S/ {DetalleResultante.precioUnitario:N2}";
            lblDisponibles.Text = "Disponible en carta";
            txtModificacion.Text = DetalleResultante.modificacion;
            ActualizarVistaCantidad();
        }

        private void btnMenos_Click(object sender, EventArgs e)
        {
            if (DetalleResultante.cantidad > 1)
            {
                DetalleResultante.cantidad--;
                ActualizarVistaCantidad();
            }
        }

        private void btnMas_Click(object sender, EventArgs e)
        {
            if (DetalleResultante.cantidad < _stockMaximo)
            {
                DetalleResultante.cantidad++;
                ActualizarVistaCantidad();
            }
        }

        private void ActualizarVistaCantidad()
        {
            lblCantidad.Text = DetalleResultante.cantidad.ToString();
            btnAgregarPedido.Text = $"Agregar al pedido · S/ {DetalleResultante.subtotal:N2}";
        }

        private void btnAgregarPedido_Click(object sender, EventArgs e)
        {
            DetalleResultante.modificacion = txtModificacion.Text.Trim();
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
