using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using CAPA_ENTDIDAD_;
using CAPA_LOGICA_;

namespace Estampida_Proyecto_____Final___Grupo4
{
    public partial class frmOrdenCompra : Form
    {
        public frmOrdenCompra()
        {
            InitializeComponent();
            lblMensaje.Text = "";
            lblMensajeAnular.Text = "";

            this.Load += frmOrdenCompra_Load;
            dgvInsumos.CellValueChanged += dgvInsumos_CellValueChanged;
            dgvInsumos.CurrentCellDirtyStateChanged += dgvInsumos_CurrentCellDirtyStateChanged;
            btnConfirmar.Click += btnConfirmar_Click;
            btnCancelar.Click += (s, e) => this.Close();
            btnAnular.Click += btnAnular_Click;
        }

        private void frmOrdenCompra_Load(object sender, EventArgs e)
        {
            CargarProveedores();
            CargarInsumosBajoMinimo();
            CargarOrdenes();
            txtEstado.Text = "Emitida";
            dtpFecha.Value = DateTime.Today;
            dtpEntrega.Value = DateTime.Today.AddDays(2);
        }

        private void CargarProveedores()
        {
            try
            {
                var proveedores = logProvedor.Instancia.ListarProveedor(true);
                cmbProveedor.DataSource = proveedores;
                cmbProveedor.DisplayMember = "razonSocial";
                cmbProveedor.ValueMember = "idProveedor";
                if (proveedores.Count == 0)
                    lblMensaje.Text = "No hay proveedores activos registrados.";
            }
            catch (Exception ex)
            {
                lblMensaje.Text = "Error al cargar proveedores: " + ex.Message;
            }
        }

        private void CargarInsumosBajoMinimo()
        {
            try
            {
                dgvInsumos.Rows.Clear();
                DataTable dt = logOrdenCompra.Instancia.ListarInsumosBajoMinimo();
                if (dt.Rows.Count == 0)
                {
                    lblMensaje.Text = "No existen insumos por reponer (todos sobre el stock mínimo).";
                    return;
                }

                foreach (DataRow row in dt.Rows)
                {
                    decimal stockAct = Convert.ToDecimal(row["stockAlmacen"]);
                    decimal stockMin = Convert.ToDecimal(row["stockMinimo"]);
                    decimal sugerido = Math.Max(1, stockMin - stockAct + 5);

                    int idx = dgvInsumos.Rows.Add(
                        false,
                        row["nombre"].ToString(),
                        row["unidadMedida"].ToString(),
                        stockAct.ToString("N2"),
                        stockMin.ToString("N2"),
                        sugerido.ToString("N2"),
                        "0.00",
                        "0.00");
                    dgvInsumos.Rows[idx].Tag = Convert.ToInt32(row["idInsumo"]);
                }
                RecalcularTotal();
            }
            catch (Exception ex)
            {
                lblMensaje.Text = "Error al cargar insumos: " + ex.Message;
            }
        }

        private void CargarOrdenes()
        {
            try
            {
                dgvOrdenes.Rows.Clear();
                var ordenes = logOrdenCompra.Instancia.ListarOrdenesCompra();
                foreach (var oc in ordenes)
                {
                    int idx = dgvOrdenes.Rows.Add(
                        oc.idOrdenCompra,
                        oc.fecha.ToString("dd/MM/yyyy"),
                        oc.proveedor,
                        oc.total.ToString("N2"),
                        oc.estado);
                    dgvOrdenes.Rows[idx].Tag = oc;
                }
            }
            catch (Exception ex)
            {
                lblMensajeAnular.Text = "Error al listar órdenes: " + ex.Message;
            }
        }

        private void dgvInsumos_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dgvInsumos.IsCurrentCellDirty)
                dgvInsumos.CommitEdit(DataGridViewDataErrorContexts.Commit);
        }

        private void dgvInsumos_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            RecalcularFilaYTotal(e.RowIndex);
        }

        private void RecalcularFilaYTotal(int rowIndex)
        {
            var row = dgvInsumos.Rows[rowIndex];
            decimal cant = 0, precio = 0;
            decimal.TryParse(Convert.ToString(row.Cells[colCantidad.Index].Value), out cant);
            decimal.TryParse(Convert.ToString(row.Cells[colPrecio.Index].Value), out precio);
            row.Cells[colImporte.Index].Value = (cant * precio).ToString("N2");
            RecalcularTotal();
        }

        private void RecalcularTotal()
        {
            decimal total = 0;
            foreach (DataGridViewRow row in dgvInsumos.Rows)
            {
                bool incluir = Convert.ToBoolean(row.Cells[colIncluir.Index].Value ?? false);
                if (!incluir) continue;

                decimal imp = 0;
                decimal.TryParse(Convert.ToString(row.Cells[colImporte.Index].Value), out imp);
                total += imp;
            }
            txtTotal.Text = total.ToString("N2");
        }

        private void btnConfirmar_Click(object sender, EventArgs e)
        {
            try
            {
                lblMensaje.Text = "";
                if (cmbProveedor.SelectedValue == null)
                {
                    lblMensaje.Text = "Seleccione un proveedor.";
                    return;
                }

                var detalles = new List<entDetalleOrdenCompra>();
                foreach (DataGridViewRow row in dgvInsumos.Rows)
                {
                    bool incluir = Convert.ToBoolean(row.Cells[colIncluir.Index].Value ?? false);
                    if (!incluir) continue;

                    decimal.TryParse(Convert.ToString(row.Cells[colCantidad.Index].Value), out decimal cant);
                    decimal.TryParse(Convert.ToString(row.Cells[colPrecio.Index].Value), out decimal precio);

                    detalles.Add(new entDetalleOrdenCompra
                    {
                        idInsumo = Convert.ToInt32(row.Tag),
                        insumo = Convert.ToString(row.Cells[colInsumo.Index].Value),
                        cantidad = cant,
                        precioUnitario = precio
                    });
                }

                var oc = new entOrdenCompra
                {
                    idProveedor = Convert.ToInt32(cmbProveedor.SelectedValue),
                    fechaEstimadaEntrega = dtpEntrega.Value.Date,
                    Detalles = detalles
                };

                int idOC = logOrdenCompra.Instancia.RegistrarOrdenCompra(oc);
                MessageBox.Show($"Orden de compra #{idOC} registrada en estado Emitida.", "Orden de Compra",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                CargarInsumosBajoMinimo();
                CargarOrdenes();
            }
            catch (Exception ex)
            {
                lblMensaje.ForeColor = Color.Red;
                lblMensaje.Text = ex.Message;
            }
        }

        private void btnAnular_Click(object sender, EventArgs e)
        {
            try
            {
                lblMensajeAnular.Text = "";
                if (dgvOrdenes.CurrentRow == null)
                {
                    lblMensajeAnular.Text = "Seleccione una orden de compra de la lista.";
                    return;
                }

                var oc = (entOrdenCompra)dgvOrdenes.CurrentRow.Tag;
                if (oc.estado != "Emitida")
                {
                    lblMensajeAnular.Text = "Solo se pueden anular órdenes en estado Emitida.";
                    return;
                }

                if (MessageBox.Show($"¿Anular la orden #{oc.idOrdenCompra}?", "Confirmar",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    logOrdenCompra.Instancia.AnularOrdenCompra(oc.idOrdenCompra);
                    MessageBox.Show("Orden de compra anulada.", "Orden de Compra", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarOrdenes();
                }
            }
            catch (Exception ex)
            {
                lblMensajeAnular.Text = ex.Message;
            }
        }
    }
}
