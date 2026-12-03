namespace Estampida_Proyecto_____Final___Grupo4
{
    partial class ReservaMesa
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
            this.pnlPrincipal = new System.Windows.Forms.Panel();
            this.btnNuevaReserva = new System.Windows.Forms.Button();
            this.lblTituloPrincipal = new System.Windows.Forms.Label();
            this.spcMesasDia = new System.Windows.Forms.SplitContainer();
            this.flpMapaMesas = new System.Windows.Forms.FlowLayoutPanel();
            this.lblDetalleMesaTitulo = new System.Windows.Forms.Label();
            this.lblInfoMesa = new System.Windows.Forms.Label();
            this.dgvReservasMesaDia = new System.Windows.Forms.DataGridView();
            this.pnlCliente = new System.Windows.Forms.Panel();
            this.lblTituloCliente = new System.Windows.Forms.Label();
            this.lblDni = new System.Windows.Forms.Label();
            this.txtDni = new System.Windows.Forms.TextBox();
            this.btnBuscarCliente = new System.Windows.Forms.Button();
            this.btnAbrirMantenedorCliente = new System.Windows.Forms.Button();
            this.grpDatosCliente = new System.Windows.Forms.GroupBox();
            this.txtCorreoCliente = new System.Windows.Forms.TextBox();
            this.lblCorreoCliente = new System.Windows.Forms.Label();
            this.txtTelefonoCliente = new System.Windows.Forms.TextBox();
            this.lblTelefonoCliente = new System.Windows.Forms.Label();
            this.txtNombreCliente = new System.Windows.Forms.TextBox();
            this.lblNombreCliente = new System.Windows.Forms.Label();
            this.btnAtrasCliente = new System.Windows.Forms.Button();
            this.btnSiguienteCliente = new System.Windows.Forms.Button();
            this.pnlReservaFusion = new System.Windows.Forms.Panel();
            this.lblTituloReserva = new System.Windows.Forms.Label();
            this.lblFecha = new System.Windows.Forms.Label();
            this.dtpFecha = new System.Windows.Forms.DateTimePicker();
            this.lblHora = new System.Windows.Forms.Label();
            this.cmbHora = new System.Windows.Forms.ComboBox();
            this.lblComensales = new System.Windows.Forms.Label();
            this.nudComensales = new System.Windows.Forms.NumericUpDown();
            this.btnVerDisponibles = new System.Windows.Forms.Button();
            this.flpMesasDisponibles = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlPieFusion = new System.Windows.Forms.Panel();
            this.lblCapacidadSuma = new System.Windows.Forms.Label();
            this.lblFusionDetalle = new System.Windows.Forms.Label();
            this.btnRegistrarReserva = new System.Windows.Forms.Button();
            this.btnAtrasReserva = new System.Windows.Forms.Button();
            this.pnlPrincipal.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.spcMesasDia)).BeginInit();
            this.spcMesasDia.Panel1.SuspendLayout();
            this.spcMesasDia.Panel2.SuspendLayout();
            this.spcMesasDia.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReservasMesaDia)).BeginInit();
            this.pnlCliente.SuspendLayout();
            this.grpDatosCliente.SuspendLayout();
            this.pnlReservaFusion.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudComensales)).BeginInit();
            this.pnlPieFusion.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlPrincipal
            // 
            this.pnlPrincipal.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlPrincipal.BackColor = System.Drawing.Color.FromArgb(248, 249, 250);
            this.pnlPrincipal.Controls.Add(this.spcMesasDia);
            this.pnlPrincipal.Controls.Add(this.btnNuevaReserva);
            this.pnlPrincipal.Controls.Add(this.lblTituloPrincipal);
            this.pnlPrincipal.Location = new System.Drawing.Point(14, 14);
            this.pnlPrincipal.Name = "pnlPrincipal";
            this.pnlPrincipal.Size = new System.Drawing.Size(872, 532);
            this.pnlPrincipal.TabIndex = 0;
            // 
            // lblTituloPrincipal
            // 
            this.lblTituloPrincipal.AutoSize = true;
            this.lblTituloPrincipal.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTituloPrincipal.ForeColor = System.Drawing.Color.FromArgb(33, 37, 41);
            this.lblTituloPrincipal.Location = new System.Drawing.Point(8, 12);
            this.lblTituloPrincipal.Name = "lblTituloPrincipal";
            this.lblTituloPrincipal.Size = new System.Drawing.Size(222, 23);
            this.lblTituloPrincipal.TabIndex = 0;
            this.lblTituloPrincipal.Text = "Reservas del Día (Hoy)";
            // 
            // btnNuevaReserva
            // 
            this.btnNuevaReserva.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnNuevaReserva.BackColor = System.Drawing.Color.FromArgb(22, 101, 52);
            this.btnNuevaReserva.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNuevaReserva.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnNuevaReserva.ForeColor = System.Drawing.Color.White;
            this.btnNuevaReserva.Location = new System.Drawing.Point(684, 8);
            this.btnNuevaReserva.Name = "btnNuevaReserva";
            this.btnNuevaReserva.Size = new System.Drawing.Size(180, 38);
            this.btnNuevaReserva.TabIndex = 1;
            this.btnNuevaReserva.Text = "+ Nueva Reserva";
            this.btnNuevaReserva.UseVisualStyleBackColor = false;
            // 
            // spcMesasDia
            // 
            this.spcMesasDia.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.spcMesasDia.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.spcMesasDia.Location = new System.Drawing.Point(8, 54);
            this.spcMesasDia.Name = "spcMesasDia";
            // 
            // spcMesasDia.Panel1
            // 
            this.spcMesasDia.Panel1.BackColor = System.Drawing.Color.White;
            this.spcMesasDia.Panel1.Controls.Add(this.flpMapaMesas);
            // 
            // spcMesasDia.Panel2
            // 
            this.spcMesasDia.Panel2.BackColor = System.Drawing.Color.White;
            this.spcMesasDia.Panel2.Controls.Add(this.dgvReservasMesaDia);
            this.spcMesasDia.Panel2.Controls.Add(this.lblInfoMesa);
            this.spcMesasDia.Panel2.Controls.Add(this.lblDetalleMesaTitulo);
            this.spcMesasDia.Size = new System.Drawing.Size(856, 470);
            this.spcMesasDia.SplitterDistance = 475;
            this.spcMesasDia.TabIndex = 2;
            // 
            // flpMapaMesas
            // 
            this.flpMapaMesas.AutoScroll = true;
            this.flpMapaMesas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpMapaMesas.Location = new System.Drawing.Point(0, 0);
            this.flpMapaMesas.Name = "flpMapaMesas";
            this.flpMapaMesas.Padding = new System.Windows.Forms.Padding(10);
            this.flpMapaMesas.Size = new System.Drawing.Size(473, 468);
            this.flpMapaMesas.TabIndex = 0;
            // 
            // lblDetalleMesaTitulo
            // 
            this.lblDetalleMesaTitulo.AutoSize = true;
            this.lblDetalleMesaTitulo.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblDetalleMesaTitulo.Location = new System.Drawing.Point(12, 12);
            this.lblDetalleMesaTitulo.Name = "lblDetalleMesaTitulo";
            this.lblDetalleMesaTitulo.Size = new System.Drawing.Size(171, 20);
            this.lblDetalleMesaTitulo.TabIndex = 0;
            this.lblDetalleMesaTitulo.Text = "Detalle de la Mesa";
            // 
            // lblInfoMesa
            // 
            this.lblInfoMesa.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblInfoMesa.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblInfoMesa.Location = new System.Drawing.Point(12, 38);
            this.lblInfoMesa.Name = "lblInfoMesa";
            this.lblInfoMesa.Size = new System.Drawing.Size(350, 72);
            this.lblInfoMesa.TabIndex = 1;
            this.lblInfoMesa.Text = "Seleccione una mesa para ver su estado y reservas de hoy.";
            // 
            // dgvReservasMesaDia
            // 
            this.dgvReservasMesaDia.AllowUserToAddRows = false;
            this.dgvReservasMesaDia.AllowUserToDeleteRows = false;
            this.dgvReservasMesaDia.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvReservasMesaDia.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvReservasMesaDia.BackgroundColor = System.Drawing.Color.FromArgb(248, 249, 250);
            this.dgvReservasMesaDia.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvReservasMesaDia.Location = new System.Drawing.Point(12, 118);
            this.dgvReservasMesaDia.MultiSelect = false;
            this.dgvReservasMesaDia.Name = "dgvReservasMesaDia";
            this.dgvReservasMesaDia.ReadOnly = true;
            this.dgvReservasMesaDia.RowHeadersVisible = false;
            this.dgvReservasMesaDia.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvReservasMesaDia.Size = new System.Drawing.Size(350, 338);
            this.dgvReservasMesaDia.TabIndex = 2;
            // 
            // pnlCliente
            // 
            this.pnlCliente.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlCliente.BackColor = System.Drawing.Color.FromArgb(248, 249, 250);
            this.pnlCliente.Controls.Add(this.btnSiguienteCliente);
            this.pnlCliente.Controls.Add(this.btnAtrasCliente);
            this.pnlCliente.Controls.Add(this.grpDatosCliente);
            this.pnlCliente.Controls.Add(this.btnAbrirMantenedorCliente);
            this.pnlCliente.Controls.Add(this.btnBuscarCliente);
            this.pnlCliente.Controls.Add(this.txtDni);
            this.pnlCliente.Controls.Add(this.lblDni);
            this.pnlCliente.Controls.Add(this.lblTituloCliente);
            this.pnlCliente.Location = new System.Drawing.Point(14, 14);
            this.pnlCliente.Name = "pnlCliente";
            this.pnlCliente.Size = new System.Drawing.Size(872, 532);
            this.pnlCliente.TabIndex = 1;
            this.pnlCliente.Visible = false;
            // 
            // lblTituloCliente
            // 
            this.lblTituloCliente.AutoSize = true;
            this.lblTituloCliente.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTituloCliente.Location = new System.Drawing.Point(12, 14);
            this.lblTituloCliente.Name = "lblTituloCliente";
            this.lblTituloCliente.Size = new System.Drawing.Size(173, 23);
            this.lblTituloCliente.TabIndex = 0;
            this.lblTituloCliente.Text = "Paso 1: Datos del Cliente";
            // 
            // lblDni
            // 
            this.lblDni.AutoSize = true;
            this.lblDni.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblDni.Location = new System.Drawing.Point(14, 58);
            this.lblDni.Name = "lblDni";
            this.lblDni.Size = new System.Drawing.Size(50, 17);
            this.lblDni.TabIndex = 1;
            this.lblDni.Text = "DNI * :";
            // 
            // txtDni
            // 
            this.txtDni.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtDni.Location = new System.Drawing.Point(72, 55);
            this.txtDni.MaxLength = 15;
            this.txtDni.Name = "txtDni";
            this.txtDni.Size = new System.Drawing.Size(160, 24);
            this.txtDni.TabIndex = 2;
            // 
            // btnBuscarCliente
            // 
            this.btnBuscarCliente.BackColor = System.Drawing.Color.White;
            this.btnBuscarCliente.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBuscarCliente.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnBuscarCliente.Location = new System.Drawing.Point(242, 54);
            this.btnBuscarCliente.Name = "btnBuscarCliente";
            this.btnBuscarCliente.Size = new System.Drawing.Size(105, 26);
            this.btnBuscarCliente.TabIndex = 3;
            this.btnBuscarCliente.Text = "Buscar";
            this.btnBuscarCliente.UseVisualStyleBackColor = false;
            // 
            // btnAbrirMantenedorCliente
            // 
            this.btnAbrirMantenedorCliente.BackColor = System.Drawing.Color.White;
            this.btnAbrirMantenedorCliente.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAbrirMantenedorCliente.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAbrirMantenedorCliente.Location = new System.Drawing.Point(360, 54);
            this.btnAbrirMantenedorCliente.Name = "btnAbrirMantenedorCliente";
            this.btnAbrirMantenedorCliente.Size = new System.Drawing.Size(185, 26);
            this.btnAbrirMantenedorCliente.TabIndex = 4;
            this.btnAbrirMantenedorCliente.Text = "Mantenedor de Cliente";
            this.btnAbrirMantenedorCliente.UseVisualStyleBackColor = false;
            // 
            // grpDatosCliente
            // 
            this.grpDatosCliente.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpDatosCliente.BackColor = System.Drawing.Color.White;
            this.grpDatosCliente.Controls.Add(this.txtCorreoCliente);
            this.grpDatosCliente.Controls.Add(this.lblCorreoCliente);
            this.grpDatosCliente.Controls.Add(this.txtTelefonoCliente);
            this.grpDatosCliente.Controls.Add(this.lblTelefonoCliente);
            this.grpDatosCliente.Controls.Add(this.txtNombreCliente);
            this.grpDatosCliente.Controls.Add(this.lblNombreCliente);
            this.grpDatosCliente.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpDatosCliente.Location = new System.Drawing.Point(14, 98);
            this.grpDatosCliente.Name = "grpDatosCliente";
            this.grpDatosCliente.Size = new System.Drawing.Size(844, 155);
            this.grpDatosCliente.TabIndex = 5;
            this.grpDatosCliente.TabStop = false;
            this.grpDatosCliente.Text = "Información del cliente (solo consulta)";
            // 
            // lblNombreCliente
            // 
            this.lblNombreCliente.AutoSize = true;
            this.lblNombreCliente.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNombreCliente.Location = new System.Drawing.Point(18, 34);
            this.lblNombreCliente.Name = "lblNombreCliente";
            this.lblNombreCliente.Size = new System.Drawing.Size(114, 15);
            this.lblNombreCliente.TabIndex = 0;
            this.lblNombreCliente.Text = "Nombres completos:";
            // 
            // txtNombreCliente
            // 
            this.txtNombreCliente.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtNombreCliente.BackColor = System.Drawing.Color.FromArgb(248, 249, 250);
            this.txtNombreCliente.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtNombreCliente.Location = new System.Drawing.Point(150, 31);
            this.txtNombreCliente.Name = "txtNombreCliente";
            this.txtNombreCliente.ReadOnly = true;
            this.txtNombreCliente.Size = new System.Drawing.Size(670, 23);
            this.txtNombreCliente.TabIndex = 1;
            // 
            // lblTelefonoCliente
            // 
            this.lblTelefonoCliente.AutoSize = true;
            this.lblTelefonoCliente.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblTelefonoCliente.Location = new System.Drawing.Point(18, 72);
            this.lblTelefonoCliente.Name = "lblTelefonoCliente";
            this.lblTelefonoCliente.Size = new System.Drawing.Size(61, 15);
            this.lblTelefonoCliente.TabIndex = 2;
            this.lblTelefonoCliente.Text = "Teléfono:";
            // 
            // txtTelefonoCliente
            // 
            this.txtTelefonoCliente.BackColor = System.Drawing.Color.FromArgb(248, 249, 250);
            this.txtTelefonoCliente.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtTelefonoCliente.Location = new System.Drawing.Point(150, 69);
            this.txtTelefonoCliente.Name = "txtTelefonoCliente";
            this.txtTelefonoCliente.ReadOnly = true;
            this.txtTelefonoCliente.Size = new System.Drawing.Size(220, 23);
            this.txtTelefonoCliente.TabIndex = 3;
            // 
            // lblCorreoCliente
            // 
            this.lblCorreoCliente.AutoSize = true;
            this.lblCorreoCliente.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCorreoCliente.Location = new System.Drawing.Point(18, 110);
            this.lblCorreoCliente.Name = "lblCorreoCliente";
            this.lblCorreoCliente.Size = new System.Drawing.Size(51, 15);
            this.lblCorreoCliente.TabIndex = 4;
            this.lblCorreoCliente.Text = "Correo:";
            // 
            // txtCorreoCliente
            // 
            this.txtCorreoCliente.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtCorreoCliente.BackColor = System.Drawing.Color.FromArgb(248, 249, 250);
            this.txtCorreoCliente.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtCorreoCliente.Location = new System.Drawing.Point(150, 107);
            this.txtCorreoCliente.Name = "txtCorreoCliente";
            this.txtCorreoCliente.ReadOnly = true;
            this.txtCorreoCliente.Size = new System.Drawing.Size(420, 23);
            this.txtCorreoCliente.TabIndex = 5;
            // 
            // btnAtrasCliente
            // 
            this.btnAtrasCliente.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnAtrasCliente.BackColor = System.Drawing.Color.White;
            this.btnAtrasCliente.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAtrasCliente.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnAtrasCliente.Location = new System.Drawing.Point(14, 482);
            this.btnAtrasCliente.Name = "btnAtrasCliente";
            this.btnAtrasCliente.Size = new System.Drawing.Size(130, 36);
            this.btnAtrasCliente.TabIndex = 6;
            this.btnAtrasCliente.Text = "← Atrás";
            this.btnAtrasCliente.UseVisualStyleBackColor = false;
            // 
            // btnSiguienteCliente
            // 
            this.btnSiguienteCliente.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSiguienteCliente.BackColor = System.Drawing.Color.FromArgb(22, 101, 52);
            this.btnSiguienteCliente.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSiguienteCliente.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSiguienteCliente.ForeColor = System.Drawing.Color.White;
            this.btnSiguienteCliente.Location = new System.Drawing.Point(718, 482);
            this.btnSiguienteCliente.Name = "btnSiguienteCliente";
            this.btnSiguienteCliente.Size = new System.Drawing.Size(140, 36);
            this.btnSiguienteCliente.TabIndex = 7;
            this.btnSiguienteCliente.Text = "Siguiente →";
            this.btnSiguienteCliente.UseVisualStyleBackColor = false;
            // 
            // pnlReservaFusion
            // 
            this.pnlReservaFusion.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlReservaFusion.BackColor = System.Drawing.Color.FromArgb(248, 249, 250);
            this.pnlReservaFusion.Controls.Add(this.pnlPieFusion);
            this.pnlReservaFusion.Controls.Add(this.flpMesasDisponibles);
            this.pnlReservaFusion.Controls.Add(this.btnVerDisponibles);
            this.pnlReservaFusion.Controls.Add(this.nudComensales);
            this.pnlReservaFusion.Controls.Add(this.lblComensales);
            this.pnlReservaFusion.Controls.Add(this.cmbHora);
            this.pnlReservaFusion.Controls.Add(this.lblHora);
            this.pnlReservaFusion.Controls.Add(this.dtpFecha);
            this.pnlReservaFusion.Controls.Add(this.lblFecha);
            this.pnlReservaFusion.Controls.Add(this.lblTituloReserva);
            this.pnlReservaFusion.Location = new System.Drawing.Point(14, 14);
            this.pnlReservaFusion.Name = "pnlReservaFusion";
            this.pnlReservaFusion.Size = new System.Drawing.Size(872, 532);
            this.pnlReservaFusion.TabIndex = 2;
            this.pnlReservaFusion.Visible = false;
            // 
            // lblTituloReserva
            // 
            this.lblTituloReserva.AutoSize = true;
            this.lblTituloReserva.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTituloReserva.Location = new System.Drawing.Point(12, 12);
            this.lblTituloReserva.Name = "lblTituloReserva";
            this.lblTituloReserva.Size = new System.Drawing.Size(348, 23);
            this.lblTituloReserva.TabIndex = 0;
            this.lblTituloReserva.Text = "Paso 2: Fecha, Hora, Mesas y Fusión";
            // 
            // lblFecha
            // 
            this.lblFecha.AutoSize = true;
            this.lblFecha.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblFecha.Location = new System.Drawing.Point(14, 52);
            this.lblFecha.Name = "lblFecha";
            this.lblFecha.Size = new System.Drawing.Size(58, 15);
            this.lblFecha.TabIndex = 1;
            this.lblFecha.Text = "Fecha * :";
            // 
            // dtpFecha
            // 
            this.dtpFecha.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpFecha.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFecha.Location = new System.Drawing.Point(78, 49);
            this.dtpFecha.Name = "dtpFecha";
            this.dtpFecha.Size = new System.Drawing.Size(115, 23);
            this.dtpFecha.TabIndex = 2;
            // 
            // lblHora
            // 
            this.lblHora.AutoSize = true;
            this.lblHora.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblHora.Location = new System.Drawing.Point(210, 52);
            this.lblHora.Name = "lblHora";
            this.lblHora.Size = new System.Drawing.Size(54, 15);
            this.lblHora.TabIndex = 3;
            this.lblHora.Text = "Hora * :";
            // 
            // cmbHora
            // 
            this.cmbHora.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbHora.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbHora.FormattingEnabled = true;
            this.cmbHora.Location = new System.Drawing.Point(270, 49);
            this.cmbHora.Name = "cmbHora";
            this.cmbHora.Size = new System.Drawing.Size(105, 23);
            this.cmbHora.TabIndex = 4;
            // 
            // lblComensales
            // 
            this.lblComensales.AutoSize = true;
            this.lblComensales.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblComensales.Location = new System.Drawing.Point(392, 52);
            this.lblComensales.Name = "lblComensales";
            this.lblComensales.Size = new System.Drawing.Size(96, 15);
            this.lblComensales.TabIndex = 5;
            this.lblComensales.Text = "Comensales * :";
            // 
            // nudComensales
            // 
            this.nudComensales.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.nudComensales.Location = new System.Drawing.Point(494, 49);
            this.nudComensales.Maximum = new decimal(new int[] { 50, 0, 0, 0 });
            this.nudComensales.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudComensales.Name = "nudComensales";
            this.nudComensales.Size = new System.Drawing.Size(60, 23);
            this.nudComensales.TabIndex = 6;
            this.nudComensales.Value = new decimal(new int[] { 2, 0, 0, 0 });
            // 
            // btnVerDisponibles
            // 
            this.btnVerDisponibles.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnVerDisponibles.BackColor = System.Drawing.Color.White;
            this.btnVerDisponibles.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVerDisponibles.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnVerDisponibles.Location = new System.Drawing.Point(684, 47);
            this.btnVerDisponibles.Name = "btnVerDisponibles";
            this.btnVerDisponibles.Size = new System.Drawing.Size(174, 28);
            this.btnVerDisponibles.TabIndex = 7;
            this.btnVerDisponibles.Text = "Ver mesas disponibles";
            this.btnVerDisponibles.UseVisualStyleBackColor = false;
            // 
            // flpMesasDisponibles
            // 
            this.flpMesasDisponibles.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.flpMesasDisponibles.AutoScroll = true;
            this.flpMesasDisponibles.BackColor = System.Drawing.Color.White;
            this.flpMesasDisponibles.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.flpMesasDisponibles.Location = new System.Drawing.Point(14, 84);
            this.flpMesasDisponibles.Name = "flpMesasDisponibles";
            this.flpMesasDisponibles.Padding = new System.Windows.Forms.Padding(8);
            this.flpMesasDisponibles.Size = new System.Drawing.Size(844, 370);
            this.flpMesasDisponibles.TabIndex = 8;
            // 
            // pnlPieFusion
            // 
            this.pnlPieFusion.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlPieFusion.BackColor = System.Drawing.Color.White;
            this.pnlPieFusion.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlPieFusion.Controls.Add(this.btnRegistrarReserva);
            this.pnlPieFusion.Controls.Add(this.btnAtrasReserva);
            this.pnlPieFusion.Controls.Add(this.lblFusionDetalle);
            this.pnlPieFusion.Controls.Add(this.lblCapacidadSuma);
            this.pnlPieFusion.Location = new System.Drawing.Point(14, 462);
            this.pnlPieFusion.Name = "pnlPieFusion";
            this.pnlPieFusion.Size = new System.Drawing.Size(844, 60);
            this.pnlPieFusion.TabIndex = 9;
            // 
            // lblCapacidadSuma
            // 
            this.lblCapacidadSuma.AutoSize = true;
            this.lblCapacidadSuma.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblCapacidadSuma.Location = new System.Drawing.Point(12, 10);
            this.lblCapacidadSuma.Name = "lblCapacidadSuma";
            this.lblCapacidadSuma.Size = new System.Drawing.Size(262, 17);
            this.lblCapacidadSuma.TabIndex = 0;
            this.lblCapacidadSuma.Text = "Capacidad seleccionada: 0 de 2 comensales";
            // 
            // lblFusionDetalle
            // 
            this.lblFusionDetalle.AutoSize = true;
            this.lblFusionDetalle.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblFusionDetalle.ForeColor = System.Drawing.Color.FromArgb(13, 110, 253);
            this.lblFusionDetalle.Location = new System.Drawing.Point(12, 32);
            this.lblFusionDetalle.Name = "lblFusionDetalle";
            this.lblFusionDetalle.Size = new System.Drawing.Size(192, 13);
            this.lblFusionDetalle.TabIndex = 1;
            this.lblFusionDetalle.Text = "Fusión: ninguna mesa seleccionada";
            // 
            // btnAtrasReserva
            // 
            this.btnAtrasReserva.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAtrasReserva.BackColor = System.Drawing.Color.White;
            this.btnAtrasReserva.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAtrasReserva.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAtrasReserva.Location = new System.Drawing.Point(552, 12);
            this.btnAtrasReserva.Name = "btnAtrasReserva";
            this.btnAtrasReserva.Size = new System.Drawing.Size(115, 34);
            this.btnAtrasReserva.TabIndex = 2;
            this.btnAtrasReserva.Text = "← Atrás";
            this.btnAtrasReserva.UseVisualStyleBackColor = false;
            // 
            // btnRegistrarReserva
            // 
            this.btnRegistrarReserva.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRegistrarReserva.BackColor = System.Drawing.Color.FromArgb(22, 101, 52);
            this.btnRegistrarReserva.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegistrarReserva.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnRegistrarReserva.ForeColor = System.Drawing.Color.White;
            this.btnRegistrarReserva.Location = new System.Drawing.Point(675, 12);
            this.btnRegistrarReserva.Name = "btnRegistrarReserva";
            this.btnRegistrarReserva.Size = new System.Drawing.Size(156, 34);
            this.btnRegistrarReserva.TabIndex = 3;
            this.btnRegistrarReserva.Text = "Registrar Reserva";
            this.btnRegistrarReserva.UseVisualStyleBackColor = false;
            // 
            // ReservaMesa
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(248, 249, 250);
            this.ClientSize = new System.Drawing.Size(900, 560);
            this.Controls.Add(this.pnlPrincipal);
            this.Controls.Add(this.pnlCliente);
            this.Controls.Add(this.pnlReservaFusion);
            this.MinimumSize = new System.Drawing.Size(860, 540);
            this.Name = "ReservaMesa";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Gestión de Reservas";
            this.pnlPrincipal.ResumeLayout(false);
            this.pnlPrincipal.PerformLayout();
            this.spcMesasDia.Panel1.ResumeLayout(false);
            this.spcMesasDia.Panel2.ResumeLayout(false);
            this.spcMesasDia.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.spcMesasDia)).EndInit();
            this.spcMesasDia.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvReservasMesaDia)).EndInit();
            this.pnlCliente.ResumeLayout(false);
            this.pnlCliente.PerformLayout();
            this.grpDatosCliente.ResumeLayout(false);
            this.grpDatosCliente.PerformLayout();
            this.pnlReservaFusion.ResumeLayout(false);
            this.pnlReservaFusion.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudComensales)).EndInit();
            this.pnlPieFusion.ResumeLayout(false);
            this.pnlPieFusion.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlPrincipal;
        private System.Windows.Forms.Label lblTituloPrincipal;
        private System.Windows.Forms.Button btnNuevaReserva;
        private System.Windows.Forms.SplitContainer spcMesasDia;
        private System.Windows.Forms.FlowLayoutPanel flpMapaMesas;
        private System.Windows.Forms.Label lblDetalleMesaTitulo;
        private System.Windows.Forms.Label lblInfoMesa;
        private System.Windows.Forms.DataGridView dgvReservasMesaDia;
        private System.Windows.Forms.Panel pnlCliente;
        private System.Windows.Forms.Label lblTituloCliente;
        private System.Windows.Forms.Label lblDni;
        private System.Windows.Forms.TextBox txtDni;
        private System.Windows.Forms.Button btnBuscarCliente;
        private System.Windows.Forms.Button btnAbrirMantenedorCliente;
        private System.Windows.Forms.GroupBox grpDatosCliente;
        private System.Windows.Forms.Label lblNombreCliente;
        private System.Windows.Forms.TextBox txtNombreCliente;
        private System.Windows.Forms.Label lblTelefonoCliente;
        private System.Windows.Forms.TextBox txtTelefonoCliente;
        private System.Windows.Forms.Label lblCorreoCliente;
        private System.Windows.Forms.TextBox txtCorreoCliente;
        private System.Windows.Forms.Button btnAtrasCliente;
        private System.Windows.Forms.Button btnSiguienteCliente;
        private System.Windows.Forms.Panel pnlReservaFusion;
        private System.Windows.Forms.Label lblTituloReserva;
        private System.Windows.Forms.Label lblFecha;
        private System.Windows.Forms.DateTimePicker dtpFecha;
        private System.Windows.Forms.Label lblHora;
        private System.Windows.Forms.ComboBox cmbHora;
        private System.Windows.Forms.Label lblComensales;
        private System.Windows.Forms.NumericUpDown nudComensales;
        private System.Windows.Forms.Button btnVerDisponibles;
        private System.Windows.Forms.FlowLayoutPanel flpMesasDisponibles;
        private System.Windows.Forms.Panel pnlPieFusion;
        private System.Windows.Forms.Label lblCapacidadSuma;
        private System.Windows.Forms.Label lblFusionDetalle;
        private System.Windows.Forms.Button btnAtrasReserva;
        private System.Windows.Forms.Button btnRegistrarReserva;
    }
}