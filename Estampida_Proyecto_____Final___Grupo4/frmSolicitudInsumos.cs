using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using CAPA_ENTDIDAD_;
using CAPA_LOGICA_;

namespace Estampida_Proyecto_____Final___Grupo4
{
    public partial class FrmSolicitudInsumos : Form
    {
        private List<entDetallePedidoInsumos> _detalles = new List<entDetallePedidoInsumos>();

        public FrmSolicitudInsumos()
        {
            InitializeComponent();
            lblMensaje.Text = "";
            lblMensajeAnular.Text = "";

            this.Load += frmSolicitudInsumos_Load;
            cmbInsumo.SelectedIndexChanged += cmbInsumo_SelectedIndexChanged;
            btnAgregar.Click += btnAgregar_Click;
            btnQuitar.Click += btnQuitar_Click;
            btnConfirmar.Click += btnConfirmar_Click;
            btnCancelar.Click += (s, e) => this.Close();
            btnAnular.Click += btnAnular_Click;
        }

        private void frmSolicitudInsumos_Load(object sender, EventArgs e)
        {
            dtpFecha.Value = DateTime.Today;
            txtSolicitante.Text = "Jefe de Cocina";
            txtEstado.Text = "Pendiente";
            CargarInsumos();
            CargarPedidos();
        }

        private void CargarInsumos()
        {
            try
            {
                DataTable dt = logPedidoInsumos.Instancia.ListarInsumosActivos();
                cmbInsumo.DataSource = dt;
                cmbInsumo.DisplayMember = "nombre";
                cmbInsumo.ValueMember = "idInsumo";
                MostrarStockInsumo();
            }
            catch (Exception ex)
            {
                lblMensaje.Text = "Error al cargar insumos: " + ex.Message;
            }
        }

        private void cmbInsumo_SelectedIndexChanged(object sender, EventArgs e) => MostrarStockInsumo();

        private void MostrarStockInsumo()
        {
            if (cmbInsumo.SelectedItem is DataRowView drv)
                txtStock.Text = Convert.ToDecimal(drv["stockAlmacen"]).ToString("N2");
            else
                txtStock.Text = "0.00";
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            lblMensaje.Text = "";
            if (!(cmbInsumo.SelectedItem is DataRowView drv))
            {
                lblMensaje.Text = "Seleccione un insumo.";
                return;
            }
            if (!decimal.TryParse(txtCantidad.Text.Trim(), out decimal cant) || cant <= 0)
            {
                lblMensaje.Text = "Ingrese una cantidad solicitada válida mayor a cero.";
                txtCantidad.Focus();
                return;
            }

            int idIns = Convert.ToInt32(drv["idInsumo"]);
            string nombre = drv["nombre"].ToString();
            string unidad = drv["unidadMedida"].ToString();
            decimal stock = Convert.ToDecimal(drv["stockAlmacen"]);

            var existente = _detalles.FirstOrDefault(d => d.idInsumo == idIns);
            if (existente != null)
                existente.cantidadSolicitada += cant;
            else
                _detalles.Add(new entDetallePedidoInsumos
                {
                    idInsumo = idIns,
                    insumo = nombre,
                    unidadMedida = unidad,
                    stockAlmacen = stock,
                    cantidadSolicitada = cant
                });

            txtCantidad.Clear();
            RefrescarDetalle();
        }

        private void btnQuitar_Click(object sender, EventArgs e)
        {
            if (dgvDetalle.CurrentRow == null) return;
            var det = (entDetallePedidoInsumos)dgvDetalle.CurrentRow.Tag;
            _detalles.Remove(det);
            RefrescarDetalle();
        }

        private void RefrescarDetalle()
        {
            dgvDetalle.Rows.Clear();
            int nro = 1;
            foreach (var d in _detalles)
            {
                int idx = dgvDetalle.Rows.Add(nro++, d.insumo, d.unidadMedida, d.stockAlmacen.ToString("N2"), d.cantidadSolicitada.ToString("N2"));
                dgvDetalle.Rows[idx].Tag = d;
            }
        }

        private void btnConfirmar_Click(object sender, EventArgs e)
        {
            try
            {
                lblMensaje.Text = "";
                var pedido = new entPedidoInsumos { Detalles = _detalles };
                int idPed = logPedidoInsumos.Instancia.RegistrarPedidoInsumos(pedido);
                MessageBox.Show($"Pedido de insumos #{idPed} registrado en estado Pendiente.",
                    "Solicitud de Insumos", MessageBoxButtons.OK, MessageBoxIcon.Information);

                _detalles.Clear();
                RefrescarDetalle();
                CargarPedidos();
            }
            catch (Exception ex)
            {
                lblMensaje.ForeColor = Color.Red;
                lblMensaje.Text = ex.Message;
            }
        }

        private void CargarPedidos()
        {
            try
            {
                dgvPedidos.Rows.Clear();
                var pedidos = logPedidoInsumos.Instancia.ListarPedidosInsumos();
                foreach (var p in pedidos)
                {
                    int idx = dgvPedidos.Rows.Add(p.idPedidoInsumos, p.fecha.ToString("dd/MM/yyyy"), p.usuario, p.estado);
                    dgvPedidos.Rows[idx].Tag = p;
                }
            }
            catch (Exception ex)
            {
                lblMensajeAnular.Text = "Error al listar pedidos: " + ex.Message;
            }
        }

        private void btnAnular_Click(object sender, EventArgs e)
        {
            try
            {
                lblMensajeAnular.Text = "";
                if (dgvPedidos.CurrentRow == null)
                {
                    lblMensajeAnular.Text = "Seleccione un pedido de la lista.";
                    return;
                }

                var ped = (entPedidoInsumos)dgvPedidos.CurrentRow.Tag;
                if (ped.estado != "Pendiente")
                {
                    lblMensajeAnular.Text = "El pedido ya fue atendido o anulado y no puede anularse.";
                    return;
                }

                if (MessageBox.Show($"¿Anular el pedido #{ped.idPedidoInsumos}?", "Confirmar",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    logPedidoInsumos.Instancia.AnularPedidoInsumos(ped.idPedidoInsumos);
                    MessageBox.Show("Pedido anulado.", "Solicitud de Insumos", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarPedidos();
                }
            }
            catch (Exception ex)
            {
                lblMensajeAnular.Text = ex.Message;
            }
        }
    }
}
