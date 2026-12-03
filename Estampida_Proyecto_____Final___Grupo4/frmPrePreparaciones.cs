using System;
using System.Drawing;
using System.Windows.Forms;
using CAPA_ENTDIDAD_;
using CAPA_LOGICA_;

namespace Estampida_Proyecto_____Final___Grupo4
{
    public partial class frmPrePreparaciones : Form
    {
        private int idSeleccionado = 0;

        public frmPrePreparaciones()
        {
            InitializeComponent();
        }

        private void frmPrePreparaciones_Load(object sender, EventArgs e)
        {
            CargarCombos();
            ListarPrePreparaciones();
        }

        private void CargarCombos()
        {
            try
            {
                cboInsumo.DataSource = log_Preparacion.Instancia.ListarInsumosCombo();
                cboInsumo.DisplayMember = "nombre";
                cboInsumo.ValueMember = "idInsumo";

                cboUsuario.DataSource = log_Preparacion.Instancia.CargarUsuarios();
                cboUsuario.DisplayMember = "usuario";
                cboUsuario.ValueMember = "idUsuario";

                // Estados permitidos según el CHECK de tu tabla core.PrePreparaciones
                cboEstado.Items.Clear();
                cboEstado.Items.AddRange(new object[] { "Pendiente", "EnProceso", "Completado", "Anulado" });
                cboEstado.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar listas: " + ex.Message, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ListarPrePreparaciones()
        {
            try
            {
                dgvPrePreparaciones.DataSource = log_PrePreparacion.Instancia.ListarPrePreparacion();

                if (dgvPrePreparaciones.Columns["idInsumo"] != null)
                    dgvPrePreparaciones.Columns["idInsumo"].Visible = false;
                if (dgvPrePreparaciones.Columns["idUsuario"] != null)
                    dgvPrePreparaciones.Columns["idUsuario"].Visible = false;

                // Colorear filas según estado
                foreach (DataGridViewRow row in dgvPrePreparaciones.Rows)
                {
                    string est = row.Cells["estado"].Value?.ToString();
                    if (est == "Completado") row.DefaultCellStyle.BackColor = Color.Honeydew;
                    else if (est == "EnProceso") row.DefaultCellStyle.BackColor = Color.LightYellow;
                    else if (est == "Anulado") row.DefaultCellStyle.BackColor = Color.MistyRose;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al listar pre-preparaciones: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            try
            {
                if (cboInsumo.SelectedValue == null || cboUsuario.SelectedValue == null)
                {
                    MessageBox.Show("Seleccione un insumo y un usuario responsable.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                ent_PrePreparacion pre = new ent_PrePreparacion();
                pre.idInsumo = Convert.ToInt32(cboInsumo.SelectedValue);
                pre.cantidad = numCantidad.Value;
                pre.idUsuario = Convert.ToInt32(cboUsuario.SelectedValue);
                pre.observacion = txtObservacion.Text.Trim();

                log_PrePreparacion.Instancia.RegistrarPrePreparacion(pre);

                MessageBox.Show("Pre-preparación registrada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarCampos();
                ListarPrePreparaciones();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo registrar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Al hacer clic en una fila de la tabla, captura su ID y estado actual
        private void dgvPrePreparaciones_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow fila = dgvPrePreparaciones.Rows[e.RowIndex];
            idSeleccionado = Convert.ToInt32(fila.Cells["idPrePreparacion"].Value);
            string estadoActual = fila.Cells["estado"].Value.ToString();

            lblSeleccionado.Text = $"Registro seleccionado: #{idSeleccionado}";
            cboEstado.SelectedItem = estadoActual;
            btnCambiarEstado.Enabled = true;
        }

        // Botón para actualizar el estado de Pendiente -> EnProceso / Completado / Anulado
        private void btnCambiarEstado_Click(object sender, EventArgs e)
        {
            try
            {
                if (idSeleccionado <= 0)
                {
                    MessageBox.Show("Haga clic en un registro de la tabla para cambiar su estado.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string nuevoEstado = cboEstado.SelectedItem.ToString();
                log_PrePreparacion.Instancia.CambiarEstadoPrePreparacion(idSeleccionado, nuevoEstado);

                MessageBox.Show($"Estado del registro #{idSeleccionado} actualizado a '{nuevoEstado}'.", "Actualizado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarCampos();
                ListarPrePreparaciones();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cambiar estado: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            CargarCombos();
            ListarPrePreparaciones();
        }

        private void LimpiarCampos()
        {
            idSeleccionado = 0;
            lblSeleccionado.Text = "Registro seleccionado: Ninguno";
            btnCambiarEstado.Enabled = false;
            numCantidad.Value = 0;
            txtObservacion.Clear();
            if (cboInsumo.Items.Count > 0) cboInsumo.SelectedIndex = 0;
        }
    }
}
