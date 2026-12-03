using System;
using System.Windows.Forms;
using CAPA_ENTDIDAD_;

namespace Estampida_Proyecto____Final___Grupo4
{
    public partial class ModificarProductoForm : Form
    {
        private readonly int _stockMaximo;
        public entDetallePedido DetalleResultante { get; private set; }

        public ModificarProductoForm(entDetallePedido item, int stockMaximo)
        {
            InitializeComponent();
            _stockMaximo = Math.Max(1, stockMaximo);

            DetalleResultante = new entDetallePedido
            {
                IdProducto = item.IdProducto,
                NombreProducto = item.NombreProducto,
                Categoria = item.Categoria,
                PrecioUnitario = item.PrecioUnitario,
                Cantidad = item.Cantidad <= 0 ? 1 : Math.Min(item.Cantidad, _stockMaximo),
                Modificacion = item.Modificacion ?? string.Empty
            };

            lblNombrePlato.Text = DetalleResultante.NombreProducto;
            lblPrecioUnitario.Text = $"S/ {DetalleResultante.PrecioUnitario:N2}";
            lblDisponibles.Text = $"{_stockMaximo} disponibles";
            txtModificacion.Text = DetalleResultante.Modificacion;
            ActualizarVistaCantidad();
        }

        private void btnMenos_Click(object sender, EventArgs e)
        {
            if (DetalleResultante.Cantidad > 1)
            {
                DetalleResultante.Cantidad--;
                ActualizarVistaCantidad();
            }
        }

        private void btnMas_Click(object sender, EventArgs e)
        {
            if (DetalleResultante.Cantidad < _stockMaximo)
            {
                DetalleResultante.Cantidad++;
                ActualizarVistaCantidad();
            }
        }

        private void ActualizarVistaCantidad()
        {
            lblCantidad.Text = DetalleResultante.Cantidad.ToString();
            btnAgregarPedido.Text = $"Agregar al pedido · S/ {DetalleResultante.Subtotal:N2}";
        }

        private void btnAgregarPedido_Click(object sender, EventArgs e)
        {
            DetalleResultante.Modificacion = txtModificacion.Text.Trim();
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