using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using CAPA_ENTDIDAD_;
using CAPA_LOGICA_;

namespace Estampida_Proyecto____Final___Grupo4
{
    public partial class VentaPedido : Form
    {
        private readonly logPedido _logPedido = new logPedido();
        private readonly BindingList<entDetallePedido> _detalleActual = new BindingList<entDetallePedido>();
        private DataTable _dtCarta;

        private int? _idReservaActual = null;
        private int _idMesaSeleccionada = 0;
        private int? _idClienteActual = null;
        private int _idMeseroActual = 1;

        public VentaPedido()
        {
            InitializeComponent();
            this.Activated += VentaPedido_Activated;
        }

        private void VentaPedido_Load(object sender, EventArgs e)
        {
            CargarMesasLibres();
            CargarCategoriasDesdeLogica();
            CargarCartaDesdeLogica();
            ConfigurarGrillas();
            ActualizarTotal();
        }

        private void VentaPedido_Activated(object sender, EventArgs e)
        {
            CargarCategoriasDesdeLogica();
            CargarCartaDesdeLogica();
        }

        private void CargarMesasLibres()
        {
            var mesas = new List<dynamic>
            {
                new { IdMesa = 1, Nombre = "Mesa 1 (Cap. 2 - Salón)" },
                new { IdMesa = 2, Nombre = "Mesa 2 (Cap. 4 - Salón)" },
                new { IdMesa = 3, Nombre = "Mesa 3 (Cap. 4 - Terraza)" },
                new { IdMesa = 4, Nombre = "Mesa 4 (Cap. 4 - Salón)" }
            };

            cmbMesasLibres.DisplayMember = "Nombre";
            cmbMesasLibres.ValueMember = "IdMesa";
            cmbMesasLibres.DataSource = mesas;
            cmbMesasLibres.SelectedIndex = -1;
        }

        private void CargarCategoriasDesdeLogica()
        {
            string categoriaPrevia = cmbCategoria.SelectedItem?.ToString();

            cmbCategoria.Items.Clear();
            cmbCategoria.Items.Add("Todos");

            try
            {
                var categorias = logProductos.Instancia.ListarCategoriaProducto();
                if (categorias != null)
                {
                    foreach (var cat in categorias)
                    {
                        // Si tu ent_Categoria_Productos usa otro nombre (ej. nombreCategoria o descripcion), ajústalo aquí
                        string nombreCat = cat.GetType().GetProperty("nombre")?.GetValue(cat)?.ToString()
                                        ?? cat.GetType().GetProperty("descripcion")?.GetValue(cat)?.ToString()
                                        ?? cat.ToString();

                        if (!string.IsNullOrWhiteSpace(nombreCat) && !cmbCategoria.Items.Contains(nombreCat))
                            cmbCategoria.Items.Add(nombreCat);
                    }
                }
            }
            catch
            {
                // Si aún no hay categorías cargadas, mantiene "Todos"
            }

            if (!string.IsNullOrEmpty(categoriaPrevia) && cmbCategoria.Items.Contains(categoriaPrevia))
                cmbCategoria.SelectedItem = categoriaPrevia;
            else
                cmbCategoria.SelectedIndex = 0;
        }

        private void CrearEstructuraCarta()
        {
            _dtCarta = new DataTable();
            _dtCarta.Columns.Add("IdProducto", typeof(int));
            _dtCarta.Columns.Add("Codigo", typeof(string));
            _dtCarta.Columns.Add("Producto", typeof(string));
            _dtCarta.Columns.Add("Categoria", typeof(string));
            _dtCarta.Columns.Add("Precio", typeof(decimal));
            _dtCarta.Columns.Add("Stock", typeof(int));
            _dtCarta.Columns.Add("Estado", typeof(bool));
        }

