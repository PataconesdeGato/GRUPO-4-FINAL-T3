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
    public partial class PedidoInsumos : Form
    {
        private int _idInsumoSeleccionado = 0;
        private string _nombreInsumoSeleccionado = "";
        private string _unidadSeleccionada = "";
        private decimal _stockSeleccionado = 0;
        private List<entDetallePedidoInsumos> _detalles = new List<entDetallePedidoInsumos>();

        public PedidoInsumos()
        {
            InitializeComponent();
            lblMensaje.Text = "";

            this.Load += PedidoInsumos_Load;
            dgvInsumos.SelectionChanged += dgvInsumos_SelectionChanged;
            btnAgregar.Click += btnAgregar_Click;
            btnQuitar.Click += btnQuitar_Click;
            btnRegistrar.Click += btnRegistrar_Click;
            btnCancelar.Click += (s, e) => this.Close();
        }

        private void PedidoInsumos_Load(object sender, EventArgs e)
        {
            dtpFecha.Value = DateTime.Today;
            CargarInsumosBajoMinimo();
        }

        private void CargarInsumosBajoMinimo()
        {
            try
            {
                dgvInsumos.Rows.Clear();
                DataTable dt = logPedidoInsumos.Instancia.ListarInsumosBajoMinimoCocina();
                if (dt.Rows.Count == 0)
                    dt = logPedidoInsumos.Instancia.ListarInsumosActivos();

                foreach (DataRow row in dt.Rows)
                {
                    int idx = dgvInsumos.Rows.Add(
                        row["nombre"].ToString(),
                        row["unidadMedida"].ToString(),
                        Convert.ToDecimal(row["stockCocina"]).ToString("N2"),
                        Convert.ToDecimal(row["stockMinimo"]).ToString("N2"));
                    dgvInsumos.Rows[idx].Tag = row;
                }
            }
            catch (Exception ex)
            {
                lblMensaje.Text = "Error al cargar insumos: " + ex.Message;
            }
        }

        private void dgvInsumos_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvInsumos.CurrentRow == null || dgvInsumos.CurrentRow.Tag == null) return;
            DataRow row = (DataRow)dgvInsumos.CurrentRow.Tag;
            _idInsumoSeleccionado = Convert.ToInt32(row["idInsumo"]);
            _nombreInsumoSeleccionado = row["nombre"].ToString();
            _unidadSeleccionada = row["unidadMedida"].ToString();
            _stockSeleccionado = Convert.ToDecimal(row["stockAlmacen"]);

            lblInsumoSelValor.Text = _nombreInsumoSeleccionado;
            cboUnidad.Items.Clear();
            cboUnidad.Items.Add(_unidadSeleccionada);
            cboUnidad.SelectedIndex = 0;
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            lblMensaje.Text = "";
            if (_idInsumoSeleccionado <= 0)
            {
                lblMensaje.Text = "Seleccione un insumo de la lista.";
                return;
            }
            decimal cant = nudCantidad.Value;
            if (cant <= 0)
            {
                lblMensaje.Text = "La cantidad debe ser mayor a cero.";
                return;
            }

            var existente = _detalles.FirstOrDefault(d => d.idInsumo == _idInsumoSeleccionado);
            if (existente != null)
                existente.cantidadSolicitada += cant;
            else
                _detalles.Add(new entDetallePedidoInsumos
                {
                    idInsumo = _idInsumoSeleccionado,
                    insumo = _nombreInsumoSeleccionado,
                    unidadMedida = _unidadSeleccionada,
                    stockAlmacen = _stockSeleccionado,
                    cantidadSolicitada = cant
                });

            nudCantidad.Value = 1;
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
            foreach (var d in _detalles)
            {
                int idx = dgvDetalle.Rows.Add(d.insumo, d.unidadMedida, d.cantidadSolicitada.ToString("N2"));
                dgvDetalle.Rows[idx].Tag = d;
            }
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            try
            {
                lblMensaje.Text = "";
                var ped = new entPedidoInsumos { Detalles = _detalles };
                int idPed = logPedidoInsumos.Instancia.RegistrarPedidoInsumos(ped);
                MessageBox.Show($"Pedido de insumos #{idPed} registrado y enviado a Almacén.",
                    "Pedido de Insumos", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _detalles.Clear();
                RefrescarDetalle();
            }
            catch (Exception ex)
            {
                lblMensaje.ForeColor = Color.Red;
                lblMensaje.Text = ex.Message;
            }
        }
    }
}
