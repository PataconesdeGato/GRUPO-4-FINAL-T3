using System;
using System.Collections.Generic;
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
        private int idPreparacionSeleccionada = 0;

        public frmPreparacion()
        {
            InitializeComponent();
        }

        private void frmPreparacion_Load(object sender, EventArgs e)
        {
            cboEstadoPrep.Items.Clear();
            cboEstadoPrep.Items.AddRange(new object[] { "Pendiente", "EnPreparacion", "Emplatado", "Avisado" });
            cboEstadoPrep.SelectedIndex = 0;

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
            lblPedidoActual.Text = "Seleccione un pedido arriba...";
            btnConfirmarPedido.Enabled = false;
            cboChef.Enabled = false;
            btnIniciarPreparacion.Enabled = false;
            dgvDetallePlatos.DataSource = null;
            dgvInsumosReceta.DataSource = null;
        }

        private void CargarPedidosPendientes(bool mostrarAvisoSiVacio = true)
        {
            try
            {
                DataTable dtPedidos = log_Preparacion.Instancia.CargarPedidos();
                if (mostrarAvisoSiVacio && dtPedidos.Rows.Count == 0)
                {
                    MessageBox.Show("No hay pedidos pendientes en este momento.", "Cocina", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                dgvPedidosPendientes.DataSource = dtPedidos;
                foreach (string colOculta in new[] { "idMesa", "idReserva", "idCliente", "idUsuario" })
                {
                    if (dgvPedidosPendientes.Columns[colOculta] != null)
                        dgvPedidosPendientes.Columns[colOculta].Visible = false;
                }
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
            foreach (string colOculta in new[] { "idChef", "idUsuario", "fechaEmplatado", "fechaAviso" })
            {
                if (dgvHistorialPreparacion.Columns[colOculta] != null)
                    dgvHistorialPreparacion.Columns[colOculta].Visible = false;
            }
            idPreparacionSeleccionada = 0;
            lblPrepSel.Text = "Preparación: Ninguna";
            btnActualizarEstadoPrep.Enabled = false;
        }

        private void dgvHistorialPreparacion_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow fila = dgvHistorialPreparacion.Rows[e.RowIndex];
            idPreparacionSeleccionada = Convert.ToInt32(fila.Cells["idPreparacion"].Value);
            string estadoActual = fila.Cells["estado"].Value?.ToString();

            lblPrepSel.Text = $"Preparación: #{idPreparacionSeleccionada}";
            if (!string.IsNullOrEmpty(estadoActual) && cboEstadoPrep.Items.Contains(estadoActual))
                cboEstadoPrep.SelectedItem = estadoActual;
            btnActualizarEstadoPrep.Enabled = true;
        }

        private void btnActualizarEstadoPrep_Click(object sender, EventArgs e)
        {
            try
            {
                if (idPreparacionSeleccionada <= 0)
                {
                    MessageBox.Show("Seleccione una fila de Órdenes de Preparación Registradas.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string nuevoEstado = cboEstadoPrep.SelectedItem?.ToString();
                log_Preparacion.Instancia.CambiarEstadoPreparacion(idPreparacionSeleccionada, nuevoEstado);

                MessageBox.Show($"Preparación #{idPreparacionSeleccionada} actualizada a '{nuevoEstado}'.",
                    "Estado Actualizado", MessageBoxButtons.OK, MessageBoxIcon.Information);

                ListarPreparacionesRegistradas();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar estado: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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
                foreach (string colOculta in new[] { "idDetallePedido", "idPedido", "idProducto" })
                {
                    if (dgvDetallePlatos.Columns[colOculta] != null)
                        dgvDetallePlatos.Columns[colOculta].Visible = false;
                }

                // Insumos en cocina para seleccionar/descontar manualmente al asignar al chef
                dgvInsumosReceta.DataSource = log_Preparacion.Instancia.ObtenerInsumosPorPedido(idPedidoSeleccionado);
                ConfigurarGridInsumos();

                btnConfirmarPedido.Enabled = true;
                cboChef.Enabled = false;
                btnIniciarPreparacion.Enabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al leer detalle del pedido: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigurarGridInsumos()
        {
            if (dgvInsumosReceta.Columns["idInsumo"] != null)
                dgvInsumosReceta.Columns["idInsumo"].Visible = false;

            foreach (DataGridViewColumn col in dgvInsumosReceta.Columns)
            {
                bool esEditable = col.Name == "CantidadUsar";
                col.ReadOnly = !esEditable;
                if (esEditable)
                {
                    col.HeaderText = "Cant. a Usar";
                    col.DefaultCellStyle.BackColor = Color.FromArgb(255, 251, 235);
                    col.DefaultCellStyle.Format = "N2";
                }
            }

            if (dgvInsumosReceta.Columns["StockCocina"] != null)
            {
                dgvInsumosReceta.Columns["StockCocina"].HeaderText = "Stock Cocina";
                dgvInsumosReceta.Columns["StockCocina"].DefaultCellStyle.Format = "N2";
            }
        }

        private void dgvInsumosReceta_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvInsumosReceta.Rows[e.RowIndex];
            decimal stockCocina = Convert.ToDecimal(row.Cells["StockCocina"].Value);
            decimal cantUsar = 0m;

            if (row.Cells["CantidadUsar"].Value == null ||
                !decimal.TryParse(row.Cells["CantidadUsar"].Value.ToString(), out cantUsar) ||
                cantUsar < 0)
            {
                cantUsar = 0m;
                row.Cells["CantidadUsar"].Value = 0m;
            }

            row.Cells["Disponibilidad"].Value = $"{stockCocina:N2} / {cantUsar:N2}";

            if (cantUsar > stockCocina)
                row.DefaultCellStyle.BackColor = Color.MistyRose;
            else if (cantUsar > 0)
                row.DefaultCellStyle.BackColor = Color.Honeydew;
            else
                row.DefaultCellStyle.BackColor = Color.White;
        }

        private void dgvInsumosReceta_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.ThrowException = false;
            MessageBox.Show("Ingrese un número válido en 'Cant. a Usar'.", "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

                var consumos = new Dictionary<int, decimal>();
                foreach (DataGridViewRow row in dgvInsumosReceta.Rows)
                {
                    if (row.Cells["CantidadUsar"].Value == null) continue;
                    if (!decimal.TryParse(row.Cells["CantidadUsar"].Value.ToString(), out decimal cant) || cant <= 0) continue;

                    decimal stockCocina = Convert.ToDecimal(row.Cells["StockCocina"].Value);
                    if (cant > stockCocina)
                    {
                        string nom = row.Cells["Insumo"].Value.ToString();
                        MessageBox.Show($"Stock insuficiente en cocina para '{nom}' (Disponible: {stockCocina:N2}, Solicitado: {cant:N2}).",
                            "Stock Insuficiente", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    int idInsumo = Convert.ToInt32(row.Cells["idInsumo"].Value);
                    consumos[idInsumo] = cant;
                }

                ent_Preparacion prep = new ent_Preparacion();
                prep.idPedido = idPedidoSeleccionado;
                prep.idChef = Convert.ToInt32(cboChef.SelectedValue);
                prep.idUsuario = Convert.ToInt32(cboUsuario.SelectedValue);

                // Registra preparación y descuenta stockCocina de los insumos ingresados
                log_Preparacion.Instancia.RegistrarPreparacionConConsumo(prep, consumos);

                MessageBox.Show(
                    $"✔ Preparación registrada para el Pedido #{idPedidoSeleccionado}.\n" +
                    $"✔ Chef asignado: {cboChef.Text}\n" +
                    $"✔ Insumos descontados de cocina: {consumos.Count}\n" +
                    $"✔ Notificación enviada al mesero.",
                    "Proceso CORE Completado", MessageBoxButtons.OK, MessageBoxIcon.Information);

                CargarPedidosPendientes(false);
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