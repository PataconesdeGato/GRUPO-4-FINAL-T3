using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using CAPA_ENTDIDAD_;
using CAPA_LOGICA_;

namespace Estampida_Proyecto_____Final___Grupo4
{
    public partial class ReservaMesa : Form
    {
        // Estado del formulario
        private List<entMesaEstado> _mesasMapa = new List<entMesaEstado>();
        private entMesaEstado _mesaSeleccionada;
        private List<entReservaMesaDia> _reservasMesa = new List<entReservaMesaDia>();
        private entCliente _clienteActual;
        private readonly List<entMesas> _mesasFusionadas = new List<entMesas>();

        // Menú contextual del grid (clic derecho sobre una reserva)
        private ContextMenuStrip _menuReserva;
        private ToolStripMenuItem _mnuLlegada;
        private ToolStripMenuItem _mnuAnular;

        public ReservaMesa()
        {
            InitializeComponent();
            ConfigurarAvatar();
            ConfigurarGrid();
            ConfigurarMenuReserva();
            CargarHoras();
            EnlazarEventos();

            lblTituloReserva.Text = "Paso 2: Fecha, Horario, Mesas y Fusión";

            MostrarPanel(pnlPrincipal);
            CargarMapa();
        }

        #region Configuración inicial

        private void ConfigurarAvatar()
        {
            GraphicsPath gp = new GraphicsPath();
            gp.AddEllipse(0, 0, lblAvatar.Width, lblAvatar.Height);
            lblAvatar.Region = new Region(gp);
        }

        private void ConfigurarGrid()
        {
            dgvReservasMesaDia.AutoGenerateColumns = true;
        }

        private void ConfigurarMenuReserva()
        {
            _menuReserva = new ContextMenuStrip();
            _mnuLlegada = new ToolStripMenuItem("Marcar llegada del cliente");
            _mnuAnular = new ToolStripMenuItem("Anular reserva (15 min de retraso)");
            _mnuLlegada.Click += MnuLlegada_Click;
            _mnuAnular.Click += MnuAnular_Click;
            _menuReserva.Items.Add(_mnuLlegada);
            _menuReserva.Items.Add(_mnuAnular);
            _menuReserva.Opening += MenuReserva_Opening;
            dgvReservasMesaDia.ContextMenuStrip = _menuReserva;
        }

        private void CargarHoras()
        {
            cmbHora.Items.Clear();
            cmbHoraFin.Items.Clear();

            // Inicio: 11:00 a 22:30
            for (int h = 11; h <= 22; h++)
            {
                cmbHora.Items.Add($"{h:00}:00");
                cmbHora.Items.Add($"{h:00}:30");
            }
            // Fin: 12:00 a 23:30
            for (int h = 12; h <= 23; h++)
            {
                cmbHoraFin.Items.Add($"{h:00}:00");
                cmbHoraFin.Items.Add($"{h:00}:30");
            }
            SeleccionarHoraPorDefecto();
        }

        // Si la fecha es hoy, propone la siguiente media hora; si no, 13:00
        private void SeleccionarHoraPorDefecto()
        {
            if (cmbHora.Items.Count == 0) return;

            int indice = cmbHora.Items.IndexOf("13:00");
            if (dtpFecha.Value.Date == DateTime.Today)
            {
                for (int i = 0; i < cmbHora.Items.Count; i++)
                {
                    if (TimeSpan.Parse(cmbHora.Items[i].ToString()) > DateTime.Now.TimeOfDay)
                    {
                        indice = i;
                        break;
                    }
                }
            }
            cmbHora.SelectedIndex = indice >= 0 ? indice : 0;
            SugerirHoraFin();
        }

        // Propone fin = inicio + 2 h (el usuario puede cambiarlo)
        private void SugerirHoraFin()
        {
            if (cmbHora.SelectedIndex < 0 || cmbHoraFin.Items.Count == 0) return;

            TimeSpan inicio = TimeSpan.Parse(cmbHora.Text);
            string objetivo = (inicio + TimeSpan.FromHours(2)).ToString(@"hh\:mm");
            int idx = cmbHoraFin.Items.IndexOf(objetivo);
            if (idx < 0) idx = cmbHoraFin.Items.Count - 1;
            cmbHoraFin.SelectedIndex = idx;
        }

