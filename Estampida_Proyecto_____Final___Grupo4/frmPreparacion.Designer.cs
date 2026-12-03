namespace CAPA_PRESENTACION_
{
    partial class frmPreparacion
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
            this.tabControlCocina = new System.Windows.Forms.TabControl();
            this.tabPreparacionPedidos = new System.Windows.Forms.TabPage();
            this.splitPrincipal = new System.Windows.Forms.SplitContainer();
            this.dgvPedidosPendientes = new System.Windows.Forms.DataGridView();
            this.lblSubIzq = new System.Windows.Forms.Label();
            this.grpAccionesChef = new System.Windows.Forms.GroupBox();
            this.btnIniciarPreparacion = new System.Windows.Forms.Button();
            this.cboChef = new System.Windows.Forms.ComboBox();
            this.lblChef = new System.Windows.Forms.Label();
            this.btnConfirmarPedido = new System.Windows.Forms.Button();
            this.dgvInsumosReceta = new System.Windows.Forms.DataGridView();
            this.lblInsumosTitulo = new System.Windows.Forms.Label();
            this.dgvDetallePlatos = new System.Windows.Forms.DataGridView();
            this.lblPlatosTitulo = new System.Windows.Forms.Label();
            this.lblPedidoActual = new System.Windows.Forms.Label();
            this.dgvHistorialPreparacion = new System.Windows.Forms.DataGridView();
            this.lblHistorial = new System.Windows.Forms.Label();
            this.lblPrepSel = new System.Windows.Forms.Label();
            this.cboEstadoPrep = new System.Windows.Forms.ComboBox();
            this.btnActualizarEstadoPrep = new System.Windows.Forms.Button();
            this.tabPrePreparaciones = new System.Windows.Forms.TabPage();
            this.dgvPrePreparaciones = new System.Windows.Forms.DataGridView();
            this.grpPrePrep = new System.Windows.Forms.GroupBox();
            this.btnRegistrarPrePrep = new System.Windows.Forms.Button();
            this.txtObsPre = new System.Windows.Forms.TextBox();
            this.lblObsPre = new System.Windows.Forms.Label();
            this.numCantidadPre = new System.Windows.Forms.NumericUpDown();
            this.lblCantPre = new System.Windows.Forms.Label();
            this.cboInsumoPre = new System.Windows.Forms.ComboBox();
            this.lblInsumoPre = new System.Windows.Forms.Label();
            this.lblHeaderTitulo = new System.Windows.Forms.Label();
            this.cboUsuario = new System.Windows.Forms.ComboBox();
            this.lblUsuarioTop = new System.Windows.Forms.Label();
            this.tabControlCocina.SuspendLayout();
            this.tabPreparacionPedidos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitPrincipal)).BeginInit();
            this.splitPrincipal.Panel1.SuspendLayout();
            this.splitPrincipal.Panel2.SuspendLayout();
            this.splitPrincipal.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPedidosPendientes)).BeginInit();
            this.grpAccionesChef.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInsumosReceta)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetallePlatos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHistorialPreparacion)).BeginInit();
            this.tabPrePreparaciones.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPrePreparaciones)).BeginInit();
            this.grpPrePrep.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numCantidadPre)).BeginInit();
            this.SuspendLayout();
            // 
            // lblHeaderTitulo
            // 
            this.lblHeaderTitulo.AutoSize = true;
            this.lblHeaderTitulo.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblHeaderTitulo.Location = new System.Drawing.Point(16, 12);
            this.lblHeaderTitulo.Name = "lblHeaderTitulo";
            this.lblHeaderTitulo.Size = new System.Drawing.Size(372, 25);
            this.lblHeaderTitulo.TabIndex = 0;
            this.lblHeaderTitulo.Text = "LA ESTAMPIDA — Módulo CORE de Cocina";
            // 
            // lblUsuarioTop
            // 
            this.lblUsuarioTop.AutoSize = true;
            this.lblUsuarioTop.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblUsuarioTop.Location = new System.Drawing.Point(790, 18);
            this.lblUsuarioTop.Name = "lblUsuarioTop";
            this.lblUsuarioTop.Size = new System.Drawing.Size(96, 15);
            this.lblUsuarioTop.TabIndex = 1;
            this.lblUsuarioTop.Text = "Jefe de Cocina:";
            // 
            // cboUsuario
            // 
            this.cboUsuario.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboUsuario.FormattingEnabled = true;
            this.cboUsuario.Location = new System.Drawing.Point(892, 15);
            this.cboUsuario.Name = "cboUsuario";
            this.cboUsuario.Size = new System.Drawing.Size(170, 21);
            this.cboUsuario.TabIndex = 2;
            // 
            // tabControlCocina
            // 
            this.tabControlCocina.Controls.Add(this.tabPreparacionPedidos);
            this.tabControlCocina.Controls.Add(this.tabPrePreparaciones);
            this.tabControlCocina.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.tabControlCocina.Location = new System.Drawing.Point(16, 48);
            this.tabControlCocina.Name = "tabControlCocina";
            this.tabControlCocina.SelectedIndex = 0;
            this.tabControlCocina.Size = new System.Drawing.Size(1048, 610);
            this.tabControlCocina.TabIndex = 3;
            // 
            // tabPreparacionPedidos
            // 
            this.tabPreparacionPedidos.BackColor = System.Drawing.Color.WhiteSmoke;
            this.tabPreparacionPedidos.Controls.Add(this.btnActualizarEstadoPrep);
            this.tabPreparacionPedidos.Controls.Add(this.cboEstadoPrep);
            this.tabPreparacionPedidos.Controls.Add(this.lblPrepSel);
            this.tabPreparacionPedidos.Controls.Add(this.dgvHistorialPreparacion);
            this.tabPreparacionPedidos.Controls.Add(this.lblHistorial);
            this.tabPreparacionPedidos.Controls.Add(this.splitPrincipal);
            this.tabPreparacionPedidos.Location = new System.Drawing.Point(4, 25);
            this.tabPreparacionPedidos.Name = "tabPreparacionPedidos";
            this.tabPreparacionPedidos.Padding = new System.Windows.Forms.Padding(3);
            this.tabPreparacionPedidos.Size = new System.Drawing.Size(1040, 581);
            this.tabPreparacionPedidos.TabIndex = 0;
            this.tabPreparacionPedidos.Text = "1. Preparación de Pedidos (CORE)";
            // 
            // splitPrincipal
            // 
            this.splitPrincipal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.splitPrincipal.Location = new System.Drawing.Point(8, 8);
            this.splitPrincipal.Name = "splitPrincipal";
            this.splitPrincipal.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitPrincipal.Panel1
            // 
            this.splitPrincipal.Panel1.BackColor = System.Drawing.Color.White;
            this.splitPrincipal.Panel1.Controls.Add(this.dgvPedidosPendientes);
            this.splitPrincipal.Panel1.Controls.Add(this.lblSubIzq);
            // 
            // splitPrincipal.Panel2
            // 
            this.splitPrincipal.Panel2.BackColor = System.Drawing.Color.White;
            this.splitPrincipal.Panel2.Controls.Add(this.grpAccionesChef);
            this.splitPrincipal.Panel2.Controls.Add(this.dgvInsumosReceta);
            this.splitPrincipal.Panel2.Controls.Add(this.lblInsumosTitulo);
            this.splitPrincipal.Panel2.Controls.Add(this.dgvDetallePlatos);
            this.splitPrincipal.Panel2.Controls.Add(this.lblPlatosTitulo);
            this.splitPrincipal.Panel2.Controls.Add(this.lblPedidoActual);
            this.splitPrincipal.Size = new System.Drawing.Size(1024, 415);
            this.splitPrincipal.SplitterDistance = 135;
            this.splitPrincipal.TabIndex = 0;
            // 
            // lblSubIzq
            // 
            this.lblSubIzq.AutoSize = true;
            this.lblSubIzq.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblSubIzq.Location = new System.Drawing.Point(10, 8);
            this.lblSubIzq.Name = "lblSubIzq";
            this.lblSubIzq.Size = new System.Drawing.Size(277, 19);
            this.lblSubIzq.TabIndex = 0;
            this.lblSubIzq.Text = "Pedidos Pendientes (Clic para revisar):";
            // 
            // dgvPedidosPendientes
            // 
            this.dgvPedidosPendientes.AllowUserToAddRows = false;
            this.dgvPedidosPendientes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPedidosPendientes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPedidosPendientes.Location = new System.Drawing.Point(10, 30);
            this.dgvPedidosPendientes.Name = "dgvPedidosPendientes";
            this.dgvPedidosPendientes.ReadOnly = true;
            this.dgvPedidosPendientes.RowHeadersVisible = false;
            this.dgvPedidosPendientes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPedidosPendientes.Size = new System.Drawing.Size(1002, 96);
            this.dgvPedidosPendientes.TabIndex = 1;
            this.dgvPedidosPendientes.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPedidosPendientes_CellClick);
            // 
            // lblPedidoActual
            // 
            this.lblPedidoActual.AutoSize = true;
            this.lblPedidoActual.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblPedidoActual.ForeColor = System.Drawing.Color.DarkSlateBlue;
            this.lblPedidoActual.Location = new System.Drawing.Point(10, 6);
            this.lblPedidoActual.Name = "lblPedidoActual";
            this.lblPedidoActual.Size = new System.Drawing.Size(278, 20);
            this.lblPedidoActual.TabIndex = 0;
            this.lblPedidoActual.Text = "Seleccione un pedido arriba...";
            // 
            // lblPlatosTitulo
            // 
            this.lblPlatosTitulo.AutoSize = true;
            this.lblPlatosTitulo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblPlatosTitulo.Location = new System.Drawing.Point(10, 28);
            this.lblPlatosTitulo.Name = "lblPlatosTitulo";
            this.lblPlatosTitulo.Size = new System.Drawing.Size(219, 15);
            this.lblPlatosTitulo.TabIndex = 1;
            this.lblPlatosTitulo.Text = "Platos Solicitados y Modificaciones:";
            // 
            // dgvDetallePlatos
            // 
            this.dgvDetallePlatos.AllowUserToAddRows = false;
            this.dgvDetallePlatos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDetallePlatos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDetallePlatos.Location = new System.Drawing.Point(10, 48);
            this.dgvDetallePlatos.Name = "dgvDetallePlatos";
            this.dgvDetallePlatos.ReadOnly = true;
            this.dgvDetallePlatos.RowHeadersVisible = false;
            this.dgvDetallePlatos.Size = new System.Drawing.Size(445, 145);
            this.dgvDetallePlatos.TabIndex = 2;
            // 
            // lblInsumosTitulo
            // 
            this.lblInsumosTitulo.AutoSize = true;
            this.lblInsumosTitulo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblInsumosTitulo.Location = new System.Drawing.Point(468, 28);
            this.lblInsumosTitulo.Name = "lblInsumosTitulo";
            this.lblInsumosTitulo.Size = new System.Drawing.Size(278, 15);
            this.lblInsumosTitulo.TabIndex = 3;
            this.lblInsumosTitulo.Text = "Insumos en Cocina (Ingrese Cantidad a Usar):";
            // 
            // dgvInsumosReceta
            // 
            this.dgvInsumosReceta.AllowUserToAddRows = false;
            this.dgvInsumosReceta.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvInsumosReceta.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvInsumosReceta.Location = new System.Drawing.Point(468, 48);
            this.dgvInsumosReceta.Name = "dgvInsumosReceta";
            this.dgvInsumosReceta.ReadOnly = false;
            this.dgvInsumosReceta.RowHeadersVisible = false;
            this.dgvInsumosReceta.Size = new System.Drawing.Size(544, 145);
            this.dgvInsumosReceta.TabIndex = 4;
            this.dgvInsumosReceta.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvInsumosReceta_CellEndEdit);
            this.dgvInsumosReceta.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(this.dgvInsumosReceta_DataError);
            // 
            // grpAccionesChef
            // 
            this.grpAccionesChef.Controls.Add(this.btnIniciarPreparacion);
            this.grpAccionesChef.Controls.Add(this.cboChef);
            this.grpAccionesChef.Controls.Add(this.lblChef);
            this.grpAccionesChef.Controls.Add(this.btnConfirmarPedido);
            this.grpAccionesChef.Location = new System.Drawing.Point(10, 198);
            this.grpAccionesChef.Name = "grpAccionesChef";
            this.grpAccionesChef.Size = new System.Drawing.Size(1002, 68);
            this.grpAccionesChef.TabIndex = 5;
            this.grpAccionesChef.TabStop = false;
            this.grpAccionesChef.Text = "Flujo de Aprobación y Asignación (Jefe de Cocina)";
            // 
            // btnConfirmarPedido
            // 
            this.btnConfirmarPedido.BackColor = System.Drawing.Color.SteelBlue;
            this.btnConfirmarPedido.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConfirmarPedido.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnConfirmarPedido.ForeColor = System.Drawing.Color.White;
            this.btnConfirmarPedido.Location = new System.Drawing.Point(15, 22);
            this.btnConfirmarPedido.Name = "btnConfirmarPedido";
            this.btnConfirmarPedido.Size = new System.Drawing.Size(155, 35);
            this.btnConfirmarPedido.TabIndex = 0;
            this.btnConfirmarPedido.Text = "1. Confirmar Pedido";
            this.btnConfirmarPedido.UseVisualStyleBackColor = false;
            this.btnConfirmarPedido.Click += new System.EventHandler(this.btnConfirmarPedido_Click);
            // 
            // lblChef
            // 
            this.lblChef.AutoSize = true;
            this.lblChef.Location = new System.Drawing.Point(190, 14);
            this.lblChef.Name = "lblChef";
            this.lblChef.Size = new System.Drawing.Size(96, 17);
            this.lblChef.TabIndex = 1;
            this.lblChef.Text = "2. Asignar Chef:";
            // 
            // cboChef
            // 
            this.cboChef.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboChef.FormattingEnabled = true;
            this.cboChef.Location = new System.Drawing.Point(190, 34);
            this.cboChef.Name = "cboChef";
            this.cboChef.Size = new System.Drawing.Size(220, 24);
            this.cboChef.TabIndex = 2;
            // 
            // btnIniciarPreparacion
            // 
            this.btnIniciarPreparacion.BackColor = System.Drawing.Color.SeaGreen;
            this.btnIniciarPreparacion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnIniciarPreparacion.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnIniciarPreparacion.ForeColor = System.Drawing.Color.White;
            this.btnIniciarPreparacion.Location = new System.Drawing.Point(430, 22);
            this.btnIniciarPreparacion.Name = "btnIniciarPreparacion";
            this.btnIniciarPreparacion.Size = new System.Drawing.Size(205, 35);
            this.btnIniciarPreparacion.TabIndex = 3;
            this.btnIniciarPreparacion.Text = "3. Iniciar Preparación";
            this.btnIniciarPreparacion.UseVisualStyleBackColor = false;
            this.btnIniciarPreparacion.Click += new System.EventHandler(this.btnIniciarPreparacion_Click);
            // 
            // lblHistorial
            // 
            this.lblHistorial.AutoSize = true;
            this.lblHistorial.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblHistorial.Location = new System.Drawing.Point(8, 430);
            this.lblHistorial.Name = "lblHistorial";
            this.lblHistorial.Size = new System.Drawing.Size(242, 16);
            this.lblHistorial.TabIndex = 1;
            this.lblHistorial.Text = "Órdenes de Preparación Registradas:";
            // 
            // lblPrepSel
            // 
            this.lblPrepSel.AutoSize = true;
            this.lblPrepSel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblPrepSel.ForeColor = System.Drawing.Color.DarkSlateBlue;
            this.lblPrepSel.Location = new System.Drawing.Point(275, 430);
            this.lblPrepSel.Name = "lblPrepSel";
            this.lblPrepSel.Size = new System.Drawing.Size(145, 15);
            this.lblPrepSel.TabIndex = 3;
            this.lblPrepSel.Text = "Preparación: Ninguna";
            // 
            // cboEstadoPrep
            // 
            this.cboEstadoPrep.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboEstadoPrep.FormattingEnabled = true;
            this.cboEstadoPrep.Location = new System.Drawing.Point(465, 426);
            this.cboEstadoPrep.Name = "cboEstadoPrep";
            this.cboEstadoPrep.Size = new System.Drawing.Size(160, 24);
            this.cboEstadoPrep.TabIndex = 4;
            // 
            // btnActualizarEstadoPrep
            // 
            this.btnActualizarEstadoPrep.BackColor = System.Drawing.Color.SeaGreen;
            this.btnActualizarEstadoPrep.Enabled = false;
            this.btnActualizarEstadoPrep.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnActualizarEstadoPrep.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnActualizarEstadoPrep.ForeColor = System.Drawing.Color.White;
            this.btnActualizarEstadoPrep.Location = new System.Drawing.Point(635, 424);
            this.btnActualizarEstadoPrep.Name = "btnActualizarEstadoPrep";
            this.btnActualizarEstadoPrep.Size = new System.Drawing.Size(155, 28);
            this.btnActualizarEstadoPrep.TabIndex = 5;
            this.btnActualizarEstadoPrep.Text = "Actualizar Estado";
            this.btnActualizarEstadoPrep.UseVisualStyleBackColor = false;
            this.btnActualizarEstadoPrep.Click += new System.EventHandler(this.btnActualizarEstadoPrep_Click);
            // 
            // dgvHistorialPreparacion
            // 
            this.dgvHistorialPreparacion.AllowUserToAddRows = false;
            this.dgvHistorialPreparacion.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvHistorialPreparacion.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvHistorialPreparacion.Location = new System.Drawing.Point(8, 456);
            this.dgvHistorialPreparacion.Name = "dgvHistorialPreparacion";
            this.dgvHistorialPreparacion.ReadOnly = true;
            this.dgvHistorialPreparacion.RowHeadersVisible = false;
            this.dgvHistorialPreparacion.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvHistorialPreparacion.Size = new System.Drawing.Size(1024, 118);
            this.dgvHistorialPreparacion.TabIndex = 2;
            this.dgvHistorialPreparacion.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvHistorialPreparacion_CellClick);
            // 
            // tabPrePreparaciones
            // 
            this.tabPrePreparaciones.BackColor = System.Drawing.Color.WhiteSmoke;
            this.tabPrePreparaciones.Controls.Add(this.dgvPrePreparaciones);
            this.tabPrePreparaciones.Controls.Add(this.grpPrePrep);
            this.tabPrePreparaciones.Location = new System.Drawing.Point(4, 25);
            this.tabPrePreparaciones.Name = "tabPrePreparaciones";
            this.tabPrePreparaciones.Padding = new System.Windows.Forms.Padding(3);
            this.tabPrePreparaciones.Size = new System.Drawing.Size(1040, 581);
            this.tabPrePreparaciones.TabIndex = 1;
            this.tabPrePreparaciones.Text = "2. Pre-Preparaciones (Complementos)";
            // 
            // grpPrePrep
            // 
            this.grpPrePrep.BackColor = System.Drawing.Color.White;
            this.grpPrePrep.Controls.Add(this.btnRegistrarPrePrep);
            this.grpPrePrep.Controls.Add(this.txtObsPre);
            this.grpPrePrep.Controls.Add(this.lblObsPre);
            this.grpPrePrep.Controls.Add(this.numCantidadPre);
            this.grpPrePrep.Controls.Add(this.lblCantPre);
            this.grpPrePrep.Controls.Add(this.cboInsumoPre);
            this.grpPrePrep.Controls.Add(this.lblInsumoPre);
            this.grpPrePrep.Location = new System.Drawing.Point(12, 12);
            this.grpPrePrep.Name = "grpPrePrep";
            this.grpPrePrep.Size = new System.Drawing.Size(1015, 105);
            this.grpPrePrep.TabIndex = 0;
            this.grpPrePrep.TabStop = false;
            this.grpPrePrep.Text = "Registrar Pre-Preparación de Complemento / Guarnición Base";
            // 
            // lblInsumoPre
            // 
            this.lblInsumoPre.AutoSize = true;
            this.lblInsumoPre.Location = new System.Drawing.Point(18, 30);
            this.lblInsumoPre.Name = "lblInsumoPre";
            this.lblInsumoPre.Size = new System.Drawing.Size(141, 17);
            this.lblInsumoPre.TabIndex = 0;
            this.lblInsumoPre.Text = "Insumo / Complemento:";
            // 
            // cboInsumoPre
            // 
            this.cboInsumoPre.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboInsumoPre.FormattingEnabled = true;
            this.cboInsumoPre.Location = new System.Drawing.Point(18, 52);
            this.cboInsumoPre.Name = "cboInsumoPre";
            this.cboInsumoPre.Size = new System.Drawing.Size(250, 24);
            this.cboInsumoPre.TabIndex = 1;
            // 
            // lblCantPre
            // 
            this.lblCantPre.AutoSize = true;
            this.lblCantPre.Location = new System.Drawing.Point(285, 30);
            this.lblCantPre.Name = "lblCantPre";
            this.lblCantPre.Size = new System.Drawing.Size(65, 17);
            this.lblCantPre.TabIndex = 2;
            this.lblCantPre.Text = "Cantidad:";
            // 
            // numCantidadPre
            // 
            this.numCantidadPre.DecimalPlaces = 2;
            this.numCantidadPre.Location = new System.Drawing.Point(285, 53);
            this.numCantidadPre.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            this.numCantidadPre.Name = "numCantidadPre";
            this.numCantidadPre.Size = new System.Drawing.Size(110, 24);
            this.numCantidadPre.TabIndex = 3;
            // 
            // lblObsPre
            // 
            this.lblObsPre.AutoSize = true;
            this.lblObsPre.Location = new System.Drawing.Point(415, 30);
            this.lblObsPre.Name = "lblObsPre";
            this.lblObsPre.Size = new System.Drawing.Size(185, 17);
            this.lblObsPre.TabIndex = 4;
            this.lblObsPre.Text = "Observación (Corte / Cocción):";
            // 
            // txtObsPre
            // 
            this.txtObsPre.Location = new System.Drawing.Point(415, 53);
            this.txtObsPre.Name = "txtObsPre";
            this.txtObsPre.Size = new System.Drawing.Size(370, 24);
            this.txtObsPre.TabIndex = 5;
            // 
            // btnRegistrarPrePrep
            // 
            this.btnRegistrarPrePrep.BackColor = System.Drawing.Color.DarkOrange;
            this.btnRegistrarPrePrep.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegistrarPrePrep.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnRegistrarPrePrep.ForeColor = System.Drawing.Color.White;
            this.btnRegistrarPrePrep.Location = new System.Drawing.Point(805, 48);
            this.btnRegistrarPrePrep.Name = "btnRegistrarPrePrep";
            this.btnRegistrarPrePrep.Size = new System.Drawing.Size(190, 32);
            this.btnRegistrarPrePrep.TabIndex = 6;
            this.btnRegistrarPrePrep.Text = "Registrar Pre-Preparación";
            this.btnRegistrarPrePrep.UseVisualStyleBackColor = false;
            this.btnRegistrarPrePrep.Click += new System.EventHandler(this.btnRegistrarPrePrep_Click);
            // 
            // dgvPrePreparaciones
            // 
            this.dgvPrePreparaciones.AllowUserToAddRows = false;
            this.dgvPrePreparaciones.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPrePreparaciones.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPrePreparaciones.Location = new System.Drawing.Point(12, 132);
            this.dgvPrePreparaciones.Name = "dgvPrePreparaciones";
            this.dgvPrePreparaciones.ReadOnly = true;
            this.dgvPrePreparaciones.RowHeadersVisible = false;
            this.dgvPrePreparaciones.Size = new System.Drawing.Size(1015, 435);
            this.dgvPrePreparaciones.TabIndex = 1;
            // 
            // frmPreparacion
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1080, 672);
            this.Controls.Add(this.tabControlCocina);
            this.Controls.Add(this.cboUsuario);
            this.Controls.Add(this.lblUsuarioTop);
            this.Controls.Add(this.lblHeaderTitulo);
            this.Name = "frmPreparacion";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "La Estampida - Gestión de Cocina (CORE Preparación)";
            this.Load += new System.EventHandler(this.frmPreparacion_Load);
            this.tabControlCocina.ResumeLayout(false);
            this.tabPreparacionPedidos.ResumeLayout(false);
            this.tabPreparacionPedidos.PerformLayout();
            this.splitPrincipal.Panel1.ResumeLayout(false);
            this.splitPrincipal.Panel1.PerformLayout();
            this.splitPrincipal.Panel2.ResumeLayout(false);
            this.splitPrincipal.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitPrincipal)).EndInit();
            this.splitPrincipal.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPedidosPendientes)).EndInit();
            this.grpAccionesChef.ResumeLayout(false);
            this.grpAccionesChef.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInsumosReceta)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetallePlatos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHistorialPreparacion)).EndInit();
            this.tabPrePreparaciones.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPrePreparaciones)).EndInit();
            this.grpPrePrep.ResumeLayout(false);
            this.grpPrePrep.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numCantidadPre)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblHeaderTitulo;
        private System.Windows.Forms.Label lblUsuarioTop;
        private System.Windows.Forms.ComboBox cboUsuario;
        private System.Windows.Forms.TabControl tabControlCocina;
        private System.Windows.Forms.TabPage tabPreparacionPedidos;
        private System.Windows.Forms.SplitContainer splitPrincipal;
        private System.Windows.Forms.Label lblSubIzq;
        private System.Windows.Forms.DataGridView dgvPedidosPendientes;
        private System.Windows.Forms.Label lblPedidoActual;
        private System.Windows.Forms.Label lblPlatosTitulo;
        private System.Windows.Forms.DataGridView dgvDetallePlatos;
        private System.Windows.Forms.Label lblInsumosTitulo;
        private System.Windows.Forms.DataGridView dgvInsumosReceta;
        private System.Windows.Forms.GroupBox grpAccionesChef;
        private System.Windows.Forms.Button btnConfirmarPedido;
        private System.Windows.Forms.Label lblChef;
        private System.Windows.Forms.ComboBox cboChef;
        private System.Windows.Forms.Button btnIniciarPreparacion;
        private System.Windows.Forms.Label lblHistorial;
        private System.Windows.Forms.Label lblPrepSel;
        private System.Windows.Forms.ComboBox cboEstadoPrep;
        private System.Windows.Forms.Button btnActualizarEstadoPrep;
        private System.Windows.Forms.DataGridView dgvHistorialPreparacion;
        private System.Windows.Forms.TabPage tabPrePreparaciones;
        private System.Windows.Forms.GroupBox grpPrePrep;
        private System.Windows.Forms.Label lblInsumoPre;
        private System.Windows.Forms.ComboBox cboInsumoPre;
        private System.Windows.Forms.Label lblCantPre;
        private System.Windows.Forms.NumericUpDown numCantidadPre;
        private System.Windows.Forms.Label lblObsPre;
        private System.Windows.Forms.TextBox txtObsPre;
        private System.Windows.Forms.Button btnRegistrarPrePrep;
        private System.Windows.Forms.DataGridView dgvPrePreparaciones;
    }
}