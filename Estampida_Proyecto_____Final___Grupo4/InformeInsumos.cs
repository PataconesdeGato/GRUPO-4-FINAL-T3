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
    public partial class InformeInsumos : Form
    {
        public InformeInsumos()
        {
            InitializeComponent();
        }
        private void btnPedidoInsumos_Click(object sender, EventArgs e)
        {
            var frm = new PedidoInsumos();
            UITheme.AplicarTema(frm);
            frm.ShowDialog(this);
        }

        private void btnNotaInsumos_Click(object sender, EventArgs e)
        {
            var frm = new NotaInsumos();
            UITheme.AplicarTema(frm);
            frm.ShowDialog(this);
        }

        private void InformeInsumos_FormClosing(object sender, FormClosingEventArgs e)
        {
            Form Menu_Principal = Application.OpenForms["Menu_Principal"];
            if (Menu_Principal != null)
            {
                Menu_Principal.Show();
            }
            
        }

        private void InformeInsumos_FormClosing(object sender, FormClosingEventArgs e)
        {
            Form Menu_Principal = Application.OpenForms["Menu_Principal"];
            if (Menu_Principal != null)
            {
                Menu_Principal.Show();
            }
            
        }
    }
}
