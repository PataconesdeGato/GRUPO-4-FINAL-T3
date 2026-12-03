using System;
using System.Windows.Forms;
using CAPA_ENTDIDAD_;
using CAPA_LOGICA_;

namespace CAPA_PRESENTACION_
{
    public partial class frmPrePreparaciones : Form
    {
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
                // Cargar insumos activos desde Lógica
                cboInsumo.DataSource = log_Preparacion.Instancia.ListarInsumosCombo();
                cboInsumo.DisplayMember = "nombre";
                cboInsumo.ValueMember = "idInsumo";

                // Cargar usuarios responsables
                cboUsuario.DataSource = log_Preparacion.Instancia.CargarUsuarios();
                cboUsuario.DisplayMember = "usuario";
                cboUsuario.ValueMember = "idUsuario";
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

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            CargarCombos();
            ListarPrePreparaciones();
        }

        private void LimpiarCampos()
        {
            numCantidad.Value = 0;
            txtObservacion.Clear();
            if (cboInsumo.Items.Count > 0) cboInsumo.SelectedIndex = 0;
        }
    }
}