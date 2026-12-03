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
<<<<<<< Updated upstream
=======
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
            ventana.Show();
            if (ocultarMenu) this.Hide();
>>>>>>> Stashed changes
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

        // Preparacion de Pedido
        private void button7_Click(object sender, EventArgs e)
        {
            // Preparación_de_Pedido ventana = new Preparación_de_Pedido();
            // ventana.Show();
        }

        // Mantenedor Empleado
        private void button11_Click_1(object sender, EventArgs e)
        {
            Empleados ventana = new Empleados();
            ventana.Show();
        }

        private void btn_Venta_a_Pedido_Click(object sender, EventArgs e)
        {
            //Venta_a_Pedido ventana = new Venta_a_Pedido();
            //ventana.Show();
        }

        private void btn_Inventario_fisico_Click(object sender, EventArgs e)
        {
            // Inventario_Fisico ventana = new Inventario_Fisico();
            // ventana.Show();
        }

        private void Ajuste_Inventario_Click(object sender, EventArgs e)
        {
            // frmAjusteInventario ventana = new frmAjusteInventario();
            // ventana.Show();
        }

        private void btnInsumos_Click(object sender, EventArgs e)
        {
            Insumos1 ventana = new Insumos1();
            ventana.Show();
        }

        private void btn_Clientes_Click(object sender, EventArgs e)
        {
            Clientes ventana = new Clientes();
            ventana.Show();
        }

        // --- BOTONES DE LA RAMA MAIN ---

        private void btnMantenedorProducto_Click(object sender, EventArgs e)
        {
            MantenedorProducto mantenedorProducto = new MantenedorProducto();
            mantenedorProducto.Show();
            this.Hide();
        }

        private void button13_Click(object sender, EventArgs e)
        {
            MantenedorProductoCategoria mantenedorProductoCategoria = new MantenedorProductoCategoria();
            mantenedorProductoCategoria.Show();
            this.Hide();
        }

        private void btnMantenedorMesas_Click(object sender, EventArgs e)
        {
            Mesas mesas = new Mesas();
            mesas.Show();
            this.Hide();
        }

        private void button12_Click(object sender, EventArgs e)
        {
            InformeInsumos informeInsumos = new InformeInsumos();
            informeInsumos.Show();
            this.Hide();
        }

        private void btnProducto_Click(object sender, EventArgs e)
        {
            MantenedorProducto mantenedorProducto = new MantenedorProducto();
            mantenedorProducto.Show();
            this.Hide();
        }

        private void btn_Mesas_Click(object sender, EventArgs e)
        {
            Mesas mesas = new Mesas();
            mesas.Show();
            this.Hide();
        }

        private void button12_Click_1(object sender, EventArgs e)
        {
            InformeInsumos mesas = new InformeInsumos();
            mesas.Show();
            this.Hide();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            ReservaMesa mesas = new ReservaMesa();
            mesas.Show();
            this.Hide();
        }
    }
}