        private void CargarCartaDesdeLogica()
        {
            CrearEstructuraCarta();

            try
            {
                List<entProductos> lista = logProductos.Instancia.ListarProducto(true);
                if (lista != null)
                {
                    foreach (entProductos prod in lista)
                    {
                        if (!prod.estado) continue;

                        string nombreCategoria = prod.GetType().GetProperty("categoria")?.GetValue(prod)?.ToString()
                                               ?? prod.GetType().GetProperty("nombreCategoria")?.GetValue(prod)?.ToString()
                                               ?? prod.idCategoriaProducto.ToString();

                        if (!string.IsNullOrWhiteSpace(nombreCategoria) && !cmbCategoria.Items.Contains(nombreCategoria))
                            cmbCategoria.Items.Add(nombreCategoria);

                        _dtCarta.Rows.Add(
                            prod.idProducto,
                            prod.codigo ?? string.Empty,
                            prod.nombre ?? string.Empty,
                            nombreCategoria,
                            Convert.ToDecimal(prod.precio),
                            10,
                            prod.estado
                        );
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los productos: " + ex.Message, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            dgvCarta.DataSource = _dtCarta;
            AplicarFiltroCategoria();
        }

        private void AplicarFiltroCategoria()
        {
            if (_dtCarta == null) return;
            string cat = cmbCategoria.SelectedItem?.ToString();
            _dtCarta.DefaultView.RowFilter = (string.IsNullOrEmpty(cat) || cat == "Todos")
                ? string.Empty
                : $"Categoria = '{cat.Replace("'", "''")}'";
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
            if (_logPedido.ValidarReserva(txtCodigoReserva.Text, out int idReserva, out int idMesa, out int? idCliente, out string info))
            {
                _idReservaActual = idReserva;
                _idMesaSeleccionada = idMesa;
                _idClienteActual = idCliente;
                cmbMesasLibres.SelectedValue = idMesa;
                lblEstadoReservaMesa.Text = info;
            }
            else
            {
                _idReservaActual = null;
                lblEstadoReservaMesa.Text = "Reserva no válida; seleccione mesa libre.";
            }
        }

        private void cmbMesasLibres_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbMesasLibres.SelectedValue != null && int.TryParse(cmbMesasLibres.SelectedValue.ToString(), out int idMesa))
            {
                _idMesaSeleccionada = idMesa;
                if (!_idReservaActual.HasValue)
                    lblEstadoReservaMesa.Text = $"Sin reserva · {cmbMesasLibres.Text}";
            }
        }

        private void cmbCategoria_SelectedIndexChanged(object sender, EventArgs e)
        {
            AplicarFiltroCategoria();
        }

        private void dgvCarta_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataRowView fila = dgvCarta.Rows[e.RowIndex].DataBoundItem as DataRowView;
            if (fila == null) return;

            int stock = Convert.ToInt32(fila["Stock"]);
            if (stock <= 0)
            {
                MessageBox.Show("Producto no disponible por falta de stock.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var itemBase = new entDetallePedido
            {
                IdProducto = Convert.ToInt32(fila["IdProducto"]),
                NombreProducto = fila["Producto"].ToString(),
                Categoria = fila["Categoria"].ToString(),
                PrecioUnitario = Convert.ToDecimal(fila["Precio"]),
                Cantidad = 1,
                Modificacion = string.Empty
            };

            using (var modal = new ModificarProductoForm(itemBase, stock))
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

        private void btnSeguirAgregando_Click(object sender, EventArgs e)
        {
            dgvCarta.Focus();
        }

        private void btnGrabarPedido_Click(object sender, EventArgs e)
        {
            var pedido = new entPedido
            {
                IdPedido = new Random().Next(100, 999),
                IdReserva = _idReservaActual,
                IdMesa = _idMesaSeleccionada,
                IdCliente = _idClienteActual,
                IdMesero = _idMeseroActual,
                Total = _detalleActual.Sum(x => x.Subtotal),
                Detalles = _detalleActual.ToList()
            };

            if (_logPedido.RegistrarPedido(pedido, out string mensaje))
            {
                MessageBox.Show(mensaje, "Venta de Pedido", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarPedido();
            }
            else
            {
                MessageBox.Show(mensaje, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ActualizarTotal()
        {
            decimal total = _detalleActual.Sum(x => x.Subtotal);
            lblTotal.Text = $"Total: S/ {total:N2}";
        }

        private void LimpiarPedido()
        {
            _detalleActual.Clear();
            txtCodigoReserva.Clear();
            _idReservaActual = null;
            lblEstadoReservaMesa.Text = "Sin reserva seleccionada";
            ActualizarTotal();
        }

        private void pnlIzquierda_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}

    



