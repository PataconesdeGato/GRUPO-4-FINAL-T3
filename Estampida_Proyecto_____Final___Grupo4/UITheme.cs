using System;
using System.Drawing;
using System.Windows.Forms;

namespace Estampida_Proyecto_____Final___Grupo4
{
    /// <summary>
    /// Tema visual unificado "La Estampida" para todos los formularios WinForms.
    /// Aplica paleta de colores, tipografía, grillas modernas y botones semánticos.
    /// </summary>
    public static class UITheme
    {
        public static readonly Color CafeOscuro = Color.FromArgb(44, 24, 16);
        public static readonly Color CafeMedio = Color.FromArgb(61, 35, 23);
        public static readonly Color RojoVino = Color.FromArgb(139, 30, 30);
        public static readonly Color RojoVinoHover = Color.FromArgb(165, 38, 38);
        public static readonly Color VerdeExito = Color.FromArgb(25, 118, 72);
        public static readonly Color FondoCrema = Color.FromArgb(246, 244, 241);
        public static readonly Color FondoTarjeta = Color.White;
        public static readonly Color BordeSuave = Color.FromArgb(220, 214, 206);
        public static readonly Color FilaAlterna = Color.FromArgb(250, 248, 245);
        public static readonly Color SeleccionSuave = Color.FromArgb(243, 220, 220);
        public static readonly Color TextoOscuro = Color.FromArgb(33, 37, 41);
        public static readonly Color Neutro = Color.FromArgb(233, 236, 239);

        public static void AplicarTema(Form form)
        {
            if (form == null) return;

            form.BackColor = FondoCrema;
            form.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            form.ForeColor = TextoOscuro;

            AplicarEnControles(form.Controls);
        }

        private static void AplicarEnControles(Control.ControlCollection controls)
        {
            foreach (Control c in controls)
            {
                if (c is DataGridView dgv)
                {
                    EstilizarGrid(dgv);
                }
                else if (c is Button btn)
                {
                    EstilizarBoton(btn);
                }
                else if (c is GroupBox grp)
                {
                    grp.ForeColor = CafeOscuro;
                    grp.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                    AplicarEnControles(grp.Controls);
                }
                else if (c is TabControl tab)
                {
                    tab.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
                    AplicarEnControles(tab.Controls);
                }
                else if (c is TextBox txt)
                {
                    txt.BorderStyle = BorderStyle.FixedSingle;
                    if (!txt.ReadOnly) txt.BackColor = Color.White;
                }
                else if (c is ComboBox cbo)
                {
                    cbo.FlatStyle = FlatStyle.Flat;
                    cbo.BackColor = Color.White;
                }
                else if (c is StatusStrip ss)
                {
                    ss.BackColor = CafeOscuro;
                    ss.ForeColor = Color.White;
                    foreach (ToolStripItem item in ss.Items)
                        item.ForeColor = Color.White;
                }
                else if (c.HasChildren)
                {
                    AplicarEnControles(c.Controls);
                }
            }
        }

        public static void EstilizarGrid(DataGridView dgv)
        {
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.FixedSingle;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.GridColor = BordeSuave;
            dgv.EnableHeadersVisualStyles = false;
            dgv.RowHeadersVisible = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = CafeOscuro;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 4, 6, 4);
            if (dgv.ColumnHeadersHeight < 32) dgv.ColumnHeadersHeight = 32;

            dgv.DefaultCellStyle.BackColor = Color.White;
            dgv.DefaultCellStyle.ForeColor = TextoOscuro;
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            dgv.DefaultCellStyle.SelectionBackColor = SeleccionSuave;
            dgv.DefaultCellStyle.SelectionForeColor = CafeOscuro;
            dgv.DefaultCellStyle.Padding = new Padding(4, 2, 4, 2);

            dgv.AlternatingRowsDefaultCellStyle.BackColor = FilaAlterna;
            if (dgv.RowTemplate.Height < 26) dgv.RowTemplate.Height = 26;
        }

        public static void EstilizarBoton(Button btn)
        {
            // Respetar botones que ya pertenecen a paneles del menú principal
            if (btn.Parent is Panel && btn.Parent.Name == "pnlHeader") return;

            btn.FlatStyle = FlatStyle.Flat;
            btn.Cursor = Cursors.Hand;
            btn.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            string t = (btn.Text ?? "").ToLowerInvariant();
            if (t.Contains("confirmar") || t.Contains("registrar") || t.Contains("guardar") || t.Contains("enviar"))
            {
                btn.BackColor = RojoVino;
                btn.ForeColor = Color.White;
                btn.FlatAppearance.BorderSize = 0;
                btn.FlatAppearance.MouseOverBackColor = RojoVinoHover;
            }
            else if (t.Contains("nuevo") || t.Contains("agregar") || t.Contains("programar") || t.Contains("usar"))
            {
                btn.BackColor = VerdeExito;
                btn.ForeColor = Color.White;
                btn.FlatAppearance.BorderSize = 0;
            }
            else if (t.Contains("anular") || t.Contains("deshabilitar") || t.Contains("quitar"))
            {
                btn.BackColor = Color.FromArgb(180, 43, 55);
                btn.ForeColor = Color.White;
                btn.FlatAppearance.BorderSize = 0;
            }
            else if (t.Contains("buscar") || t.Contains("validar") || t.Contains("ver ") || t.Contains("consultar") || t.Contains("comparar"))
            {
                btn.BackColor = CafeMedio;
                btn.ForeColor = Color.White;
                btn.FlatAppearance.BorderSize = 0;
            }
            else
            {
                btn.BackColor = Neutro;
                btn.ForeColor = TextoOscuro;
                btn.FlatAppearance.BorderColor = BordeSuave;
                btn.FlatAppearance.BorderSize = 1;
            }
        }
    }
}
