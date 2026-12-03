using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using CAPA_ENTDIDAD_;
using CAPA_LOGICA_;

namespace Estampida_Proyecto_____Final___Grupo4
{
    public partial class Venta_a_Pedido : Form
    {
        private readonly BindingList<entDetallePedido> _detalleActual = new BindingList<entDetallePedido>();
        private DataTable _dtCarta;

        private int? _idReservaActual = null;
        private int _idMesaSeleccionada = 0;
        private int? _idClienteActual = null;

        public Venta_a_Pedido()
        {
            InitializeComponent();
            UITheme.AplicarTema(this);
        }

        private void VentaPedido_Load(object sender, EventArgs e)
        {
            CargarMesasLibres();
            CargarCategorias();
            CargarCarta();
            ConfigurarGrillas();
            ActualizarTotal();
        }

        private void CargarMesasLibres()
        {
            try
            {
                DataTable dt = logPedido.Instancia.ListarMesasLibres();
                var mesas = new List<dynamic>();
                foreach (DataRow row in dt.Rows)
                {
                    mesas.Add(new
                    {
                        IdMesa = Convert.ToInt32(row["idMesa"]),
                        Nombre = $"Mesa {row["numero"]} (Cap. {row["capacidad"]} - {row["ubicacion"]})"
                    });
                }

                cmbMesasLibres.DisplayMember = "Nombre";
                cmbMesasLibres.ValueMember = "IdMesa";
                cmbMesasLibres.DataSource = mesas;
                cmbMesasLibres.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar mesas libres: " + ex.Message, "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void CargarCategorias()
        {
            cmbCategoria.Items.Clear();
            cmbCategoria.Items.Add("Todos");

            try
            {
                DataTable dtCat = logPedido.Instancia.ListarCategoriasProducto();
                foreach (DataRow r in dtCat.Rows)
                {
                    string nombreCat = r["nombre"].ToString();
                    if (!string.IsNullOrWhiteSpace(nombreCat) && !cmbCategoria.Items.Contains(nombreCat))
                        cmbCategoria.Items.Add(nombreCat);
                }
            }
            catch { }

            cmbCategoria.SelectedIndex = 0;
        }

        private void CargarCarta()
        {
            try
            {
                _dtCarta = logPedido.Instancia.ListarCartaProductos();
                dgvCarta.DataSource = _dtCarta;

                if (dgvCarta.Columns.Contains("idProducto")) dgvCarta.Columns["idProducto"].Visible = false;
                if (dgvCarta.Columns.Contains("idCategoriaProducto")) dgvCarta.Columns["idCategoriaProducto"].Visible = false;
                if (dgvCarta.Columns.Contains("codigo")) dgvCarta.Columns["codigo"].HeaderText = "Código";
                if (dgvCarta.Columns.Contains("nombre")) dgvCarta.Columns["nombre"].HeaderText = "Producto";
                if (dgvCarta.Columns.Contains("categoria")) dgvCarta.Columns["categoria"].HeaderText = "Categoría";
                if (dgvCarta.Columns.Contains("precio"))
                {
                    dgvCarta.Columns["precio"].HeaderText = "Precio (S/)";
                    dgvCarta.Columns["precio"].DefaultCellStyle.Format = "N2";
                    dgvCarta.Columns["precio"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }

                AplicarFiltroCategoria();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar la carta: " + ex.Message, "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void AplicarFiltroCategoria()
        {
            if (_dtCarta == null) return;
            string cat = cmbCategoria.SelectedItem?.ToString();
            _dtCarta.DefaultView.RowFilter = (string.IsNullOrEmpty(cat) || cat == "Todos")
                ? string.Empty
                : $"categoria = '{cat.Replace("'", "''")}'";
        }

        private void ConfigurarGrillas()
        {
            dgvCarta.ReadOnly = true;
            dgvCarta.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCarta.MultiSelect = false;
            dgvCarta.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvPedido.AutoGenerateColumns = false;
            dgvPedido.DataSource = _detalleActual;
            dgvPedido.ReadOnly = true;
            dgvPedido.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPedido.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void btnValidarReserva_Click(object sender, EventArgs e)
        {
            try
            {
                DataRow row = logReserva.Instancia.ValidarReservaPorCodigoParaVenta(txtCodigoReserva.Text.Trim());
                _idReservaActual = Convert.ToInt32(row["idReserva"]);
                _idMesaSeleccionada = Convert.ToInt32(row["idMesa"]);
                _idClienteActual = Convert.ToInt32(row["idCliente"]);

                lblEstadoReservaMesa.ForeColor = Color.FromArgb(22, 101, 52);
                lblEstadoReservaMesa.Text = $"Válida: {row["cliente"]} (Mesa {row["numeroMesa"]})";
            }
            catch (Exception ex)
            {
                _idReservaActual = null;
                lblEstadoReservaMesa.ForeColor = Color.Firebrick;
                lblEstadoReservaMesa.Text = "Reserva no válida";
                MessageBox.Show(ex.Message, "Validación de Reserva", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void cmbMesasLibres_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbMesasLibres.SelectedValue != null && int.TryParse(cmbMesasLibres.SelectedValue.ToString(), out int idMesa))
            {
                _idReservaActual = null;
                _idClienteActual = null;
                _idMesaSeleccionada = idMesa;
                lblEstadoReservaMesa.ForeColor = Color.FromArgb(46, 125, 50);
                lblEstadoReservaMesa.Text = $"Sin reserva · {cmbMesasLibres.Text}";
            }
        }

        private void cmbCategoria_SelectedIndexChanged(object sender, EventArgs e) => AplicarFiltroCategoria();

        private void dgvCarta_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (!(dgvCarta.Rows[e.RowIndex].DataBoundItem is DataRowView fila)) return;

            var itemBase = new entDetallePedido
            {
                idProducto = Convert.ToInt32(fila["idProducto"]),
                producto = fila["nombre"].ToString(),
                precioUnitario = Convert.ToDecimal(fila["precio"]),
                cantidad = 1,
                modificacion = string.Empty
            };

            using (var modal = new ModificarProductoForm(itemBase, 50))
            {
                if (modal.ShowDialog(this) == DialogResult.OK)
                {
                    _detalleActual.Add(modal.DetalleResultante);
                    dgvPedido.Refresh();
                    ActualizarTotal();
                }
            }
        }

        private void btnQuitarItem_Click(object sender, EventArgs e)
        {
            if (dgvPedido.CurrentRow?.DataBoundItem is entDetallePedido item)
            {
                _detalleActual.Remove(item);
                ActualizarTotal();
            }
        }

        private void btnSeguirAgregando_Click(object sender, EventArgs e) => dgvCarta.Focus();

        private void btnGrabarPedido_Click(object sender, EventArgs e)
        {
            try
            {
                var pedido = new entPedido
                {
                    idReserva = _idReservaActual,
                    idMesa = _idMesaSeleccionada,
                    idCliente = _idClienteActual,
                    Detalles = _detalleActual.ToList()
                };

                int idPedido = logPedido.Instancia.RegistrarYEnviarPedido(pedido, true);
                MessageBox.Show($"Pedido #{idPedido} registrado y enviado a cocina correctamente.",
                    "Venta a Pedido", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarPedido();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ActualizarTotal()
        {
            decimal total = _detalleActual.Sum(x => x.subtotal);
            lblTotal.Text = $"Total: S/ {total:N2}";
        }

        private void LimpiarPedido()
        {
            _detalleActual.Clear();
            txtCodigoReserva.Clear();
            _idReservaActual = null;
            _idClienteActual = null;
            _idMesaSeleccionada = 0;
            lblEstadoReservaMesa.Text = "Sin reserva seleccionada";
            CargarMesasLibres();
            ActualizarTotal();
        }
    }
}
