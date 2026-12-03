namespace Estampida_Proyecto____Final___Grupo4
{
    partial class VentaPedido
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
            this.pnlIzquierda = new System.Windows.Forms.Panel();
            this.dgvCarta = new System.Windows.Forms.DataGridView();
            this.cmbCategoria = new System.Windows.Forms.ComboBox();
            this.lblFiltroCat = new System.Windows.Forms.Label();
            this.pnlSuperiorReserva = new System.Windows.Forms.Panel();
            this.lblEstadoReservaMesa = new System.Windows.Forms.Label();
            this.cmbMesasLibres = new System.Windows.Forms.ComboBox();
            this.lblMesaLibre = new System.Windows.Forms.Label();
            this.btnValidarReserva = new System.Windows.Forms.Button();
            this.txtCodigoReserva = new System.Windows.Forms.TextBox();
            this.lblCodigoReserva = new System.Windows.Forms.Label();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.pnlDerecha = new System.Windows.Forms.Panel();
            this.btnSeguirAgregando = new System.Windows.Forms.Button();
            this.btnGrabarPedido = new System.Windows.Forms.Button();
            this.btnQuitarItem = new System.Windows.Forms.Button();
            this.lblTotal = new System.Windows.Forms.Label();
            this.dgvPedido = new System.Windows.Forms.DataGridView();
            this.colProducto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCantidad = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPrecio = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSubtotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colModificacion = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblPedidoActual = new System.Windows.Forms.Label();
            this.pnlIzquierda.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCarta)).BeginInit();
            this.pnlSuperiorReserva.SuspendLayout();
            this.pnlDerecha.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPedido)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlIzquierda
            // 
            this.pnlIzquierda.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(246)))), ((int)(((byte)(242)))));
            this.pnlIzquierda.Controls.Add(this.dgvCarta);
            this.pnlIzquierda.Controls.Add(this.cmbCategoria);
            this.pnlIzquierda.Controls.Add(this.lblFiltroCat);
            this.pnlIzquierda.Controls.Add(this.pnlSuperiorReserva);
            this.pnlIzquierda.Controls.Add(this.lblSubtitulo);
            this.pnlIzquierda.Controls.Add(this.lblTitulo);
            this.pnlIzquierda.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlIzquierda.Location = new System.Drawing.Point(0, 0);
            this.pnlIzquierda.Name = "pnlIzquierda";
            this.pnlIzquierda.Padding = new System.Windows.Forms.Padding(20);
            this.pnlIzquierda.Size = new System.Drawing.Size(760, 650);
            this.pnlIzquierda.TabIndex = 0;
            this.pnlIzquierda.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlIzquierda_Paint);
            // 
            // dgvCarta
            // 
            this.dgvCarta.AllowUserToAddRows = false;
            this.dgvCarta.AllowUserToDeleteRows = false;
            this.dgvCarta.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvCarta.BackgroundColor = System.Drawing.Color.White;
            this.dgvCarta.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCarta.Location = new System.Drawing.Point(23, 205);
            this.dgvCarta.Name = "dgvCarta";
            this.dgvCarta.RowHeadersVisible = false;
            this.dgvCarta.Size = new System.Drawing.Size(714, 422);
            this.dgvCarta.TabIndex = 5;
            this.dgvCarta.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvCarta_CellDoubleClick);
            // 
            // cmbCategoria
            // 
            this.cmbCategoria.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCategoria.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbCategoria.FormattingEnabled = true;
            this.cmbCategoria.Location = new System.Drawing.Point(97, 168);
            this.cmbCategoria.Name = "cmbCategoria";
            this.cmbCategoria.Size = new System.Drawing.Size(220, 25);
            this.cmbCategoria.TabIndex = 4;
            this.cmbCategoria.SelectedIndexChanged += new System.EventHandler(this.cmbCategoria_SelectedIndexChanged);
            // 
            // lblFiltroCat
            // 
            this.lblFiltroCat.AutoSize = true;
            this.lblFiltroCat.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblFiltroCat.Location = new System.Drawing.Point(22, 171);
            this.lblFiltroCat.Name = "lblFiltroCat";
            this.lblFiltroCat.Size = new System.Drawing.Size(71, 17);
            this.lblFiltroCat.TabIndex = 3;
            this.lblFiltroCat.Text = "Categoría:";
            // 
            // pnlSuperiorReserva
            // 
            this.pnlSuperiorReserva.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlSuperiorReserva.BackColor = System.Drawing.Color.White;
            this.pnlSuperiorReserva.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlSuperiorReserva.Controls.Add(this.lblEstadoReservaMesa);
            this.pnlSuperiorReserva.Controls.Add(this.cmbMesasLibres);
            this.pnlSuperiorReserva.Controls.Add(this.lblMesaLibre);
            this.pnlSuperiorReserva.Controls.Add(this.btnValidarReserva);
            this.pnlSuperiorReserva.Controls.Add(this.txtCodigoReserva);
            this.pnlSuperiorReserva.Controls.Add(this.lblCodigoReserva);
            this.pnlSuperiorReserva.Location = new System.Drawing.Point(23, 76);
            this.pnlSuperiorReserva.Name = "pnlSuperiorReserva";
            this.pnlSuperiorReserva.Size = new System.Drawing.Size(714, 78);
            this.pnlSuperiorReserva.TabIndex = 2;
            // 
            // lblEstadoReservaMesa
            // 
            this.lblEstadoReservaMesa.AutoSize = true;
            this.lblEstadoReservaMesa.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblEstadoReservaMesa.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(50)))));
            this.lblEstadoReservaMesa.Location = new System.Drawing.Point(500, 34);
            this.lblEstadoReservaMesa.Name = "lblEstadoReservaMesa";
            this.lblEstadoReservaMesa.Size = new System.Drawing.Size(142, 15);
            this.lblEstadoReservaMesa.TabIndex = 5;
            this.lblEstadoReservaMesa.Text = "Sin reserva seleccionada";
            // 
            // cmbMesasLibres
            // 
            this.cmbMesasLibres.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMesasLibres.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbMesasLibres.FormattingEnabled = true;
            this.cmbMesasLibres.Location = new System.Drawing.Point(281, 30);
            this.cmbMesasLibres.Name = "cmbMesasLibres";
            this.cmbMesasLibres.Size = new System.Drawing.Size(205, 25);
            this.cmbMesasLibres.TabIndex = 4;
            this.cmbMesasLibres.SelectedIndexChanged += new System.EventHandler(this.cmbMesasLibres_SelectedIndexChanged);
            // 
            // lblMesaLibre
            // 
            this.lblMesaLibre.AutoSize = true;
            this.lblMesaLibre.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblMesaLibre.Location = new System.Drawing.Point(278, 10);
            this.lblMesaLibre.Name = "lblMesaLibre";
            this.lblMesaLibre.Size = new System.Drawing.Size(112, 15);
            this.lblMesaLibre.TabIndex = 3;
            this.lblMesaLibre.Text = "O seleccione mesa:";
            // 
            // btnValidarReserva
            // 
            this.btnValidarReserva.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(168)))), ((int)(((byte)(58)))), ((int)(((byte)(31)))));
            this.btnValidarReserva.FlatAppearance.BorderSize = 0;
            this.btnValidarReserva.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnValidarReserva.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnValidarReserva.ForeColor = System.Drawing.Color.White;
            this.btnValidarReserva.Location = new System.Drawing.Point(153, 30);
            this.btnValidarReserva.Name = "btnValidarReserva";
            this.btnValidarReserva.Size = new System.Drawing.Size(105, 26);
            this.btnValidarReserva.TabIndex = 2;
            this.btnValidarReserva.Text = "Validar reserva";
            this.btnValidarReserva.UseVisualStyleBackColor = false;
            this.btnValidarReserva.Click += new System.EventHandler(this.btnValidarReserva_Click);
            // 
            // txtCodigoReserva
            // 
            this.txtCodigoReserva.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtCodigoReserva.Location = new System.Drawing.Point(15, 31);
            this.txtCodigoReserva.Name = "txtCodigoReserva";
            this.txtCodigoReserva.Size = new System.Drawing.Size(130, 24);
            this.txtCodigoReserva.TabIndex = 1;
            // 
            // lblCodigoReserva
            // 
            this.lblCodigoReserva.AutoSize = true;
            this.lblCodigoReserva.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblCodigoReserva.Location = new System.Drawing.Point(12, 10);
            this.lblCodigoReserva.Name = "lblCodigoReserva";
            this.lblCodigoReserva.Size = new System.Drawing.Size(119, 15);
            this.lblCodigoReserva.TabIndex = 0;
            this.lblCodigoReserva.Text = "Código vale reserva:";
            // 
            // lblSubtitulo
            // 
            this.lblSubtitulo.AutoSize = true;
            this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSubtitulo.ForeColor = System.Drawing.Color.DimGray;
            this.lblSubtitulo.Location = new System.Drawing.Point(22, 48);
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.Size = new System.Drawing.Size(280, 17);
            this.lblSubtitulo.TabIndex = 1;
            this.lblSubtitulo.Text = "Haz doble clic en un producto para agregarlo.";
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(34)))), ((int)(((byte)(30)))));
            this.lblTitulo.Location = new System.Drawing.Point(20, 16);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(186, 30);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Registrar pedido";
            // 
            // pnlDerecha
            // 
            this.pnlDerecha.BackColor = System.Drawing.Color.White;
            this.pnlDerecha.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlDerecha.Controls.Add(this.btnSeguirAgregando);
            this.pnlDerecha.Controls.Add(this.btnGrabarPedido);
            this.pnlDerecha.Controls.Add(this.btnQuitarItem);
            this.pnlDerecha.Controls.Add(this.lblTotal);
            this.pnlDerecha.Controls.Add(this.dgvPedido);
            this.pnlDerecha.Controls.Add(this.lblPedidoActual);
            this.pnlDerecha.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlDerecha.Location = new System.Drawing.Point(760, 0);
            this.pnlDerecha.Name = "pnlDerecha";
            this.pnlDerecha.Padding = new System.Windows.Forms.Padding(18);
            this.pnlDerecha.Size = new System.Drawing.Size(380, 650);
            this.pnlDerecha.TabIndex = 1;
            // 
            // btnSeguirAgregando
            // 
            this.btnSeguirAgregando.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSeguirAgregando.BackColor = System.Drawing.Color.White;
            this.btnSeguirAgregando.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSeguirAgregando.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSeguirAgregando.Location = new System.Drawing.Point(18, 585);
            this.btnSeguirAgregando.Name = "btnSeguirAgregando";
            this.btnSeguirAgregando.Size = new System.Drawing.Size(342, 40);
            this.btnSeguirAgregando.TabIndex = 5;
            this.btnSeguirAgregando.Text = "Seguir agregando";
            this.btnSeguirAgregando.UseVisualStyleBackColor = false;
            this.btnSeguirAgregando.Click += new System.EventHandler(this.btnSeguirAgregando_Click);
            // 
            // btnGrabarPedido
            // 
            this.btnGrabarPedido.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnGrabarPedido.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(168)))), ((int)(((byte)(58)))), ((int)(((byte)(31)))));
            this.btnGrabarPedido.FlatAppearance.BorderSize = 0;
            this.btnGrabarPedido.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGrabarPedido.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnGrabarPedido.ForeColor = System.Drawing.Color.White;
            this.btnGrabarPedido.Location = new System.Drawing.Point(18, 535);
            this.btnGrabarPedido.Name = "btnGrabarPedido";
            this.btnGrabarPedido.Size = new System.Drawing.Size(342, 42);
            this.btnGrabarPedido.TabIndex = 4;
            this.btnGrabarPedido.Text = "Grabar pedido";
            this.btnGrabarPedido.UseVisualStyleBackColor = false;
            this.btnGrabarPedido.Click += new System.EventHandler(this.btnGrabarPedido_Click);
            // 
            // btnQuitarItem
            // 
            this.btnQuitarItem.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnQuitarItem.BackColor = System.Drawing.Color.WhiteSmoke;
            this.btnQuitarItem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQuitarItem.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnQuitarItem.Location = new System.Drawing.Point(18, 456);
            this.btnQuitarItem.Name = "btnQuitarItem";
            this.btnQuitarItem.Size = new System.Drawing.Size(115, 30);
            this.btnQuitarItem.TabIndex = 3;
            this.btnQuitarItem.Text = "Quitar ítem";
            this.btnQuitarItem.UseVisualStyleBackColor = false;
            this.btnQuitarItem.Click += new System.EventHandler(this.btnQuitarItem_Click);
            // 
            // lblTotal
            // 
            this.lblTotal.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTotal.AutoSize = true;
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTotal.Location = new System.Drawing.Point(215, 495);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(122, 25);
            this.lblTotal.TabIndex = 2;
            this.lblTotal.Text = "Total: S/ 0.00";
            // 
            // dgvPedido
            // 
            this.dgvPedido.AllowUserToAddRows = false;
            this.dgvPedido.AllowUserToDeleteRows = false;
            this.dgvPedido.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvPedido.BackgroundColor = System.Drawing.Color.White;
            this.dgvPedido.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPedido.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colProducto,
            this.colCantidad,
            this.colPrecio,
            this.colSubtotal,
            this.colModificacion});
            this.dgvPedido.Location = new System.Drawing.Point(18, 56);
            this.dgvPedido.Name = "dgvPedido";
            this.dgvPedido.RowHeadersVisible = false;
            this.dgvPedido.Size = new System.Drawing.Size(342, 390);
            this.dgvPedido.TabIndex = 1;
            // 
            // colProducto
            // 
            this.colProducto.DataPropertyName = "NombreProducto";
            this.colProducto.HeaderText = "Producto";
            this.colProducto.Name = "colProducto";
            // 
            // colCantidad
            // 
            this.colCantidad.DataPropertyName = "Cantidad";
            this.colCantidad.HeaderText = "Cant.";
            this.colCantidad.Name = "colCantidad";
            // 
            // colPrecio
            // 
            this.colPrecio.DataPropertyName = "PrecioUnitario";
            this.colPrecio.HeaderText = "Precio";
            this.colPrecio.Name = "colPrecio";
            // 
            // colSubtotal
            // 
            this.colSubtotal.DataPropertyName = "Subtotal";
            this.colSubtotal.HeaderText = "Subtotal";
            this.colSubtotal.Name = "colSubtotal";
            // 
            // colModificacion
            // 
            this.colModificacion.DataPropertyName = "Modificacion";
            this.colModificacion.HeaderText = "Modificación";
            this.colModificacion.Name = "colModificacion";
            // 
            // lblPedidoActual
            // 
            this.lblPedidoActual.AutoSize = true;
            this.lblPedidoActual.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblPedidoActual.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(34)))), ((int)(((byte)(30)))));
            this.lblPedidoActual.Location = new System.Drawing.Point(18, 18);
            this.lblPedidoActual.Name = "lblPedidoActual";
            this.lblPedidoActual.Size = new System.Drawing.Size(132, 25);
            this.lblPedidoActual.TabIndex = 0;
            this.lblPedidoActual.Text = "Pedido actual";
            // 
            // VentaPedido
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1140, 650);
            this.Controls.Add(this.pnlIzquierda);
            this.Controls.Add(this.pnlDerecha);
            this.Name = "VentaPedido";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Venta a pedido - La Estampida";
            this.Load += new System.EventHandler(this.VentaPedido_Load);
            this.pnlIzquierda.ResumeLayout(false);
            this.pnlIzquierda.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCarta)).EndInit();
            this.pnlSuperiorReserva.ResumeLayout(false);
            this.pnlSuperiorReserva.PerformLayout();
            this.pnlDerecha.ResumeLayout(false);
            this.pnlDerecha.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPedido)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlIzquierda;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.Panel pnlSuperiorReserva;
        private System.Windows.Forms.Label lblCodigoReserva;
        private System.Windows.Forms.TextBox txtCodigoReserva;
        private System.Windows.Forms.Button btnValidarReserva;
        private System.Windows.Forms.Label lblMesaLibre;
        private System.Windows.Forms.ComboBox cmbMesasLibres;
        private System.Windows.Forms.Label lblEstadoReservaMesa;
        private System.Windows.Forms.Label lblFiltroCat;
        private System.Windows.Forms.ComboBox cmbCategoria;
        private System.Windows.Forms.DataGridView dgvCarta;
        private System.Windows.Forms.Panel pnlDerecha;
        private System.Windows.Forms.Label lblPedidoActual;
        private System.Windows.Forms.DataGridView dgvPedido;
        private System.Windows.Forms.DataGridViewTextBoxColumn colProducto;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCantidad;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPrecio;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSubtotal;
        private System.Windows.Forms.DataGridViewTextBoxColumn colModificacion;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Button btnQuitarItem;
        private System.Windows.Forms.Button btnGrabarPedido;
        private System.Windows.Forms.Button btnSeguirAgregando;
    }
}