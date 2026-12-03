namespace Estampida_Proyecto____Final___Grupo4
{
    partial class ModificarProductoForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        private void InitializeComponent()
        {
            this.pnlFoto = new System.Windows.Forms.Panel();
            this.lblFotoTexto = new System.Windows.Forms.Label();
            this.lblNombrePlato = new System.Windows.Forms.Label();
            this.lblPrecioUnitario = new System.Windows.Forms.Label();
            this.lblDisponibles = new System.Windows.Forms.Label();
            this.lblTextoCantidad = new System.Windows.Forms.Label();
            this.btnMenos = new System.Windows.Forms.Button();
            this.lblCantidad = new System.Windows.Forms.Label();
            this.btnMas = new System.Windows.Forms.Button();
            this.lblModificacionTitulo = new System.Windows.Forms.Label();
            this.txtModificacion = new System.Windows.Forms.TextBox();
            this.lblNotaCocina = new System.Windows.Forms.Label();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.btnAgregarPedido = new System.Windows.Forms.Button();
            this.pnlFoto.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlFoto
            // 
            this.pnlFoto.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(221)))), ((int)(((byte)(194)))));
            this.pnlFoto.Controls.Add(this.lblFotoTexto);
            this.pnlFoto.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFoto.Location = new System.Drawing.Point(0, 0);
            this.pnlFoto.Name = "pnlFoto";
            this.pnlFoto.Size = new System.Drawing.Size(440, 130);
            this.pnlFoto.TabIndex = 0;
            // 
            // lblFotoTexto
            // 
            this.lblFotoTexto.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblFotoTexto.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblFotoTexto.ForeColor = System.Drawing.Color.DimGray;
            this.lblFotoTexto.Location = new System.Drawing.Point(0, 0);
            this.lblFotoTexto.Name = "lblFotoTexto";
            this.lblFotoTexto.Size = new System.Drawing.Size(440, 130);
            this.lblFotoTexto.TabIndex = 0;
            this.lblFotoTexto.Text = "Foto del plato";
            this.lblFotoTexto.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblNombrePlato
            // 
            this.lblNombrePlato.AutoSize = true;
            this.lblNombrePlato.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblNombrePlato.Location = new System.Drawing.Point(22, 145);
            this.lblNombrePlato.Name = "lblNombrePlato";
            this.lblNombrePlato.Size = new System.Drawing.Size(140, 25);
            this.lblNombrePlato.TabIndex = 1;
            this.lblNombrePlato.Text = "Lomo saltado";
            // 
            // lblPrecioUnitario
            // 
            this.lblPrecioUnitario.AutoSize = true;
            this.lblPrecioUnitario.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblPrecioUnitario.Location = new System.Drawing.Point(335, 146);
            this.lblPrecioUnitario.Name = "lblPrecioUnitario";
            this.lblPrecioUnitario.Size = new System.Drawing.Size(82, 25);
            this.lblPrecioUnitario.TabIndex = 2;
            this.lblPrecioUnitario.Text = "S/ 28.00";
            // 
            // lblDisponibles
            // 
            this.lblDisponibles.AutoSize = true;
            this.lblDisponibles.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(245)))), ((int)(((byte)(233)))));
            this.lblDisponibles.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblDisponibles.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(50)))));
            this.lblDisponibles.Location = new System.Drawing.Point(25, 178);
            this.lblDisponibles.Name = "lblDisponibles";
            this.lblDisponibles.Padding = new System.Windows.Forms.Padding(6, 2, 6, 2);
            this.lblDisponibles.Size = new System.Drawing.Size(96, 19);
            this.lblDisponibles.TabIndex = 3;
            this.lblDisponibles.Text = "12 disponibles";
            // 
            // lblTextoCantidad
            // 
            this.lblTextoCantidad.AutoSize = true;
            this.lblTextoCantidad.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTextoCantidad.Location = new System.Drawing.Point(24, 222);
            this.lblTextoCantidad.Name = "lblTextoCantidad";
            this.lblTextoCantidad.Size = new System.Drawing.Size(66, 19);
            this.lblTextoCantidad.TabIndex = 4;
            this.lblTextoCantidad.Text = "Cantidad";
            // 
            // btnMenos
            // 
            this.btnMenos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMenos.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnMenos.Location = new System.Drawing.Point(295, 212);
            this.btnMenos.Name = "btnMenos";
            this.btnMenos.Size = new System.Drawing.Size(38, 36);
            this.btnMenos.TabIndex = 5;
            this.btnMenos.Text = "-";
            this.btnMenos.UseVisualStyleBackColor = true;
            this.btnMenos.Click += new System.EventHandler(this.btnMenos_Click);
            // 
            // lblCantidad
            // 
            this.lblCantidad.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblCantidad.Location = new System.Drawing.Point(339, 212);
            this.lblCantidad.Name = "lblCantidad";
            this.lblCantidad.Size = new System.Drawing.Size(34, 36);
            this.lblCantidad.TabIndex = 6;
            this.lblCantidad.Text = "1";
            this.lblCantidad.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnMas
            // 
            this.btnMas.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMas.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnMas.Location = new System.Drawing.Point(379, 212);
            this.btnMas.Name = "btnMas";
            this.btnMas.Size = new System.Drawing.Size(38, 36);
            this.btnMas.TabIndex = 7;
            this.btnMas.Text = "+";
            this.btnMas.UseVisualStyleBackColor = true;
            this.btnMas.Click += new System.EventHandler(this.btnMas_Click);
            // 
            // lblModificacionTitulo
            // 
            this.lblModificacionTitulo.AutoSize = true;
            this.lblModificacionTitulo.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblModificacionTitulo.Location = new System.Drawing.Point(24, 268);
            this.lblModificacionTitulo.Name = "lblModificacionTitulo";
            this.lblModificacionTitulo.Size = new System.Drawing.Size(219, 17);
            this.lblModificacionTitulo.TabIndex = 8;
            this.lblModificacionTitulo.Text = "Modificación requerida (opcional)";
            // 
            // txtModificacion
            // 
            this.txtModificacion.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtModificacion.Location = new System.Drawing.Point(27, 292);
            this.txtModificacion.Multiline = true;
            this.txtModificacion.Name = "txtModificacion";
            this.txtModificacion.Size = new System.Drawing.Size(390, 62);
            this.txtModificacion.TabIndex = 9;
            // 
            // lblNotaCocina
            // 
            this.lblNotaCocina.AutoSize = true;
            this.lblNotaCocina.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblNotaCocina.ForeColor = System.Drawing.Color.DimGray;
            this.lblNotaCocina.Location = new System.Drawing.Point(24, 362);
            this.lblNotaCocina.Name = "lblNotaCocina";
            this.lblNotaCocina.Size = new System.Drawing.Size(344, 15);
            this.lblNotaCocina.TabIndex = 10;
            this.lblNotaCocina.Text = "Se guarda junto al producto en el detalle del pedido y se envía a cocina.";
            // 
            // btnCancelar
            // 
            this.btnCancelar.BackColor = System.Drawing.Color.White;
            this.btnCancelar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnCancelar.Location = new System.Drawing.Point(27, 395);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(130, 42);
            this.btnCancelar.TabIndex = 11;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = false;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // btnAgregarPedido
            // 
            this.btnAgregarPedido.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(168)))), ((int)(((byte)(58)))), ((int)(((byte)(31)))));
            this.btnAgregarPedido.FlatAppearance.BorderSize = 0;
            this.btnAgregarPedido.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAgregarPedido.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnAgregarPedido.ForeColor = System.Drawing.Color.White;
            this.btnAgregarPedido.Location = new System.Drawing.Point(168, 395);
            this.btnAgregarPedido.Name = "btnAgregarPedido";
            this.btnAgregarPedido.Size = new System.Drawing.Size(249, 42);
            this.btnAgregarPedido.TabIndex = 12;
            this.btnAgregarPedido.Text = "Agregar al pedido · S/ 28.00";
            this.btnAgregarPedido.UseVisualStyleBackColor = false;
            this.btnAgregarPedido.Click += new System.EventHandler(this.btnAgregarPedido_Click);
            // 
            // ModificarProductoForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(440, 460);
            this.Controls.Add(this.btnAgregarPedido);
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.lblNotaCocina);
            this.Controls.Add(this.txtModificacion);
            this.Controls.Add(this.lblModificacionTitulo);
            this.Controls.Add(this.btnMas);
            this.Controls.Add(this.lblCantidad);
            this.Controls.Add(this.btnMenos);
            this.Controls.Add(this.lblTextoCantidad);
            this.Controls.Add(this.lblDisponibles);
            this.Controls.Add(this.lblPrecioUnitario);
            this.Controls.Add(this.lblNombrePlato);
            this.Controls.Add(this.pnlFoto);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ModificarProductoForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Detalle del producto";
            this.pnlFoto.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlFoto;
        private System.Windows.Forms.Label lblFotoTexto;
        private System.Windows.Forms.Label lblNombrePlato;
        private System.Windows.Forms.Label lblPrecioUnitario;
        private System.Windows.Forms.Label lblDisponibles;
        private System.Windows.Forms.Label lblTextoCantidad;
        private System.Windows.Forms.Button btnMenos;
        private System.Windows.Forms.Label lblCantidad;
        private System.Windows.Forms.Button btnMas;
        private System.Windows.Forms.Label lblModificacionTitulo;
        private System.Windows.Forms.TextBox txtModificacion;
        private System.Windows.Forms.Label lblNotaCocina;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Button btnAgregarPedido;
    }
}