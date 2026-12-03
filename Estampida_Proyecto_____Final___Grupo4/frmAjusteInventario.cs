using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using CAPA_ENTDIDAD_;
using CAPA_LOGICA_;

namespace Estampida_Proyecto_____Final___Grupo4
{
    public partial class frmAjusteInventario : Form
    {
        private DataTable _dtDiferencias;

        public frmAjusteInventario()
        {
            InitializeComponent();
        }

        private void frmAjusteInventario_Load(object sender, EventArgs e)
        {
            cboMotivo.Items.Clear();
            cboMotivo.Items.AddRange(new object[] { "Merma", "Error de conteo", "Deterioro", "Faltante no justificado", "Sobrante" });
            cboMotivo.SelectedIndex = 0;

            lblResponsableValor.Text = "Jefe de Almacén";
            tsslUsuario.Text = "Usuario: Jefe de Almacén · " + DateTime.Now.ToString("dd/MM/yyyy HH:mm");

            dtpDesde.Value = DateTime.Today.AddMonths(-1);
            dtpHasta.Value = DateTime.Today;

            CargarReportes();
            CargarInsumosFiltro();
            ConsultarAjustes();
        }

        private void CargarReportes()
        {
            try
            {
                var reportes = logAjusteInventario.Instancia.ListarReportesDiferencias();
                cboReporte.DataSource = null;
                cboReporte.DataSource = reportes;
                cboReporte.DisplayMember = "DescripcionCombo";
                cboReporte.ValueMember = "idReporteDiferencias";
            }
            catch (Exception ex)
            {
                tsslListo.Text = "Error al cargar reportes: " + ex.Message;
            }
        }

        private void CargarInsumosFiltro()
        {
            try
            {
                DataTable dt = logPedidoInsumos.Instancia.ListarInsumosActivos();
                DataTable dtFiltro = dt.Copy();
                DataRow todos = dtFiltro.NewRow();
                todos["idInsumo"] = 0;
                todos["nombre"] = "-- Todos --";
                dtFiltro.Rows.InsertAt(todos, 0);

                cboInsumoFiltro.DataSource = dtFiltro;
                cboInsumoFiltro.DisplayMember = "nombre";
                cboInsumoFiltro.ValueMember = "idInsumo";
            }
            catch (Exception ex)
            {
                tsslListo.Text = "Error al cargar insumos: " + ex.Message;
            }
        }

        private void cboReporte_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!(cboReporte.SelectedItem is entReporteDiferencias rep)) return;

            if (string.IsNullOrEmpty(rep.decision))
            {
                lblDecisionValor.Text = "Pendiente de autorización";
                lblDecisionValor.ForeColor = Color.OrangeRed;
            }
            else
            {
                lblDecisionValor.Text = rep.decision;
                lblDecisionValor.ForeColor = rep.decision == "AjusteAutorizado"
                    ? Color.FromArgb(16, 124, 16)
                    : Color.OrangeRed;
            }

