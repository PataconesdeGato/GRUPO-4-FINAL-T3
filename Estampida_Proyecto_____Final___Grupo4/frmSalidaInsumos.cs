using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using CAPA_ENTDIDAD_;
using CAPA_LOGICA_;

namespace Estampida_Proyecto_____Final___Grupo4
{
    public partial class frmSalidaInsumos : Form
    {
        private entPedidoInsumos _pedidoSeleccionado = null;

        public frmSalidaInsumos()
        {
            InitializeComponent();
            lblAlerta.Text = "";

            this.Load += frmSalidaInsumos_Load;
            dgvPendientes.SelectionChanged += dgvPendientes_SelectionChanged;
            btnRegistrar.Click += btnRegistrar_Click;
            btnCancelar.Click += (s, e) => this.Close();
        }

        private void frmSalidaInsumos_Load(object sender, EventArgs e)
        {
            CargarPendientes();
        }

        private void CargarPendientes()
        {
            try
            {
                dgvPendientes.Rows.Clear();
                dgvDetalle.Rows.Clear();
                _pedidoSeleccionado = null;
                lblAlerta.Text = "";

                var pedidos = logPedidoInsumos.Instancia.ListarPedidosInsumos()
                    .Where(p => p.estado == "Pendiente")
                    .ToList();

                foreach (var p in pedidos)
                {
                    int idx = dgvPendientes.Rows.Add(p.idPedidoInsumos, p.fecha.ToString("dd/MM/yyyy"), p.usuario, p.estado);
                    dgvPendientes.Rows[idx].Tag = p;
                }

                if (pedidos.Count == 0)
                    lblAlerta.Text = "No hay pedidos de insumos pendientes.";
            }
            catch (Exception ex)
            {
                lblAlerta.Text = "Error al cargar pedidos pendientes: " + ex.Message;
            }
        }

        private void dgvPendientes_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvPendientes.CurrentRow == null || dgvPendientes.CurrentRow.Tag == null) return;

            _pedidoSeleccionado = (entPedidoInsumos)dgvPendientes.CurrentRow.Tag;
            txtFecha.Text = DateTime.Today.ToString("dd/MM/yyyy");
            txtHora.Text = DateTime.Now.ToString("HH:mm");
            txtPedido.Text = _pedidoSeleccionado.idPedidoInsumos.ToString();
            txtResponsable.Text = "Jefe de Almacén";

            CargarDetallePedido(_pedidoSeleccionado.idPedidoInsumos);
        }

        private void CargarDetallePedido(int idPedidoInsumos)
        {
            dgvDetalle.Rows.Clear();
            lblAlerta.Text = "";
            bool hayDesabastecimiento = false;

            var detalles = logPedidoInsumos.Instancia.ListarDetallePedidoInsumos(idPedidoInsumos);
            foreach (var d in detalles)
            {
                bool suficiente = d.stockAlmacen >= d.cantidadSolicitada;
                if (!suficiente) hayDesabastecimiento = true;

                string estadoStock = suficiente ? "Stock suficiente" : "Desabastecimiento";
                int idx = dgvDetalle.Rows.Add(
                    d.insumo,
                    d.unidadMedida,
                    d.cantidadSolicitada.ToString("N2"),
                    d.stockAlmacen.ToString("N2"),
                    d.cantidadSolicitada.ToString("N2"),
                    estadoStock);
                dgvDetalle.Rows[idx].Tag = d;

                if (!suficiente)
                    dgvDetalle.Rows[idx].DefaultCellStyle.ForeColor = Color.Red;
            }

            if (hayDesabastecimiento)
                lblAlerta.Text = "Alerta de desabastecimiento: uno o más insumos no cuentan con stock suficiente en almacén.";
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            try
            {
                if (_pedidoSeleccionado == null)
                {
                    MessageBox.Show("Seleccione un pedido de insumos pendiente.", "Salida de Insumos",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var detallesSalida = new List<entDetalleSalida>();
                foreach (DataGridViewRow row in dgvDetalle.Rows)
                {
                    var detPed = (entDetallePedidoInsumos)row.Tag;
                    decimal.TryParse(Convert.ToString(row.Cells[colEntregada.Index].Value), out decimal entregada);

                    if (detPed.stockAlmacen < entregada)
                    {
                        logSalidaInsumos.Instancia.MarcarDesabastecimiento(_pedidoSeleccionado.idPedidoInsumos);
                        lblAlerta.Text = $"Stock insuficiente para '{detPed.insumo}' (Solicitado: {entregada:N2}, Disponible: {detPed.stockAlmacen:N2}).";
                        MessageBox.Show(lblAlerta.Text + "\nEl pedido pasó a estado 'ConDesabastecimiento'.",
                            "Alerta de Desabastecimiento", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        CargarPendientes();
                        return;
                    }

                    detallesSalida.Add(new entDetalleSalida
                    {
                        idInsumo = detPed.idInsumo,
                        insumo = detPed.insumo,
                        cantidadEntregada = entregada
                    });
                }

                var salida = new entSalidaInsumos
                {
                    idPedidoInsumos = _pedidoSeleccionado.idPedidoInsumos,
                    Detalles = detallesSalida
                };

                int idSalida = logSalidaInsumos.Instancia.RegistrarSalidaInsumos(salida);
                MessageBox.Show($"Salida #{idSalida} registrada.\nStock descontado de almacén, nota de insumos generada y pedido marcado como Atendido.",
                    "Salida de Insumos", MessageBoxButtons.OK, MessageBoxIcon.Information);

                CargarPendientes();
            }
            catch (Exception ex)
            {
                lblAlerta.Text = ex.Message;
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
