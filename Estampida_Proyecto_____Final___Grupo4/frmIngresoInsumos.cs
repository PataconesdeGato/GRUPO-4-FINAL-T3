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
    public partial class frmIngresoInsumos : Form
    {
        public frmIngresoInsumos()
        {
            InitializeComponent();
            lblMensaje.Text = "";
            lblMensajeAnular.Text = "";

            this.Load += frmIngresoInsumos_Load;
            cmbOrden.SelectedIndexChanged += cmbOrden_SelectedIndexChanged;
            btnConfirmar.Click += btnConfirmar_Click;
            btnCancelar.Click += (s, e) => this.Close();
            btnAnular.Click += btnAnular_Click;
        }

        private void frmIngresoInsumos_Load(object sender, EventArgs e)
        {
            colVerificacion.Items.Clear();
            colVerificacion.Items.AddRange("Aceptado", "Rechazado");

            colMotivo.Items.Clear();
            colMotivo.Items.AddRange("", "Calidad", "Peso");

            dtpFecha.Value = DateTime.Today;
            CargarOrdenesPendientes();
            CargarIngresos();
        }

        private void CargarOrdenesPendientes()
        {
            try
            {
                var ordenes = logOrdenCompra.Instancia.ListarOrdenesCompra()
                    .Where(o => o.estado == "Emitida" || o.estado == "RecibidaParcial")
                    .ToList();

                cmbOrden.DataSource = null;
                cmbOrden.DataSource = ordenes;
                cmbOrden.DisplayMember = "idOrdenCompra";
                cmbOrden.ValueMember = "idOrdenCompra";

                if (ordenes.Count == 0)
                {
                    txtProveedor.Text = "";
                    dgvVerificacion.Rows.Clear();
                    lblMensaje.Text = "No hay órdenes de compra pendientes de recepción.";
                }
            }
            catch (Exception ex)
            {
                lblMensaje.Text = "Error al cargar órdenes: " + ex.Message;
            }
        }

        private void cmbOrden_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbOrden.SelectedItem == null) return;
            var oc = (entOrdenCompra)cmbOrden.SelectedItem;
            txtProveedor.Text = oc.proveedor;

            dgvVerificacion.Rows.Clear();
            var detalles = logOrdenCompra.Instancia.ListarDetalleOrdenCompra(oc.idOrdenCompra);
            foreach (var d in detalles)
            {
                decimal pendiente = d.cantidad - d.cantidadRecibida;
                if (pendiente <= 0) continue;

                int idx = dgvVerificacion.Rows.Add(
                    d.insumo,
                    pendiente.ToString("N2"),
                    pendiente.ToString("N2"),
                    "0.00",
                    "Aceptado",
                    "");
                dgvVerificacion.Rows[idx].Tag = d;
            }
        }

        private void CargarIngresos()
        {
            try
            {
                dgvIngresos.Rows.Clear();
                DataTable dt = logIngresoInsumos.Instancia.ListarIngresosConProveedor();
                foreach (DataRow row in dt.Rows)
                {
                    int idx = dgvIngresos.Rows.Add(
                        row["idIngreso"],
                        Convert.ToDateTime(row["fecha"]).ToString("dd/MM/yyyy"),
                        row["idOrdenCompra"],
                        row["proveedor"],
                        row["tipoDocumento"] + " " + row["numeroDocumento"],
                        row["estado"]);
                    dgvIngresos.Rows[idx].Tag = Convert.ToInt32(row["idIngreso"]);
                }
            }
            catch (Exception ex)
            {
                lblMensajeAnular.Text = "Error al listar ingresos: " + ex.Message;
            }
        }

        private void btnConfirmar_Click(object sender, EventArgs e)
        {
            try
            {
                lblMensaje.Text = "";
                if (cmbOrden.SelectedItem == null)
                {
                    lblMensaje.Text = "Seleccione una orden de compra.";
                    return;
                }
                if (string.IsNullOrWhiteSpace(txtFactura.Text))
                {
                    lblMensaje.Text = "Ingrese el número de factura o guía.";
                    txtFactura.Focus();
                    return;
                }

                var oc = (entOrdenCompra)cmbOrden.SelectedItem;
                var detalles = new List<entDetalleIngreso>();
                var incidencias = new List<entIncidencia>();

                foreach (DataGridViewRow row in dgvVerificacion.Rows)
                {
                    var detOC = (entDetalleOrdenCompra)row.Tag;
                    decimal pedida = detOC.cantidad - detOC.cantidadRecibida;

                    decimal.TryParse(Convert.ToString(row.Cells[colRecibida.Index].Value), out decimal recibida);
                    decimal.TryParse(Convert.ToString(row.Cells[colPeso.Index].Value), out decimal peso);
                    string resultado = Convert.ToString(row.Cells[colVerificacion.Index].Value ?? "Aceptado");
                    string motivo = Convert.ToString(row.Cells[colMotivo.Index].Value ?? "");

                    if (recibida <= 0) continue;

                    if (resultado == "Aceptado" && recibida > pedida)
                    {
                        lblMensaje.Text = $"La cantidad recibida de '{detOC.insumo}' supera lo pendiente ({pedida:N2}).";
                        return;
                    }

                    detalles.Add(new entDetalleIngreso
                    {
                        idInsumo = detOC.idInsumo,
                        insumo = detOC.insumo,
                        cantidadRecibida = recibida,
                        peso = peso > 0 ? (decimal?)peso : null,
                        resultado = resultado
                    });

                    if (resultado == "Rechazado")
                    {
                        if (motivo != "Calidad" && motivo != "Peso")
                            motivo = "Calidad";

                        incidencias.Add(new entIncidencia
                        {
                            idInsumo = detOC.idInsumo,
                            insumo = detOC.insumo,
                            cantidad = recibida,
                            motivo = motivo
                        });
                    }
                }

                string doc = txtFactura.Text.Trim();
                string tipoDoc = doc.ToUpperInvariant().StartsWith("G") ? "Guia" : "Factura";

                var ingreso = new entIngresoInsumos
                {
                    idOrdenCompra = oc.idOrdenCompra,
                    tipoDocumento = tipoDoc,
                    numeroDocumento = doc,
                    Detalles = detalles,
                    Incidencias = incidencias
                };

                int idIng = logIngresoInsumos.Instancia.RegistrarIngreso(ingreso);
                MessageBox.Show($"Ingreso #{idIng} registrado correctamente. Stock actualizado.",
                    "Ingreso de Insumos", MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtFactura.Clear();
                CargarOrdenesPendientes();
                CargarIngresos();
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
                if (dgvIngresos.CurrentRow == null)
                {
                    lblMensajeAnular.Text = "Seleccione un ingreso de la lista.";
                    return;
                }

                int idIngreso = Convert.ToInt32(dgvIngresos.CurrentRow.Tag);
                if (MessageBox.Show($"¿Anular el ingreso #{idIngreso}?", "Confirmar",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    logIngresoInsumos.Instancia.AnularIngreso(idIngreso);
                    MessageBox.Show("Ingreso anulado y stock revertido.", "Ingreso de Insumos",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarOrdenesPendientes();
                    CargarIngresos();
                }
            }
            catch (Exception ex)
            {
                lblMensajeAnular.Text = ex.Message;
            }
        }
    }
}
