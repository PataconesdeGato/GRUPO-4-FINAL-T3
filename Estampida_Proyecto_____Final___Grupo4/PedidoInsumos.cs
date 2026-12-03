using System;
<<<<<<< Updated upstream
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
=======
using System.Data;
using System.Drawing;
>>>>>>> Stashed changes
using System.Windows.Forms;

namespace Estampida_Proyecto_____Final___Grupo4
{
    public partial class PedidoInsumos : Form
    {
<<<<<<< Updated upstream
        public PedidoInsumos()
        {
            InitializeComponent();
=======
        private readonly Color ColorOk = Color.FromArgb(22, 101, 52);

        private DataTable insumos;      // insumos bajo el mínimo (viene de la base)
        private DataRow insumoSel;      // insumo seleccionado en la grilla
        private bool cargando;          // evita eventos mientras se llena la grilla

        public PedidoInsumos()
        {
            InitializeComponent();

            // Los eventos se conectan aquí para no tocar el Designer
            Load += PedidoInsumos_Load;
            txtBuscarInsumo.TextChanged += txtBuscarInsumo_TextChanged;
            dgvInsumos.SelectionChanged += dgvInsumos_SelectionChanged;
            btnAgregar.Click += btnAgregar_Click;
            btnQuitar.Click += btnQuitar_Click;
            btnRegistrar.Click += btnRegistrar_Click;
            btnCancelar.Click += btnCancelar_Click;
            btnInformeInsumos.Click += btnAtras_Click;

            dtpFecha.MinDate = DateTime.Today;
        }

        private void PedidoInsumos_Load(object sender, EventArgs e)
        {
            CargarInsumos();
        }

        #region Mensajes
        private void MostrarError(string texto)
        {
            lblMensaje.ForeColor = Color.Red;
            lblMensaje.Text = texto;
        }

        private void MostrarOk(string texto)
        {
            lblMensaje.ForeColor = ColorOk;
            lblMensaje.Text = texto;
        }
        #endregion

        #region 2. Insumos faltantes o bajo el mínimo
        private void CargarInsumos()
        {
            try
            {
                insumos = logPedidoInsumos.Instancia.ListarInsumosBajoMinimoCocina();
                FiltrarInsumos();

                if (insumos.Rows.Count == 0)
                    MostrarOk("No hay insumos faltantes o bajo el stock mínimo.");
            }
            catch (Exception ex)
            {
                MostrarError("Error al cargar los insumos: " + ex.Message);
            }
        }

        private void txtBuscarInsumo_TextChanged(object sender, EventArgs e)
        {
            FiltrarInsumos();
        }

        // Llena la grilla (sin DataSource) con los insumos que coinciden con la búsqueda
        private void FiltrarInsumos()
        {
            if (insumos == null) return;

            cargando = true;
            dgvInsumos.Rows.Clear();

            string filtro = txtBuscarInsumo.Text.Trim().ToLowerInvariant();
            foreach (DataRow fila in insumos.Rows)
            {
                string nombre = fila["nombre"].ToString();
                string codigo = fila["codigo"].ToString();

                if (filtro.Length > 0
                    && !nombre.ToLowerInvariant().Contains(filtro)
                    && !codigo.ToLowerInvariant().Contains(filtro))
                    continue;

                int i = dgvInsumos.Rows.Add(nombre,
                                            fila["unidadMedida"].ToString(),
                                            Num(fila["stockCocina"]),
                                            Num(fila["stockMinimo"]));
                dgvInsumos.Rows[i].Tag = fila;
            }

            cargando = false;
            ActualizarInsumoSeleccionado();
        }

        private void dgvInsumos_SelectionChanged(object sender, EventArgs e)
        {
            if (!cargando)
                ActualizarInsumoSeleccionado();
        }

        private void ActualizarInsumoSeleccionado()
        {
            DataGridViewRow fila = dgvInsumos.CurrentRow;
            insumoSel = fila == null ? null : fila.Tag as DataRow;

            if (insumoSel == null)
            {
                lblInsumoSelValor.Text = "(seleccione un insumo de la lista)";
                cboUnidad.Items.Clear();
                cboUnidad.Enabled = false;
                return;
            }

            lblInsumoSelValor.Text = insumoSel["nombre"].ToString();
            ConfigurarUnidades(insumoSel["unidadMedida"].ToString());
        }

        private static string Num(object valor)
        {
            return Convert.ToDecimal(valor).ToString("0.###");
        }
        #endregion

        #region Unidades de medida
        private enum FamiliaUnidad { Masa, Volumen, Otra }

        // Reconoce las unidades más comunes. "valor" es cuántos gramos (o mililitros) equivale 1 unidad.
        private static bool TryParseUnidad(string texto, out FamiliaUnidad familia, out decimal valor)
        {
            string u = (texto ?? "").Trim().ToLowerInvariant().Replace(".", "");
            switch (u)
            {
                case "kg":
                case "kilo":
                case "kilos":
                case "kilogramo":
                case "kilogramos":
                    familia = FamiliaUnidad.Masa; valor = 1000m; return true;
                case "g":
                case "gr":
                case "grs":
                case "gramo":
                case "gramos":
                    familia = FamiliaUnidad.Masa; valor = 1m; return true;
                case "l":
                case "lt":
                case "lts":
                case "litro":
                case "litros":
                    familia = FamiliaUnidad.Volumen; valor = 1000m; return true;
                case "ml":
                case "mililitro":
                case "mililitros":
                    familia = FamiliaUnidad.Volumen; valor = 1m; return true;
                default:
                    familia = FamiliaUnidad.Otra; valor = 1m; return false;
            }
        }

        // Solo se ofrecen las unidades compatibles con la del insumo.
        // Si la unidad del insumo no se reconoce (ej. "UND"), se usa tal cual y el combo queda bloqueado.
        private void ConfigurarUnidades(string unidadBase)
        {
            FamiliaUnidad familia;
            decimal valor;

            cboUnidad.Items.Clear();

            if (!TryParseUnidad(unidadBase, out familia, out valor))
            {
                cboUnidad.Items.Add(unidadBase);
                cboUnidad.SelectedIndex = 0;
                cboUnidad.Enabled = false;
                return;
            }

            if (familia == FamiliaUnidad.Masa)
            {
                cboUnidad.Items.Add("Kilos");
                cboUnidad.Items.Add("Gramos");
            }
            else
            {
                cboUnidad.Items.Add("Litros");
            }

            cboUnidad.Enabled = true;
            cboUnidad.SelectedIndex = (familia == FamiliaUnidad.Masa && valor == 1m) ? 1 : 0; // por defecto, la del insumo
        }
        #endregion

        #region 4. Agregar y 3. Detalle del pedido
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            lblMensaje.Text = "";

            if (insumoSel == null)
            {
                MostrarError("Seleccione un insumo de la lista.");
                return;
            }

            decimal cantidad = nudCantidad.Value;
            if (cantidad <= 0)
            {
                MostrarError("La cantidad debe ser mayor a cero.");
                nudCantidad.Focus();
                return;
            }

            int idInsumo = Convert.ToInt32(insumoSel["idInsumo"]);
            string nombre = insumoSel["nombre"].ToString();
            string unidadBase = insumoSel["unidadMedida"].ToString();

            // Un insumo no puede repetirse en el mismo pedido
            foreach (DataGridViewRow fila in dgvDetalle.Rows)
            {
                entDetallePedidoInsumos existente = (entDetallePedidoInsumos)fila.Tag;
                if (existente.idInsumo == idInsumo)
                {
                    MostrarError("'" + nombre + "' ya está en el pedido. Quítelo si desea cambiar la cantidad.");
                    return;
                }
            }

            // La base guarda la cantidad en la unidad del insumo: se convierte si se eligió otra
            string unidadElegida = cboUnidad.SelectedItem == null ? unidadBase : cboUnidad.SelectedItem.ToString();
            decimal factor = 1m;

            FamiliaUnidad famBase, famElegida;
            decimal valBase, valElegida;
            if (TryParseUnidad(unidadBase, out famBase, out valBase)
                && TryParseUnidad(unidadElegida, out famElegida, out valElegida))
            {
                if (famBase != famElegida)
                {
                    MostrarError("La unidad elegida no es compatible con la unidad del insumo (" + unidadBase + ").");
                    return;
                }
                factor = valElegida / valBase;
            }

            decimal cantidadBase = Math.Round(cantidad * factor, 3);
            if (cantidadBase <= 0)
            {
                MostrarError("La cantidad es demasiado pequeña para la unidad del insumo (" + unidadBase + ").");
                return;
            }

            // Lo que se muestra es lo que el usuario escribió; lo que se guarda es cantidadBase
            string textoUnidad = unidadElegida;
            if (factor != 1m)
                textoUnidad += " (= " + cantidadBase.ToString("0.###") + " " + unidadBase + ")";

            int i = dgvDetalle.Rows.Add(nombre, textoUnidad, cantidad.ToString("0.##"));
            dgvDetalle.Rows[i].Tag = new entDetallePedidoInsumos
            {
                idInsumo = idInsumo,
                insumo = nombre,
                unidadMedida = unidadBase,
                cantidadSolicitada = cantidadBase
            };

            nudCantidad.Value = 0;
            MostrarOk("'" + nombre + "' agregado al pedido.");
        }

