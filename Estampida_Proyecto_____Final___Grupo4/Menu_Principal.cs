using CAPA_PRESENTACION_;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Estampida_Proyecto_____Final___Grupo4
{
    public partial class Menu_Principal : Form
    {
        public Menu_Principal()
        {
            InitializeComponent();
            OcultarSubMenus();
            MejorarEsteticaMenu();
        }

        private void MejorarEsteticaMenu()
        {
            this.BackColor = UITheme.FondoCrema;
            pnlHeader.BackColor = UITheme.CafeOscuro;
            lblTitulo.Text = "LA ESTAMPIDA  ·  Gestión Operativa";

            foreach (Control c in groupBox1.Controls)
            {
                if (c is Button btn)
                {
                    btn.BackColor = Color.White;
                    btn.ForeColor = UITheme.CafeOscuro;
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.FlatAppearance.BorderColor = UITheme.BordeSuave;
                    btn.FlatAppearance.BorderSize = 1;
                    btn.FlatAppearance.MouseOverBackColor = UITheme.SeleccionSuave;
                }
            }
        }

        private void AbrirFormulario(Form ventana, bool ocultarMenu = false)
        {
            UITheme.AplicarTema(ventana);
            ventana.Show();
            if (ocultarMenu) this.Hide();
        }

        // --- LÓGICA DE MENÚS DESPLEGABLES ---

        private void OcultarSubMenus()
        {
            panel1.Visible = false;
            flowLayoutPanel1.Visible = false;
            panel2.Visible = false;
            panel3.Visible = false;
            panel4.Visible = false;
        }

        private void RestaurarColorBotones()
        {
            Color colorNormal = Color.FromArgb(61, 35, 23);
            button1.BackColor = colorNormal;
            button2.BackColor = colorNormal;
            button3.BackColor = colorNormal;
            button4.BackColor = colorNormal;
            button6.BackColor = colorNormal;
        }

        private void MostrarSubMenu(Control subMenu, Button btnPresionado)
        {
            bool estabaAbierto = subMenu.Visible;
            OcultarSubMenus();
            RestaurarColorBotones();

            if (!estabaAbierto)
            {
                subMenu.Visible = true;
                btnPresionado.BackColor = Color.FromArgb(139, 30, 30); // Rojo vino al estar activo
            }
        }

        // Botones de la fila superior
        private void button1_Click(object sender, EventArgs e)
        {
            MostrarSubMenu(panel1, (Button)sender);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            MostrarSubMenu(flowLayoutPanel1, (Button)sender);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            MostrarSubMenu(panel2, (Button)sender);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            MostrarSubMenu(panel3, (Button)sender);
        }

        private void button6_Click(object sender, EventArgs e)
        {
            MostrarSubMenu(panel4, (Button)sender);
        }

        // --- BOTONES DE RAMA ---

        // Preparación de Pedido (CORE Cocina)
        private void button7_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new frmPreparacion());
        }

        // Pre-preparación (Complementos Cocina)
        private void button13_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new frmPrePreparaciones());
        }

        // Mantenedor Empleado
        private void button11_Click_1(object sender, EventArgs e)
        {
            AbrirFormulario(new Empleados());
        }

        private void btn_Venta_a_Pedido_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new Venta_a_Pedido());
        }

        private void btn_Inventario_fisico_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new Inventario_Fisico());
        }

        private void Ajuste_Inventario_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new frmAjusteInventario());
        }

        private void button8_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new frmAbastecimiento());
        }

        private void button9_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new frmModuloSalidaInsumos());
        }

        private void btnSolicitudInsumos_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FrmSolicitudInsumos());
        }

        private void btnProveedor_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new frmMantenedorProveedor());
        }

        private void btnInsumos_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new Insumos1());
        }

        private void btn_Clientes_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new Clientes());
        }

        // --- BOTONES DE LA RAMA MAIN ---

        private void btnMantenedorProducto_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new MantenedorProducto(), true);
        }

        private void btnMantenedorMesas_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new Mesas(), true);
        }

        private void button12_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new InformeInsumos(), true);
        }

        private void btnProducto_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new MantenedorProducto(), true);
        }

        private void btn_Mesas_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new Mesas(), true);
        }

        private void button12_Click_1(object sender, EventArgs e)
        {
            AbrirFormulario(new InformeInsumos(), true);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new ReservaMesa(), true);
        }
    }
}