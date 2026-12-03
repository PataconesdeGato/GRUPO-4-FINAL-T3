using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using CAPA_ENTDIDAD_;
using CAPA_LOGICA_;

namespace CAPA_PRESENTACION_
{
    public partial class frmPreparacion : Form
    {
        private int idPedidoSeleccionado = 0;

        public frmPreparacion()
        {
            InitializeComponent();
        }

        private void frmPreparacion_Load(object sender, EventArgs e)
        {
            CargarPedidosPendientes();
            CargarChefsYUsuarios();
            ListarPreparacionesRegistradas();
            CargarCombosPrePreparacion();
            ListarPrePreparaciones();
            ResetearFlujo();
        }

        private void ResetearFlujo()
        {
            idPedidoSeleccionado = 0;
            lblPedidoActual.Text = "Seleccione un pedido de la izquierda...";
            btnConfirmarPedido.Enabled = false;
            cboChef.Enabled = false;
            btnIniciarPreparacion.Enabled = false;
            dgvDetallePlatos.DataSource = null;
            dgvInsumosReceta.DataSource = null;
        }

        private void CargarPedidosPendientes()
        {
            try
            {
                DataTable dtPedidos = log_Preparacion.Instancia.CargarPedidos();
                if (dtPedidos.Rows.Count == 0)
                {
                    MessageBox.Show("No hay pedidos pendientes en este momento.", "Cocina", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                dgvPedidosPendientes.DataSource = dtPedidos;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar pedidos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarChefsYUsuarios()
        {
            try
            {
                DataTable dtEmpleados = log_Preparacion.Instancia.CargarChefs();
                DataView dvChefs = new DataView(dtEmpleados);
                dvChefs.RowFilter = "cargo IN ('Chef', 'JefeCocina')";
                cboChef.DataSource = dvChefs;
                cboChef.DisplayMember = "nombres";
                cboChef.ValueMember = "idEmpleado";

                DataTable dtUsuarios = log_Preparacion.Instancia.CargarUsuarios();
                cboUsuario.DataSource = dtUsuarios;
                cboUsuario.DisplayMember = "usuario";
                cboUsuario.ValueMember = "idUsuario";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar personal: " + ex.Message, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ListarPreparacionesRegistradas()
        {
            dgvHistorialPreparacion.DataSource = log_Preparacion.Instancia.ListarPreparacion();
            if (dgvHistorialPreparacion.Columns["idChef"] != null)
                dgvHistorialPreparacion.Columns["idChef"].Visible = false;
        }

        private void dgvPedidosPendientes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            try
            {
                DataGridViewRow fila = dgvPedidosPendientes.Rows[e.RowIndex];
                idPedidoSeleccionado = Convert.ToInt32(fila.Cells["idPedido"].Value);
                string mesa = fila.Cells["numeroMesa"].Value.ToString();

                lblPedidoActual.Text = $"Pedido #{idPedidoSeleccionado}  |  Mesa {mesa}";

                // Platos y modificaciones
                dgvDetallePlatos.DataSource = log_Preparacion.Instancia.ListarDetallePedido(idPedidoSeleccionado);

                // Insumos requeridos según receta vs stock disponible en cocina
                dgvInsumosReceta.DataSource = log_Preparacion.Instancia.ObtenerInsumosPorPedido(idPedidoSeleccionado);
                if (dgvInsumosReceta.Columns["idInsumo"] != null)
                    dgvInsumosReceta.Columns["idInsumo"].Visible = false;

                foreach (DataGridViewRow row in dgvInsumosReceta.Rows)
                {
                    if (row.Cells["EstadoStock"].Value?.ToString() == "Falta Stock")
                        row.DefaultCellStyle.BackColor = Color.MistyRose;
                    else
                        row.DefaultCellStyle.BackColor = Color.Honeydew;
                }

                btnConfirmarPedido.Enabled = true;
                cboChef.Enabled = false;
                btnIniciarPreparacion.Enabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al leer detalle del pedido: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnConfirmarPedido_Click(object sender, EventArgs e)
        {
            if (idPedidoSeleccionado <= 0) return;

            if (cboChef.Items.Count == 0)
            {
                MessageBox.Show("No hay chefs disponibles en este turno.", "Sin Chefs", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnConfirmarPedido.Enabled = false;
            cboChef.Enabled = true;
            btnIniciarPreparacion.Enabled = true;

            MessageBox.Show($"Pedido #{idPedidoSeleccionado} verificado.\nSeleccione el Chef y pulse 'Iniciar Preparación'.",
                "Verificación Registrada", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnIniciarPreparacion_Click(object sender, EventArgs e)
        {
            try
            {
                if (idPedidoSeleccionado <= 0 || cboChef.SelectedValue == null || cboUsuario.SelectedValue == null)
                {
                    MessageBox.Show("Verifique que haya seleccionado un pedido, un chef y un usuario.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                ent_Preparacion prep = new ent_Preparacion();
                prep.idPedido = idPedidoSeleccionado;
                prep.idChef = Convert.ToInt32(cboChef.SelectedValue);
                prep.idUsuario = Convert.ToInt32(cboUsuario.SelectedValue);

                // Registra preparación y descuenta stock automáticamente en BD
                log_Preparacion.Instancia.RegistrarPreparacion(prep);

                MessageBox.Show(
                    $"✔ Preparación registrada para el Pedido #{idPedidoSeleccionado}.\n" +
                    $"✔ Chef asignado: {cboChef.Text}\n" +
                    $"✔ Stock de insumos actualizado en cocina.\n" +
                    $"✔ Notificación enviada al mesero.",
                    "Proceso CORE Completado", MessageBoxButtons.OK, MessageBoxIcon.Information);

                ListarPreparacionesRegistradas();
                ResetearFlujo();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al iniciar preparación: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // =========================================================================
        // PESTAÑA 2: PRE-PREPARACIONES (Complementos / Mise en place)
        // =========================================================================
        private void CargarCombosPrePreparacion()
        {
            try
            {
                cboInsumoPre.DataSource = log_Preparacion.Instancia.ListarInsumosCombo();
                cboInsumoPre.DisplayMember = "nombre";
                cboInsumoPre.ValueMember = "idInsumo";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar insumos: " + ex.Message, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

        private void btnRegistrarPrePrep_Click(object sender, EventArgs e)
        {
            try
            {
                if (cboInsumoPre.SelectedValue == null || numCantidadPre.Value <= 0 || cboUsuario.SelectedValue == null)
                {
                    MessageBox.Show("Complete el insumo y la cantidad a pre-preparar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                ent_PrePreparacion pre = new ent_PrePreparacion();
                pre.idInsumo = Convert.ToInt32(cboInsumoPre.SelectedValue);
                pre.cantidad = numCantidadPre.Value;
                pre.idUsuario = Convert.ToInt32(cboUsuario.SelectedValue);
                pre.observacion = txtObsPre.Text.Trim();

                log_PrePreparacion.Instancia.RegistrarPrePreparacion(pre);

                MessageBox.Show("Pre-preparación de complemento registrada.", "Cocina", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtObsPre.Clear();
                numCantidadPre.Value = 0;
                ListarPrePreparaciones();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al registrar pre-preparación: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}