        private void btnQuitar_Click(object sender, EventArgs e)
        {
            lblMensaje.Text = "";

            if (dgvDetalle.CurrentRow == null)
            {
                MostrarError("Seleccione una fila del detalle para quitarla.");
                return;
            }

            dgvDetalle.Rows.Remove(dgvDetalle.CurrentRow);
        }
        #endregion

        #region Registrar / Cancelar / Atrás
        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            lblMensaje.Text = "";

            if (dgvDetalle.Rows.Count == 0)
            {
                MostrarError("Agregue al menos un insumo al pedido.");
                return;
            }
            if (dtpFecha.Value.Date < DateTime.Today)
            {
                MostrarError("La fecha del pedido no puede ser anterior a hoy.");
                return;
            }

            try
            {
                entPedidoInsumos ped = new entPedidoInsumos
                {
                    fecha = dtpFecha.Value.Date + DateTime.Now.TimeOfDay
                    // idUsuario queda en 0: la capa de datos toma el usuario activo
                };

                foreach (DataGridViewRow fila in dgvDetalle.Rows)
                    ped.Detalles.Add((entDetallePedidoInsumos)fila.Tag);

                int idPedido = logPedidoInsumos.Instancia.RegistrarPedidoInsumos(ped);

                MessageBox.Show(
                    "Pedido de insumos registrado correctamente.\n\n" +
                    "N° de pedido: " + idPedido + "\n" +
                    "Fecha: " + ped.fecha.ToString("dd/MM/yyyy") + "\n" +
                    "Insumos: " + ped.Detalles.Count,
                    "Pedido registrado", MessageBoxButtons.OK, MessageBoxIcon.Information);

                ReiniciarFormulario();
                MostrarOk("Pedido N° " + idPedido + " registrado. Pendiente de atención por almacén.");
            }
            catch (Exception ex)
            {
                MostrarError("No se pudo registrar el pedido: " + ex.Message);
            }
>>>>>>> Stashed changes
        }

        // Cancelar: descarta el pedido en curso y deja el formulario limpio
        private void btnCancelar_Click(object sender, EventArgs e)
        {
            if (dgvDetalle.Rows.Count > 0 && !ConfirmarDescarte())
                return;

            ReiniciarFormulario();
        }

        // Atrás: cierra el formulario (si hay un pedido sin registrar, pregunta antes)
        private void btnAtras_Click(object sender, EventArgs e)
        {
            if (dgvDetalle.Rows.Count > 0 && !ConfirmarDescarte())
                return;

            Close();
        }

        private bool ConfirmarDescarte()
        {
            return MessageBox.Show("Hay insumos agregados sin registrar. ¿Desea descartar el pedido?",
                "Pedido sin registrar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }

        private void ReiniciarFormulario()
        {
            dgvDetalle.Rows.Clear();
            nudCantidad.Value = 0;
            txtBuscarInsumo.Clear();
            lblMensaje.Text = "";
            dtpFecha.Value = DateTime.Today;
            CargarInsumos();
        }
        #endregion
    }
}