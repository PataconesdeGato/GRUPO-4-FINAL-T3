using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using CAPA_ENTDIDAD_;
using CAPA_LOGICA_;

namespace Estampida_Proyecto_____Final___Grupo4
{
    public partial class NotaInsumos : Form
    {
        private entPedidoInsumos _pedidoActual = null;

        public NotaInsumos()
        {
            InitializeComponent();
            lblMensaje.Text = "";

            btnBuscarPedido.Click += btnBuscarPedido_Click;
            btnNuevoPedido.Click += (s, e) => Limpiar();
            btnConfirmar.Click += btnConfirmar_Click;
            btnCancelar.Click += (s, e) => this.Close();
            dgvDetalle.CellEndEdit += dgvDetalle_CellEndEdit;
        }

        private void Limpiar()
        {
            _pedidoActual = null;
            txtNumeroPedido.Clear();
            lblFechaPedidoValor.Text = "dd/mm/aaaa";
            lblEstadoPedidoValor.Text = "-";
            dgvDetalle.Rows.Clear();
            lblMensaje.Text = "";
        }

        private void btnBuscarPedido_Click(object sender, EventArgs e)
        {
            try
            {
                lblMensaje.Text = "";
                if (!int.TryParse(txtNumeroPedido.Text.Trim(), out int idPed) || idPed <= 0)
                {
                    lblMensaje.Text = "Ingrese un número de pedido válido.";
                    return;
                }

                var pedido = logPedidoInsumos.Instancia.ListarPedidosInsumos()
                    .FirstOrDefault(p => p.idPedidoInsumos == idPed);

                if (pedido == null)
                {
                    lblMensaje.Text = "No existe el pedido de insumos indicado.";
                    return;
                }
                if (pedido.estado != "Pendiente")
                {
                    lblMensaje.Text = $"El pedido #{idPed} se encuentra en estado '{pedido.estado}' y no puede vincularse.";
                    return;
                }

                _pedidoActual = pedido;
                lblFechaPedidoValor.Text = pedido.fecha.ToString("dd/MM/yyyy");
                lblEstadoPedidoValor.Text = pedido.estado;

                dgvDetalle.Rows.Clear();
                var detalles = logPedidoInsumos.Instancia.ListarDetallePedidoInsumos(idPed);
                foreach (var d in detalles)
                {
                    int idx = dgvDetalle.Rows.Add(
                        d.insumo,
                        d.unidadMedida,
                        d.cantidadSolicitada.ToString("N2"),
                        d.cantidadSolicitada.ToString("N2"),
                        "0.00");
                    dgvDetalle.Rows[idx].Tag = d;
                }
            }
            catch (Exception ex)
            {
                lblMensaje.Text = ex.Message;
            }
        }

        private void dgvDetalle_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvDetalle.Rows[e.RowIndex];
            decimal.TryParse(Convert.ToString(row.Cells[colCantSolicitada.Index].Value), out decimal sol);
            decimal.TryParse(Convert.ToString(row.Cells[colCantRecibida.Index].Value), out decimal rec);
            row.Cells[colDiferencia.Index].Value = (sol - rec).ToString("N2");
        }

        private void btnConfirmar_Click(object sender, EventArgs e)
        {
            try
            {
                lblMensaje.Text = "";
                if (_pedidoActual == null)
                {
                    lblMensaje.Text = "Busque primero un pedido de insumos pendiente.";
                    return;
                }

                var detalles = new List<entDetalleNotaInsumos>();
                foreach (DataGridViewRow row in dgvDetalle.Rows)
                {
                    var detPed = (entDetallePedidoInsumos)row.Tag;
                    decimal.TryParse(Convert.ToString(row.Cells[colCantRecibida.Index].Value), out decimal rec);
                    detalles.Add(new entDetalleNotaInsumos
                    {
                        idInsumo = detPed.idInsumo,
                        insumo = detPed.insumo,
                        cantidadRecibida = rec
                    });
                }

                var nota = new entNotaInsumos
                {
                    idPedidoInsumos = _pedidoActual.idPedidoInsumos,
                    Detalles = detalles
                };

                int idNota = logPedidoInsumos.Instancia.RegistrarNotaInsumos(nota);
                MessageBox.Show($"Nota de insumos #{idNota} registrada. Stock de cocina actualizado y pedido marcado como Atendido.",
                    "Nota de Insumos", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Limpiar();
            }
            catch (Exception ex)
            {
                lblMensaje.ForeColor = Color.Red;
                lblMensaje.Text = ex.Message;
            }
        }

        private void btnRetroceder_Click(object sender, EventArgs e)
        {
            Menu_Principal Menu_Principal = new Menu_Principal();
            Menu_Principal.Show();
            Close();
        }

        private void btnRetroceder_Click(object sender, EventArgs e)
        {
            Menu_Principal Menu_Principal = new Menu_Principal();
            Menu_Principal.Show();
            Close();
        }
    }
}