        private void EnlazarEventos()
        {
            // Panel principal
            btnNuevaReserva.Click += (s, e) =>
            {
                LimpiarPanelCliente();
                MostrarPanel(pnlCliente);
                txtDni.Focus();
            };
            dgvReservasMesaDia.CellMouseDown += DgvReservas_CellMouseDown;

            // Panel cliente
            btnAtrasCliente.Click += (s, e) => MostrarPanel(pnlPrincipal);
            btnBuscarCliente.Click += BtnBuscarCliente_Click;
            btnAbrirMantenedorCliente.Click += BtnAbrirMantenedorCliente_Click;
            btnSiguienteCliente.Click += BtnSiguienteCliente_Click;
            txtDni.TextChanged += (s, e) =>
            {
                // Si cambia el documento, el cliente consultado deja de ser válido
                if (_clienteActual != null) LimpiarDatosCliente();
            };
            txtDni.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    BtnBuscarCliente_Click(s, EventArgs.Empty);
                }
            };

            // Panel reserva y fusión
            btnAtrasReserva.Click += (s, e) => MostrarPanel(pnlCliente);
            btnVerDisponibles.Click += BtnVerDisponibles_Click;
            btnRegistrarReserva.Click += BtnRegistrarReserva_Click;
            nudComensales.ValueChanged += (s, e) => ActualizarSumaFusion();
            // Si cambia fecha u hora, la lista de disponibles ya no sirve
            dtpFecha.ValueChanged += (s, e) => ReiniciarDisponibles();
            cmbHora.SelectedIndexChanged += (s, e) => { SugerirHoraFin(); ReiniciarDisponibles(); };
            cmbHoraFin.SelectedIndexChanged += (s, e) => ReiniciarDisponibles();
        }

        private void MostrarPanel(Panel panelActivo)
        {
            pnlPrincipal.Visible = (panelActivo == pnlPrincipal);
            pnlCliente.Visible = (panelActivo == pnlCliente);
            pnlReservaFusion.Visible = (panelActivo == pnlReservaFusion);
            panelActivo.BringToFront();
        }

        private void MostrarError(string mensaje)
        {
            MessageBox.Show(mensaje, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void MostrarAviso(string mensaje)
        {
            MessageBox.Show(mensaje, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        #endregion

        #region Panel principal (mapa de mesas + detalle del día)

        private void CargarMapa()
        {
            try
            {
                _mesasMapa = logReserva.Instancia.ListarEstadoMesasHoy(DateTime.Today);
            }
            catch (Exception ex)
            {
                _mesasMapa = new List<entMesaEstado>();
                MostrarError("No se pudo cargar el mapa de mesas: " + ex.Message);
            }
            RenderizarMapa();
        }

        private void RenderizarMapa()
        {
            int idPrevio = _mesaSeleccionada != null ? _mesaSeleccionada.IdMesa : 0;

            flpMapaMesas.Controls.Clear();
            lblTituloPrincipal.Text = $"Reservas del Día ({DateTime.Today:dd/MM/yyyy})";

            foreach (entMesaEstado mesa in _mesasMapa)
            {
                Button btnMesa = new Button
                {
                    Width = 135,
                    Height = 90,
                    Margin = new Padding(8),
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                    ForeColor = Color.White,
                    BackColor = mesa.OcupadaHoy ? Color.Firebrick : Color.FromArgb(46, 160, 67),
                    Text = $"Mesa {mesa.Numero:00}\nCap: {mesa.Capacidad} | {mesa.Ubicacion ?? "-"}\n{(mesa.OcupadaHoy ? "OCUPADA HOY" : "LIBRE")}",
                    Tag = mesa
                };
                btnMesa.FlatAppearance.BorderSize = 1;
                btnMesa.FlatAppearance.BorderColor = Color.FromArgb(33, 37, 41);

                entMesaEstado m = mesa;
                btnMesa.Click += (s, e) => SeleccionarMesa(m);
                flpMapaMesas.Controls.Add(btnMesa);
            }

            entMesaEstado aSeleccionar = _mesasMapa.FirstOrDefault(m => m.IdMesa == idPrevio)
                                         ?? _mesasMapa.FirstOrDefault();
            if (aSeleccionar != null)
            {
                SeleccionarMesa(aSeleccionar);
            }
            else
            {
                _mesaSeleccionada = null;
                lblDetalleMesaTitulo.Text = "Detalle de la Mesa";
                lblInfoMesa.Text = "No hay mesas activas registradas.";
                dgvReservasMesaDia.DataSource = null;
            }
        }

        private void SeleccionarMesa(entMesaEstado mesa)
        {
            _mesaSeleccionada = mesa;

            // Resalta la mesa elegida
            foreach (Control c in flpMapaMesas.Controls)
            {
                Button b = c as Button;
                if (b == null) continue;
                entMesaEstado m = b.Tag as entMesaEstado;
                b.FlatAppearance.BorderSize = (m != null && m.IdMesa == mesa.IdMesa) ? 3 : 1;
            }

            CargarReservasMesa();
        }

        private void CargarReservasMesa()
        {
            if (_mesaSeleccionada == null) return;

            try
            {
                _reservasMesa = logReserva.Instancia.ListarReservasPorMesaYFecha(_mesaSeleccionada.IdMesa, DateTime.Today);
            }
            catch (Exception ex)
            {
                _reservasMesa = new List<entReservaMesaDia>();
                MostrarError("No se pudieron cargar las reservas de la mesa: " + ex.Message);
            }

            lblDetalleMesaTitulo.Text = $"Mesa {_mesaSeleccionada.Numero:00} — {_mesaSeleccionada.Ubicacion ?? "Sin ubicación"}";
            lblInfoMesa.Text =
                $"Capacidad: {_mesaSeleccionada.Capacidad} personas\n" +
                $"Estado hoy ({DateTime.Today:dd/MM/yyyy}): {(_mesaSeleccionada.OcupadaHoy ? "Ocupada / Con reserva" : "Disponible")}\n" +
                $"Reservas registradas hoy: {_reservasMesa.Count}";

            dgvReservasMesaDia.DataSource = null;
            dgvReservasMesaDia.DataSource = _reservasMesa;
            FormatearColumnasGrid();
        }

        private void FormatearColumnasGrid()
        {
            foreach (DataGridViewColumn col in dgvReservasMesaDia.Columns)
                col.Visible = false;

            ConfigurarColumna("CodigoVale", "Código", 22, 0);
            ConfigurarColumna("Cliente", "Cliente", 34, 1);
            ConfigurarColumna("Horario", "Horario", 26, 2);
            ConfigurarColumna("NumeroComensales", "Pers.", 12, 3);
            ConfigurarColumna("Estado", "Estado", 24, 4);
        }

        private void ConfigurarColumna(string nombre, string encabezado, float peso, int orden)
        {
            DataGridViewColumn col = dgvReservasMesaDia.Columns[nombre];
            if (col == null) return;
            col.Visible = true;
            col.HeaderText = encabezado;
            col.FillWeight = peso;
            col.DisplayIndex = orden;
        }

        // ---- Menú contextual: marcar llegada / anular ----

        private entReservaMesaDia ReservaSeleccionada()
        {
            if (dgvReservasMesaDia.CurrentRow == null) return null;
            return dgvReservasMesaDia.CurrentRow.DataBoundItem as entReservaMesaDia;
        }

        private void DgvReservas_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right && e.RowIndex >= 0)
            {
                dgvReservasMesaDia.ClearSelection();
                dgvReservasMesaDia.Rows[e.RowIndex].Selected = true;
                dgvReservasMesaDia.CurrentCell = dgvReservasMesaDia.Rows[e.RowIndex].Cells[
                    dgvReservasMesaDia.Columns.Cast<DataGridViewColumn>().First(c => c.Visible).Index];
            }
        }

        private void MenuReserva_Opening(object sender, System.ComponentModel.CancelEventArgs e)
        {
            entReservaMesaDia r = ReservaSeleccionada();
            if (r == null)
            {
                e.Cancel = true;
                return;
            }
            _mnuLlegada.Enabled = (r.Estado == "Registrada");
            _mnuAnular.Enabled = r.PuedeAnular;
        }

        private void MnuLlegada_Click(object sender, EventArgs e)
        {
            entReservaMesaDia r = ReservaSeleccionada();
            if (r == null) return;

            if (MessageBox.Show($"¿Marcar la llegada del cliente de la reserva {r.CodigoVale}?",
                    "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                logReserva.Instancia.MarcarLlegada(r.IdReserva);
                CargarMapa();
            }
            catch (Exception ex) { MostrarError(ex.Message); }
        }

        private void MnuAnular_Click(object sender, EventArgs e)
        {
            entReservaMesaDia r = ReservaSeleccionada();
            if (r == null) return;

            if (MessageBox.Show($"¿Anular la reserva {r.CodigoVale}? La mesa quedará libre.",
                    "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                logReserva.Instancia.AnularReserva(r.IdReserva);
                CargarMapa();
            }
            catch (Exception ex) { MostrarError(ex.Message); }
        }

        #endregion

        #region Panel cliente

        private void LimpiarPanelCliente()
        {
            txtDni.Clear();
            LimpiarDatosCliente();
        }

        // Limpia la tarjeta (no toca el DNI escrito)
        private void LimpiarDatosCliente()
        {
            _clienteActual = null;
            txtNombreCliente.Clear();
            txtDocumentoCliente.Clear();
            txtTelefonoCliente.Clear();
            lblAvatar.Text = "?";
            lblAvatar.BackColor = Color.FromArgb(173, 181, 189);
            PonerEstadoCliente("SIN CONSULTAR", Color.FromArgb(233, 236, 239), Color.FromArgb(73, 80, 87));
        }

        private void PonerEstadoCliente(string texto, Color fondo, Color letra)
        {
            lblEstadoCliente.Text = texto;
            lblEstadoCliente.BackColor = fondo;
            lblEstadoCliente.ForeColor = letra;
        }

        private static string Iniciales(string nombres)
        {
            if (string.IsNullOrWhiteSpace(nombres)) return "?";
            string[] partes = nombres.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            string ini = partes[0].Substring(0, 1);
            if (partes.Length > 1) ini += partes[1].Substring(0, 1);
            return ini.ToUpper();
        }

        private void BtnBuscarCliente_Click(object sender, EventArgs e)
        {
            string documento = txtDni.Text.Trim();
            if (documento.Length == 0)
            {
                MostrarAviso("Ingrese el documento del cliente para buscar.");
                return;
            }

            try
            {
                entCliente cli = logCliente.Instancia.BuscarClientePorDocumento(documento);

                if (cli == null)
                {
                    LimpiarDatosCliente();
                    PonerEstadoCliente("NO ENCONTRADO", Color.FromArgb(248, 215, 218), Color.FromArgb(132, 32, 41));
                    MessageBox.Show("Cliente no encontrado. Puede usar el botón 'Mantenedor de Cliente' para registrarlo.",
                        "Sin resultados", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                _clienteActual = cli;
                txtNombreCliente.Text = cli.nombres;
                txtDocumentoCliente.Text = cli.dni;
                txtTelefonoCliente.Text = string.IsNullOrWhiteSpace(cli.telefono) ? "—" : cli.telefono;
                lblAvatar.Text = Iniciales(cli.nombres);
                lblAvatar.BackColor = Color.FromArgb(22, 101, 52);
                PonerEstadoCliente("CLIENTE ENCONTRADO", Color.FromArgb(209, 231, 221), Color.FromArgb(22, 101, 52));
            }
            catch (Exception ex)
            {
                MostrarError(ex.Message);
            }
        }

        private void BtnAbrirMantenedorCliente_Click(object sender, EventArgs e)
        {
            // TODO: reemplaza por el nombre real de tu formulario de mantenedor, por ejemplo:
            // using (var frm = new frmCliente()) { frm.ShowDialog(this); }
            // Al volver, se vuelve a buscar el DNI escrito para traer al cliente recién creado.
            MessageBox.Show("Aquí abrirás tu formulario de Mantenedor de Cliente.", "Pendiente",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            // if (txtDni.Text.Trim().Length > 0) BtnBuscarCliente_Click(sender, EventArgs.Empty);
        }

        private void BtnSiguienteCliente_Click(object sender, EventArgs e)
        {
            if (_clienteActual == null)
            {
                MostrarAviso("Busque y seleccione un cliente antes de continuar.");
                return;
            }
            LimpiarPanelReserva();
            MostrarPanel(pnlReservaFusion);
        }

        #endregion

        #region Panel fecha / horario / mesas / fusión

        private void LimpiarPanelReserva()
        {
            dtpFecha.MinDate = DateTime.Today;
            dtpFecha.Value = DateTime.Today;
            nudComensales.Value = 2;
            SeleccionarHoraPorDefecto();
            ReiniciarDisponibles();
        }

        private void ReiniciarDisponibles()
        {
            _mesasFusionadas.Clear();
            flpMesasDisponibles.Controls.Clear();
            ActualizarSumaFusion();
        }

        private bool TryObtenerRango(out DateTime inicio, out DateTime fin)
        {
            inicio = DateTime.MinValue;
            fin = DateTime.MinValue;

            if (cmbHora.SelectedIndex < 0 || cmbHoraFin.SelectedIndex < 0)
            {
                MostrarAviso("Seleccione la hora de inicio y la hora de fin.");
                return false;
            }

            inicio = dtpFecha.Value.Date + TimeSpan.Parse(cmbHora.Text);
            fin = dtpFecha.Value.Date + TimeSpan.Parse(cmbHoraFin.Text);

            if (fin <= inicio)
            {
                MostrarAviso("La hora de fin debe ser posterior a la hora de inicio.");
                return false;
            }
            if ((fin - inicio).TotalMinutes < logReserva.DuracionMinimaMinutos)
            {
                MostrarAviso("La reserva debe durar como mínimo 1 hora.");
                return false;
            }
            return true;
        }

        private void BtnVerDisponibles_Click(object sender, EventArgs e)
        {
            DateTime inicio, fin;
            if (!TryObtenerRango(out inicio, out fin)) return;

            List<entMesas> disponibles;
            try
            {
                disponibles = logReserva.Instancia.ListarMesasDisponibles(inicio, fin);
            }
            catch (Exception ex)
            {
                MostrarError(ex.Message);
                return;
            }

            ReiniciarDisponibles();

            if (disponibles.Count == 0)
            {
                flpMesasDisponibles.Controls.Add(new Label
                {
                    Text = "No hay mesas disponibles para ese horario.",
                    Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                    ForeColor = Color.Firebrick,
                    AutoSize = true,
                    Margin = new Padding(8)
                });
                return;
            }

            foreach (entMesas mesa in disponibles)
            {
                entMesas m = mesa;

                Panel tarjeta = new Panel
                {
                    Width = 160,
                    Height = 95,
                    Margin = new Padding(8),
                    BackColor = Color.FromArgb(248, 249, 250),
                    BorderStyle = BorderStyle.FixedSingle
                };

                CheckBox chkFusion = new CheckBox
                {
                    Text = $"Mesa {m.Numero:00}",
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                    Location = new Point(8, 8),
                    AutoSize = true,
                    Tag = m
                };

                Label lblCap = new Label
                {
                    Text = $"Capacidad: {m.Capacidad} pers.\nUbicación: {m.Ubicacion ?? "-"}",
                    Font = new Font("Segoe UI", 8.5F),
                    Location = new Point(10, 36),
                    Size = new Size(140, 45)
                };

                chkFusion.CheckedChanged += (s, ev) =>
                {
                    if (chkFusion.Checked)
                    {
                        if (!_mesasFusionadas.Any(x => x.IdMesa == m.IdMesa))
                            _mesasFusionadas.Add(m);
                        tarjeta.BackColor = Color.FromArgb(209, 231, 221);
                    }
                    else
                    {
                        _mesasFusionadas.RemoveAll(x => x.IdMesa == m.IdMesa);
                        tarjeta.BackColor = Color.FromArgb(248, 249, 250);
                    }
                    ActualizarSumaFusion();
                };

                tarjeta.Controls.Add(chkFusion);
                tarjeta.Controls.Add(lblCap);
                flpMesasDisponibles.Controls.Add(tarjeta);
            }
        }

        private void ActualizarSumaFusion()
        {
            int comensales = (int)nudComensales.Value;
            int capacidadTotal = logReserva.Instancia.SumarCapacidad(_mesasFusionadas);

            lblCapacidadSuma.Text = $"Capacidad seleccionada: {capacidadTotal} de {comensales} comensales";
            lblCapacidadSuma.ForeColor = capacidadTotal >= comensales
                ? Color.FromArgb(22, 101, 52)
                : Color.Firebrick;

            if (_mesasFusionadas.Count == 0)
            {
                lblFusionDetalle.Text = "Fusión: ninguna mesa seleccionada";
            }
            else if (_mesasFusionadas.Count == 1)
            {
                lblFusionDetalle.Text = $"Mesa seleccionada: Mesa {_mesasFusionadas[0].Numero:00} (Cap. {_mesasFusionadas[0].Capacidad})";
            }
            else
            {
                string union = string.Join(" + ", _mesasFusionadas.OrderBy(m => m.Numero).Select(m => $"Mesa {m.Numero:00}"));
                lblFusionDetalle.Text = $"Mesas fusionadas ({union}) -> Capacidad total: {capacidadTotal}";
            }
        }

        private void BtnRegistrarReserva_Click(object sender, EventArgs e)
        {
            if (_clienteActual == null)
            {
                MostrarAviso("No hay un cliente seleccionado. Vuelva al paso 1.");
                return;
            }

            DateTime inicio, fin;
            if (!TryObtenerRango(out inicio, out fin)) return;

            int comensales = (int)nudComensales.Value;
            int capacidadTotal = logReserva.Instancia.SumarCapacidad(_mesasFusionadas);

            if (_mesasFusionadas.Count == 0)
            {
                MostrarAviso("Marque al menos una mesa con el checkbox.");
                return;
            }
            if (capacidadTotal < comensales)
            {
                MessageBox.Show($"La capacidad fusionada ({capacidadTotal}) no alcanza para {comensales} comensales.",
                    "Capacidad insuficiente", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            entReserva res = new entReserva
            {
                IdCliente = _clienteActual.idCliente,
                NumeroComensales = comensales,
                FechaHoraInicio = inicio,
                FechaHoraFin = fin,
                IdsMesas = _mesasFusionadas.Select(m => m.IdMesa).ToList()
            };

            try
            {
                res = logReserva.Instancia.RegistrarReserva(res);
            }
            catch (Exception ex)
            {
                MostrarError(ex.Message);
                return;
            }

            string mesasStr = string.Join(", ", _mesasFusionadas.OrderBy(m => m.Numero).Select(m => $"Mesa {m.Numero:00}"));
            MessageBox.Show(
                $"Reserva registrada correctamente.\n\n" +
                $"Código de vale: {res.CodigoVale}\n" +
                $"Cliente: {_clienteActual.nombres}\n" +
                $"Fecha: {res.FechaHoraInicio:dd/MM/yyyy}\n" +
                $"Horario: {res.FechaHoraInicio:HH:mm} - {res.FechaHoraFin:HH:mm}\n" +
                $"Comensales: {res.NumeroComensales}\n" +
                $"Mesas: {mesasStr}",
                "Reserva registrada", MessageBoxButtons.OK, MessageBoxIcon.Information);

            ReiniciarDisponibles();
            CargarMapa();
            MostrarPanel(pnlPrincipal);
        }

        #endregion

        private void btnVolverMenu_Click(object sender, EventArgs e)
        {
            new Menu_Principal().Show();
            this.Close();
        }
    }
}