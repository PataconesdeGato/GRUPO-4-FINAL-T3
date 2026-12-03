using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Estampida_Proyecto_____Final___Grupo4
{
    public partial class ReservaMesa : Form
    {
        private class MesaPrueba
        {
            public int IdMesa { get; set; }
            public int Numero { get; set; }
            public int Capacidad { get; set; }
            public string Ubicacion { get; set; }
            public bool OcupadaHoy { get; set; }
        }

        private class ReservaPrueba
        {
            public string Codigo { get; set; }
            public string Cliente { get; set; }
            public string Horario { get; set; }
            public int Comensales { get; set; }
            public string Estado { get; set; }
        }

        private readonly List<MesaPrueba> _mesasPrueba = new List<MesaPrueba>();
        private readonly Dictionary<int, List<ReservaPrueba>> _reservasPorMesaHoy = new Dictionary<int, List<ReservaPrueba>>();
        private readonly List<MesaPrueba> _mesasFusionadas = new List<MesaPrueba>();

        public ReservaMesa()
        {
            InitializeComponent();
            CargarDatosPrueba();
            CargarHorasPrueba();
            EnlazarEventos();
            MostrarPanel(pnlPrincipal);
            RenderizarMapaPrincipal();
        }

        private void CargarDatosPrueba()
        {
            _mesasPrueba.Clear();
            _mesasPrueba.AddRange(new[]
            {
                new MesaPrueba { IdMesa = 1, Numero = 1, Capacidad = 2, Ubicacion = "Ventana", OcupadaHoy = false },
                new MesaPrueba { IdMesa = 2, Numero = 2, Capacidad = 4, Ubicacion = "Salón", OcupadaHoy = true },
                new MesaPrueba { IdMesa = 3, Numero = 3, Capacidad = 4, Ubicacion = "Salón", OcupadaHoy = false },
                new MesaPrueba { IdMesa = 4, Numero = 4, Capacidad = 6, Ubicacion = "Terraza", OcupadaHoy = true },
                new MesaPrueba { IdMesa = 5, Numero = 5, Capacidad = 2, Ubicacion = "Barra", OcupadaHoy = false },
                new MesaPrueba { IdMesa = 6, Numero = 6, Capacidad = 4, Ubicacion = "Terraza", OcupadaHoy = false }
            });

            _reservasPorMesaHoy.Clear();
            _reservasPorMesaHoy[1] = new List<ReservaPrueba>
            {
                new ReservaPrueba { Codigo = "RES-001", Cliente = "Carlos Pérez", Horario = "13:00 - 14:00", Comensales = 2, Estado = "Registrada" }
            };
            _reservasPorMesaHoy[2] = new List<ReservaPrueba>
            {
                new ReservaPrueba { Codigo = "RES-002", Cliente = "Ana Torres", Horario = "12:30 - 14:00", Comensales = 4, Estado = "Atendida" },
                new ReservaPrueba { Codigo = "RES-003", Cliente = "Luis Gómez", Horario = "19:00 - 20:30", Comensales = 3, Estado = "Registrada" }
            };
            _reservasPorMesaHoy[4] = new List<ReservaPrueba>
            {
                new ReservaPrueba { Codigo = "RES-004", Cliente = "María Rojas", Horario = "13:30 - 15:00", Comensales = 6, Estado = "Registrada" }
            };
        }

        private void CargarHorasPrueba()
        {
            cmbHora.Items.Clear();
            for (int h = 11; h <= 22; h++)
            {
                cmbHora.Items.Add($"{h:00}:00");
                cmbHora.Items.Add($"{h:00}:30");
            }
            if (cmbHora.Items.Count > 0) cmbHora.SelectedIndex = 2;
        }

        private void EnlazarEventos()
        {
            // Panel Principal
            btnNuevaReserva.Click += (s, e) =>
            {
                LimpiarPanelCliente();
                MostrarPanel(pnlCliente);
            };

            // Panel Cliente
            btnAtrasCliente.Click += (s, e) => MostrarPanel(pnlPrincipal);
            btnBuscarCliente.Click += BtnBuscarCliente_Click;
            btnAbrirMantenedorCliente.Click += (s, e) =>
                MessageBox.Show("Aquí abrirás tu formulario de Mantenedor de Cliente.", "Prueba", MessageBoxButtons.OK, MessageBoxIcon.Information);
            btnSiguienteCliente.Click += (s, e) =>
            {
                LimpiarPanelReserva();
                MostrarPanel(pnlReservaFusion);
            };

            // Panel Fecha / Hora / Mesas / Fusión
            btnAtrasReserva.Click += (s, e) => MostrarPanel(pnlCliente);
            nudComensales.ValueChanged += (s, e) => ActualizarSumaFusion();
            btnVerDisponibles.Click += BtnVerDisponibles_Click;
            btnRegistrarReserva.Click += BtnRegistrarReserva_Click;
        }

        private void MostrarPanel(Panel panelActivo)
        {
            pnlPrincipal.Visible = (panelActivo == pnlPrincipal);
            pnlCliente.Visible = (panelActivo == pnlCliente);
            pnlReservaFusion.Visible = (panelActivo == pnlReservaFusion);

            panelActivo.BringToFront();
        }

        #region Panel Principal (Mapa de Mesas + Detalle + Grilla de Hoy)

        private void RenderizarMapaPrincipal()
        {
            flpMapaMesas.Controls.Clear();
            lblTituloPrincipal.Text = $"Reservas del Día ({DateTime.Today:dd/MM/yyyy})";

            foreach (var mesa in _mesasPrueba)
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
                    Text = $"Mesa {mesa.Numero:00}\nCap: {mesa.Capacidad} | {mesa.Ubicacion}\n{(mesa.OcupadaHoy ? "OCUPADA HOY" : "LIBRE")}",
                    Tag = mesa
                };

                btnMesa.Click += (s, e) => SeleccionarMesaPrincipal(mesa);
                flpMapaMesas.Controls.Add(btnMesa);
            }

            if (_mesasPrueba.Count > 0)
                SeleccionarMesaPrincipal(_mesasPrueba[0]);
        }

        private void SeleccionarMesaPrincipal(MesaPrueba mesa)
        {
            lblDetalleMesaTitulo.Text = $"Mesa {mesa.Numero:00} — {mesa.Ubicacion}";
            lblInfoMesa.Text =
                $"Capacidad: {mesa.Capacidad} personas\n" +
                $"Estado hoy ({DateTime.Today:dd/MM/yyyy}): {(mesa.OcupadaHoy ? "Ocupada / Con reserva" : "Disponible")}\n" +
                $"Reservas registradas hoy:";

            var listaHoy = _reservasPorMesaHoy.ContainsKey(mesa.Numero)
                ? _reservasPorMesaHoy[mesa.Numero]
                : new List<ReservaPrueba>();

            dgvReservasMesaDia.DataSource = null;
            dgvReservasMesaDia.DataSource = listaHoy;
        }

        #endregion

        #region Panel Cliente

        private void LimpiarPanelCliente()
        {
            txtDni.Clear();
            txtNombreCliente.Clear();
            txtTelefonoCliente.Clear();
            txtCorreoCliente.Clear();
        }

        private void BtnBuscarCliente_Click(object sender, EventArgs e)
        {
            string dni = txtDni.Text.Trim();
            if (string.IsNullOrWhiteSpace(dni))
            {
                MessageBox.Show("Ingrese un DNI para buscar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Datos de prueba: si escribe 12345678 simula que existe; otro DNI simula no encontrado
            if (dni == "12345678")
            {
                txtNombreCliente.Text = "Juan Carlos Mendoza";
                txtTelefonoCliente.Text = "987654321";
                txtCorreoCliente.Text = "jmendoza@correo.com";
            }
            else
            {
                txtNombreCliente.Clear();
                txtTelefonoCliente.Clear();
                txtCorreoCliente.Clear();
                MessageBox.Show("Cliente no encontrado. Puede usar el botón 'Mantenedor de Cliente' para registrarlo.",
                    "Sin resultados", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        #endregion

        #region Panel Reserva y Fusión con CheckBox

        private void LimpiarPanelReserva()
        {
            dtpFecha.Value = DateTime.Today;
            nudComensales.Value = 2;
            _mesasFusionadas.Clear();
            flpMesasDisponibles.Controls.Clear();
            ActualizarSumaFusion();
        }

        private void BtnVerDisponibles_Click(object sender, EventArgs e)
        {
            _mesasFusionadas.Clear();
            flpMesasDisponibles.Controls.Clear();

            var disponibles = _mesasPrueba.Where(m => !m.OcupadaHoy).ToList();

            foreach (var mesa in disponibles)
            {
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
                    Text = $"Fusionar Mesa {mesa.Numero:00}",
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                    Location = new Point(8, 8),
                    AutoSize = true,
                    Tag = mesa
                };

                Label lblCap = new Label
                {
                    Text = $"Capacidad: {mesa.Capacidad} pers.\nUbicación: {mesa.Ubicacion}",
                    Font = new Font("Segoe UI", 8.5F),
                    Location = new Point(10, 36),
                    Size = new Size(140, 45)
                };

                chkFusion.CheckedChanged += (s, ev) =>
                {
                    if (chkFusion.Checked)
                    {
                        if (!_mesasFusionadas.Any(x => x.IdMesa == mesa.IdMesa))
                            _mesasFusionadas.Add(mesa);
                        tarjeta.BackColor = Color.FromArgb(209, 231, 221);
                    }
                    else
                    {
                        _mesasFusionadas.RemoveAll(x => x.IdMesa == mesa.IdMesa);
                        tarjeta.BackColor = Color.FromArgb(248, 249, 250);
                    }
                    ActualizarSumaFusion();
                };

                tarjeta.Controls.Add(chkFusion);
                tarjeta.Controls.Add(lblCap);
                flpMesasDisponibles.Controls.Add(tarjeta);
            }

            ActualizarSumaFusion();
        }

        private void ActualizarSumaFusion()
        {
            int comensales = (int)nudComensales.Value;
            int capacidadTotal = _mesasFusionadas.Sum(m => m.Capacidad);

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
            int comensales = (int)nudComensales.Value;
            int capacidadTotal = _mesasFusionadas.Sum(m => m.Capacidad);

            if (_mesasFusionadas.Count == 0)
            {
                MessageBox.Show("Marque al menos una mesa con el checkbox.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (capacidadTotal < comensales)
            {
                MessageBox.Show($"La capacidad fusionada ({capacidadTotal}) no alcanza para {comensales} comensales.",
                    "Capacidad insuficiente", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string mesasStr = string.Join(", ", _mesasFusionadas.Select(m => $"Mesa {m.Numero:00}"));
            MessageBox.Show(
                $"Prueba de registro OK:\nFecha: {dtpFecha.Value:dd/MM/yyyy}\nHora: {cmbHora.Text}\nComensales: {comensales}\nMesas: {mesasStr} (Cap. {capacidadTotal})",
                "Reserva (Prueba)",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            MostrarPanel(pnlPrincipal);
        }

        #endregion
    }
}