            _dtDiferencias = logAjusteInventario.Instancia.ListarDetalleDiferencias(rep.idInventarioFisico);
            cboInsumo.DataSource = _dtDiferencias;
            cboInsumo.DisplayMember = "insumo";
            cboInsumo.ValueMember = "idInsumo";
        }

        private void cboInsumo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!(cboInsumo.SelectedItem is DataRowView drv))
            {
                lblStockActualValor.Text = "0";
                lblStockResultanteValor.Text = "0";
                return;
            }

            decimal stockActual = Convert.ToDecimal(drv["stockAlmacen"]);
            decimal diferencia = Convert.ToDecimal(drv["diferencia"]);
            lblStockActualValor.Text = stockActual.ToString("N2");
            nudCantidad.Value = Math.Max(nudCantidad.Minimum, Math.Min(nudCantidad.Maximum, diferencia));
            ActualizarStockResultante();
        }

        private void nudCantidad_ValueChanged(object sender, EventArgs e) => ActualizarStockResultante();

        private void ActualizarStockResultante()
        {
            decimal.TryParse(lblStockActualValor.Text, out decimal stockActual);
            decimal resultante = stockActual + nudCantidad.Value;
            lblStockResultanteValor.Text = resultante.ToString("N2");
        }

        private void btnRegistrarAjuste_Click(object sender, EventArgs e)
        {
            try
            {
                if (!(cboReporte.SelectedItem is entReporteDiferencias rep))
                {
                    MessageBox.Show("Seleccione un reporte de diferencias.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (rep.decision != "AjusteAutorizado")
                {
                    var resp = MessageBox.Show(
                        "El reporte de diferencias aún no está autorizado por el Administrador.\n¿Desea autorizarlo ahora como Administrador para continuar?",
                        "Autorización requerida", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (resp != DialogResult.Yes) return;

                    logAjusteInventario.Instancia.AutorizarReporte(rep.idReporteDiferencias, txtObservacion.Text.Trim());
                    rep.decision = "AjusteAutorizado";
                    lblDecisionValor.Text = "AjusteAutorizado";
                    lblDecisionValor.ForeColor = Color.FromArgb(16, 124, 16);
                }

                if (cboInsumo.SelectedValue == null)
                {
                    MessageBox.Show("Seleccione un insumo con diferencia.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string motivo = cboMotivo.Text;
                if (!string.IsNullOrWhiteSpace(txtObservacion.Text))
                    motivo += " - " + txtObservacion.Text.Trim();

                var ajuste = new entAjusteInventario
                {
                    idReporteDiferencias = rep.idReporteDiferencias,
                    idInsumo = Convert.ToInt32(cboInsumo.SelectedValue),
                    cantidad = nudCantidad.Value,
                    motivo = motivo
                };

                int idAj = logAjusteInventario.Instancia.RegistrarAjuste(ajuste, rep.idInventarioFisico);
                MessageBox.Show($"Ajuste #{idAj} registrado. Stock actualizado e inventario cerrado como Ajustado.",
                    "Ajuste de Inventario", MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtObservacion.Clear();
                CargarReportes();
                ConsultarAjustes();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ConsultarAjustes()
        {
            try
            {
                int? idIns = null;
                if (cboInsumoFiltro.SelectedValue != null && int.TryParse(cboInsumoFiltro.SelectedValue.ToString(), out int parsed) && parsed > 0)
                    idIns = parsed;

                DataTable dt = logAjusteInventario.Instancia.ListarAjustes(dtpDesde.Value.Date, dtpHasta.Value.Date, idIns);
                dgvAjustes.Rows.Clear();
                foreach (DataRow row in dt.Rows)
                {
                    int idx = dgvAjustes.Rows.Add(
                        Convert.ToDateTime(row["fecha"]).ToString("dd/MM/yyyy HH:mm"),
                        row["insumo"],
                        Convert.ToDecimal(row["cantidad"]).ToString("N2"),
                        row["motivo"],
                        row["autorizadoPor"],
                        row["estado"]);
                    dgvAjustes.Rows[idx].Tag = Convert.ToInt32(row["idAjusteInventario"]);
                }
            }
            catch (Exception ex)
            {
                tsslListo.Text = "Error al consultar ajustes: " + ex.Message;
            }
        }

        private void btnConsultar_Click(object sender, EventArgs e) => ConsultarAjustes();

        private void btnLimpiarFiltro_Click(object sender, EventArgs e)
        {
            dtpDesde.Value = DateTime.Today.AddMonths(-1);
            dtpHasta.Value = DateTime.Today;
            if (cboInsumoFiltro.Items.Count > 0) cboInsumoFiltro.SelectedIndex = 0;
            ConsultarAjustes();
        }

        private void btnNuevoAjuste_Click(object sender, EventArgs e)
        {
            txtObservacion.Clear();
            nudCantidad.Value = 0;
            CargarReportes();
        }

        private void btnAnularAjuste_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvAjustes.CurrentRow == null || dgvAjustes.CurrentRow.Tag == null)
                {
                    MessageBox.Show("Seleccione un ajuste de la lista.", "Ajuste de Inventario", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int idAjuste = Convert.ToInt32(dgvAjustes.CurrentRow.Tag);
                if (MessageBox.Show($"¿Anular el ajuste #{idAjuste}?", "Confirmar",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    logAjusteInventario.Instancia.AnularAjuste(idAjuste);
                    MessageBox.Show("Ajuste anulado y stock revertido.", "Ajuste de Inventario", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ConsultarAjustes();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e) => Close();
    }
}
