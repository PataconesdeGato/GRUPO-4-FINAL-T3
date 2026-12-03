using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using CAPA_ENTDIDAD_;
using CAPA_LOGICA_;

namespace Estampida_Proyecto_____Final___Grupo4
{
    public partial class Inventario_Fisico : Form
    {
        private int _idInventarioActual = 0;
        private DataTable _dtInsumos;
        private List<entDetalleInventario> _detalles = new List<entDetalleInventario>();

        public Inventario_Fisico()
        {
            InitializeComponent();
        }

        private void frmInventarioFisico_Load(object sender, EventArgs e)
        {
            dtpFecha.Value = DateTime.Today;
            lblNumeroValor.Text = "Nuevo";
            lblResponsableValor.Text = "Jefe de Almacén";
            lblEstadoValor.Text = "Sin programar";
            tsslUsuario.Text = "Usuario: Jefe de Almacén · " + DateTime.Now.ToString("dd/MM/yyyy HH:mm");

            CargarCategorias();
            CargarInsumosBase();
        }

        private void CargarCategorias()
        {
            try
            {
                DataTable dt = logInventarioFisico.Instancia.ListarCategoriasInsumo();
                DataTable dtCombo = dt.Copy();
                DataRow rowTodas = dtCombo.NewRow();
                rowTodas["idCategoriaInsumo"] = 0;
                rowTodas["nombre"] = "-- Todas --";
                dtCombo.Rows.InsertAt(rowTodas, 0);

                cboCategoria.DataSource = dtCombo;
                cboCategoria.DisplayMember = "nombre";
                cboCategoria.ValueMember = "idCategoriaInsumo";
            }
            catch (Exception ex)
            {
                tsslListo.Text = "Error al cargar categorías: " + ex.Message;
            }
        }

        private void CargarInsumosBase()
        {
            try
            {
                _dtInsumos = logInventarioFisico.Instancia.ListarInsumosParaConteo();
                _detalles.Clear();
                foreach (DataRow row in _dtInsumos.Rows)
                {
                    decimal stock = Convert.ToDecimal(row["stockAlmacen"]);
                    _detalles.Add(new entDetalleInventario
                    {
                        idInsumo = Convert.ToInt32(row["idInsumo"]),
                        insumo = row["nombre"].ToString(),
                        stockRegistrado = stock,
                        stockContado = stock,
                        causa = ""
                    });
                }
                RefrescarGrilla();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar insumos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RefrescarGrilla()
        {
            if (_dtInsumos == null) return;
            dgvConteo.Rows.Clear();

            int idCat = 0;
            if (cboCategoria.SelectedValue != null && int.TryParse(cboCategoria.SelectedValue.ToString(), out int parsed))
                idCat = parsed;
            string filtro = txtBuscarInsumo.Text.Trim().ToLowerInvariant();

            int conDiferencia = 0;
            foreach (var det in _detalles)
            {
                DataRow[] match = _dtInsumos.Select($"idInsumo = {det.idInsumo}");
                if (match.Length == 0) continue;
                int rowCat = Convert.ToInt32(match[0]["idCategoriaInsumo"]);

                if (idCat > 0 && rowCat != idCat) continue;
                if (!string.IsNullOrEmpty(filtro) && !det.insumo.ToLowerInvariant().Contains(filtro)) continue;

                int idx = dgvConteo.Rows.Add(
                    det.insumo,
                    det.stockRegistrado.ToString("N2"),
                    det.stockContado.ToString("N2"),
                    det.diferencia.ToString("N2"),
                    det.causa);
                dgvConteo.Rows[idx].Tag = det;

                if (det.diferencia != 0)
                {
                    conDiferencia++;
                    dgvConteo.Rows[idx].DefaultCellStyle.ForeColor = Color.Red;
                }
            }

            lblResumenValor.Text = $"{_detalles.Count} insumos · {conDiferencia} con diferencia";
        }

        private void btnProgramar_Click(object sender, EventArgs e)
        {
            try
            {
                _idInventarioActual = logInventarioFisico.Instancia.ProgramarInventario(dtpFecha.Value.Date);
                lblNumeroValor.Text = _idInventarioActual.ToString("D4");
                lblEstadoValor.Text = "Programado";
                tsslListo.Text = $"Inventario #{_idInventarioActual} programado.";
                CargarInsumosBase();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al programar inventario: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtBuscarInsumo_TextChanged(object sender, EventArgs e) => RefrescarGrilla();
        private void cboCategoria_SelectedIndexChanged(object sender, EventArgs e) => RefrescarGrilla();

        private void dgvConteo_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvConteo.Rows[e.RowIndex];
            var det = (entDetalleInventario)row.Tag;

            if (decimal.TryParse(Convert.ToString(row.Cells[colStockContado.Index].Value), out decimal contado) && contado >= 0)
                det.stockContado = contado;
            else
                row.Cells[colStockContado.Index].Value = det.stockContado.ToString("N2");

            det.causa = Convert.ToString(row.Cells[colCausa.Index].Value ?? "");
            row.Cells[colDiferencia.Index].Value = det.diferencia.ToString("N2");
            row.DefaultCellStyle.ForeColor = det.diferencia != 0 ? Color.Red : Color.Black;

            int conDif = 0;
            foreach (var d in _detalles) if (d.diferencia != 0) conDif++;
            lblResumenValor.Text = $"{_detalles.Count} insumos · {conDif} con diferencia";
        }

        private void btnGuardarConteo_Click(object sender, EventArgs e)
        {
            try
            {
                logInventarioFisico.Instancia.GuardarConteo(_idInventarioActual, _detalles);
                tsslListo.Text = $"Conteo guardado para Inventario #{_idInventarioActual}.";
                MessageBox.Show("Conteo guardado correctamente.", "Inventario Físico", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnComparar_Click(object sender, EventArgs e)
        {
            RefrescarGrilla();
            tsslListo.Text = "Comparación actualizada.";
        }

        private void btnRegistrarConforme_Click(object sender, EventArgs e)
        {
            try
            {
                logInventarioFisico.Instancia.RegistrarConforme(_idInventarioActual, _detalles);
                lblEstadoValor.Text = "Conforme";
                tsslListo.Text = $"Inventario #{_idInventarioActual} cerrado como Conforme.";
                MessageBox.Show("Inventario físico registrado como Conforme.", "Inventario Físico",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnGenerarReporte_Click(object sender, EventArgs e)
        {
            try
            {
                logInventarioFisico.Instancia.GenerarReporteDiferencias(_idInventarioActual, _detalles);
                lblEstadoValor.Text = "ConDiferencias";
                tsslListo.Text = $"Reporte de diferencias generado para Inventario #{_idInventarioActual}.";
                MessageBox.Show("Reporte de diferencias generado y notificado al Administrador.",
                    "Inventario Físico", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnAnularInventario_Click(object sender, EventArgs e)
        {
            try
            {
                if (MessageBox.Show("¿Seguro de anular este inventario físico?", "Confirmar",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    if (logInventarioFisico.Instancia.AnularInventario(_idInventarioActual))
                    {
                        lblEstadoValor.Text = "Anulado";
                        tsslListo.Text = $"Inventario #{_idInventarioActual} anulado.";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e) => Close();
    }
}
