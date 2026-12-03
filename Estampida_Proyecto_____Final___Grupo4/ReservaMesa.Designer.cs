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
            this.spcMesasDia = new System.Windows.Forms.SplitContainer();
            this.flpMapaMesas = new System.Windows.Forms.FlowLayoutPanel();
            this.dgvReservasMesaDia = new System.Windows.Forms.DataGridView();
            this.lblInfoMesa = new System.Windows.Forms.Label();
            this.lblDetalleMesaTitulo = new System.Windows.Forms.Label();
            this.btnVolverMenu = new System.Windows.Forms.Button();
            this.btnNuevaReserva = new System.Windows.Forms.Button();
            this.lblTituloPrincipal = new System.Windows.Forms.Label();
            this.pnlCliente = new System.Windows.Forms.Panel();
            this.btnSiguienteCliente = new System.Windows.Forms.Button();
            this.btnAtrasCliente = new System.Windows.Forms.Button();
            this.pnlDatosCliente = new System.Windows.Forms.Panel();
            this.txtTelefonoCliente = new System.Windows.Forms.TextBox();
            this.lblTelefonoCliente = new System.Windows.Forms.Label();
            this.txtDocumentoCliente = new System.Windows.Forms.TextBox();
            this.lblDocumentoCliente = new System.Windows.Forms.Label();
            this.txtNombreCliente = new System.Windows.Forms.TextBox();
            this.lblNombreCliente = new System.Windows.Forms.Label();
            this.lblAvatar = new System.Windows.Forms.Label();
            this.pnlSeparador = new System.Windows.Forms.Panel();
            this.lblEstadoCliente = new System.Windows.Forms.Label();
            this.lblTituloDatos = new System.Windows.Forms.Label();
            this.btnAbrirMantenedorCliente = new System.Windows.Forms.Button();
            this.btnBuscarCliente = new System.Windows.Forms.Button();
            this.txtDni = new System.Windows.Forms.TextBox();
            this.lblDni = new System.Windows.Forms.Label();
            this.lblTituloCliente = new System.Windows.Forms.Label();
            this.pnlReservaFusion = new System.Windows.Forms.Panel();
            this.pnlPieFusion = new System.Windows.Forms.Panel();
            this.btnRegistrarReserva = new System.Windows.Forms.Button();
            this.btnAtrasReserva = new System.Windows.Forms.Button();
            this.lblFusionDetalle = new System.Windows.Forms.Label();
            this.lblCapacidadSuma = new System.Windows.Forms.Label();
            this.flpMesasDisponibles = new System.Windows.Forms.FlowLayoutPanel();
            this.btnVerDisponibles = new System.Windows.Forms.Button();
            this.nudComensales = new System.Windows.Forms.NumericUpDown();
            this.lblComensales = new System.Windows.Forms.Label();
            this.cmbHoraFin = new System.Windows.Forms.ComboBox();
            this.lblHoraFin = new System.Windows.Forms.Label();
            this.cmbHora = new System.Windows.Forms.ComboBox();
            this.lblHora = new System.Windows.Forms.Label();
            this.dtpFecha = new System.Windows.Forms.DateTimePicker();
            this.lblFecha = new System.Windows.Forms.Label();
            this.lblTituloReserva = new System.Windows.Forms.Label();
            this.pnlPrincipal.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.spcMesasDia)).BeginInit();
            this.spcMesasDia.Panel1.SuspendLayout();
            this.spcMesasDia.Panel2.SuspendLayout();
            this.spcMesasDia.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReservasMesaDia)).BeginInit();
            this.pnlCliente.SuspendLayout();
            this.pnlDatosCliente.SuspendLayout();
            this.pnlReservaFusion.SuspendLayout();
            this.pnlPieFusion.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudComensales)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlPrincipal
            // 
            this.pnlPrincipal.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlPrincipal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(250)))));
            this.pnlPrincipal.Controls.Add(this.spcMesasDia);
            this.pnlPrincipal.Controls.Add(this.btnVolverMenu);
            this.pnlPrincipal.Controls.Add(this.btnNuevaReserva);
            this.pnlPrincipal.Controls.Add(this.lblTituloPrincipal);
            this.pnlPrincipal.Location = new System.Drawing.Point(14, 14);
            this.pnlPrincipal.Name = "pnlPrincipal";
            this.pnlPrincipal.Size = new System.Drawing.Size(872, 532);
            this.pnlPrincipal.TabIndex = 0;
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
            // dgvReservasMesaDia
            // 
            this.dgvReservasMesaDia.AllowUserToAddRows = false;
            this.dgvReservasMesaDia.AllowUserToDeleteRows = false;
            this.dgvReservasMesaDia.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvReservasMesaDia.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvReservasMesaDia.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(250)))));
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
            // lblDetalleMesaTitulo
            // 
            this.lblDetalleMesaTitulo.AutoSize = true;
            this.lblDetalleMesaTitulo.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblDetalleMesaTitulo.Location = new System.Drawing.Point(12, 12);
            this.lblDetalleMesaTitulo.Name = "lblDetalleMesaTitulo";
            this.lblDetalleMesaTitulo.Size = new System.Drawing.Size(136, 20);
            this.lblDetalleMesaTitulo.TabIndex = 0;
            this.lblDetalleMesaTitulo.Text = "Detalle de la Mesa";
            // 
            // btnVolverMenu
            // 
            this.btnVolverMenu.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnVolverMenu.BackColor = System.Drawing.Color.White;
            this.btnVolverMenu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVolverMenu.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnVolverMenu.Location = new System.Drawing.Point(488, 8);
            this.btnVolverMenu.Name = "btnVolverMenu";
            this.btnVolverMenu.Size = new System.Drawing.Size(186, 38);
            this.btnVolverMenu.TabIndex = 3;
            this.btnVolverMenu.Text = "← Menú principal";
            this.btnVolverMenu.UseVisualStyleBackColor = false;
            this.btnVolverMenu.Click += new System.EventHandler(this.btnVolverMenu_Click);
            // 
            // btnNuevaReserva
            // 
            this.btnNuevaReserva.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnNuevaReserva.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(101)))), ((int)(((byte)(52)))));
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
            // lblTituloPrincipal
            // 
            this.lblTituloPrincipal.AutoSize = true;
            this.lblTituloPrincipal.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTituloPrincipal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(37)))), ((int)(((byte)(41)))));
            this.lblTituloPrincipal.Location = new System.Drawing.Point(8, 12);
            this.lblTituloPrincipal.Name = "lblTituloPrincipal";
            this.lblTituloPrincipal.Size = new System.Drawing.Size(206, 25);
            this.lblTituloPrincipal.TabIndex = 0;
            this.lblTituloPrincipal.Text = "Reservas del Día (Hoy)";
            // 
            // pnlCliente
            // 
            this.pnlCliente.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlCliente.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(250)))));
            this.pnlCliente.Controls.Add(this.btnSiguienteCliente);
            this.pnlCliente.Controls.Add(this.btnAtrasCliente);
            this.pnlCliente.Controls.Add(this.pnlDatosCliente);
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
            // btnSiguienteCliente
            // 
            this.btnSiguienteCliente.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSiguienteCliente.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(101)))), ((int)(((byte)(52)))));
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
            // pnlDatosCliente
            // 
            this.pnlDatosCliente.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlDatosCliente.BackColor = System.Drawing.Color.White;
            this.pnlDatosCliente.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlDatosCliente.Controls.Add(this.txtTelefonoCliente);
            this.pnlDatosCliente.Controls.Add(this.lblTelefonoCliente);
            this.pnlDatosCliente.Controls.Add(this.txtDocumentoCliente);
            this.pnlDatosCliente.Controls.Add(this.lblDocumentoCliente);
            this.pnlDatosCliente.Controls.Add(this.txtNombreCliente);
            this.pnlDatosCliente.Controls.Add(this.lblNombreCliente);
            this.pnlDatosCliente.Controls.Add(this.lblAvatar);
            this.pnlDatosCliente.Controls.Add(this.pnlSeparador);
            this.pnlDatosCliente.Controls.Add(this.lblEstadoCliente);
            this.pnlDatosCliente.Controls.Add(this.lblTituloDatos);
            this.pnlDatosCliente.Location = new System.Drawing.Point(14, 98);
            this.pnlDatosCliente.Name = "pnlDatosCliente";
            this.pnlDatosCliente.Size = new System.Drawing.Size(844, 215);
            this.pnlDatosCliente.TabIndex = 5;
            // 
            // txtTelefonoCliente
            // 
            this.txtTelefonoCliente.BackColor = System.Drawing.Color.White;
            this.txtTelefonoCliente.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtTelefonoCliente.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.txtTelefonoCliente.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(37)))), ((int)(((byte)(41)))));
            this.txtTelefonoCliente.Location = new System.Drawing.Point(364, 154);
            this.txtTelefonoCliente.Name = "txtTelefonoCliente";
            this.txtTelefonoCliente.ReadOnly = true;
            this.txtTelefonoCliente.Size = new System.Drawing.Size(220, 22);
            this.txtTelefonoCliente.TabIndex = 9;
            this.txtTelefonoCliente.TabStop = false;
            // 
            // lblTelefonoCliente
            // 
            this.lblTelefonoCliente.AutoSize = true;
            this.lblTelefonoCliente.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblTelefonoCliente.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(117)))), ((int)(((byte)(125)))));
            this.lblTelefonoCliente.Location = new System.Drawing.Point(364, 136);
            this.lblTelefonoCliente.Name = "lblTelefonoCliente";
            this.lblTelefonoCliente.Size = new System.Drawing.Size(62, 13);
            this.lblTelefonoCliente.TabIndex = 8;
            this.lblTelefonoCliente.Text = "TELÉFONO";
            // 
            // txtDocumentoCliente
            // 
            this.txtDocumentoCliente.BackColor = System.Drawing.Color.White;
            this.txtDocumentoCliente.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtDocumentoCliente.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.txtDocumentoCliente.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(37)))), ((int)(((byte)(41)))));
            this.txtDocumentoCliente.Location = new System.Drawing.Point(120, 154);
            this.txtDocumentoCliente.Name = "txtDocumentoCliente";
            this.txtDocumentoCliente.ReadOnly = true;
            this.txtDocumentoCliente.Size = new System.Drawing.Size(200, 22);
            this.txtDocumentoCliente.TabIndex = 7;
            this.txtDocumentoCliente.TabStop = false;
            // 
            // lblDocumentoCliente
            // 
            this.lblDocumentoCliente.AutoSize = true;
            this.lblDocumentoCliente.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblDocumentoCliente.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(117)))), ((int)(((byte)(125)))));
            this.lblDocumentoCliente.Location = new System.Drawing.Point(120, 136);
            this.lblDocumentoCliente.Name = "lblDocumentoCliente";
            this.lblDocumentoCliente.Size = new System.Drawing.Size(78, 13);
            this.lblDocumentoCliente.TabIndex = 6;
            this.lblDocumentoCliente.Text = "DOCUMENTO";
            // 
            // txtNombreCliente
            // 
            this.txtNombreCliente.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtNombreCliente.BackColor = System.Drawing.Color.White;
            this.txtNombreCliente.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtNombreCliente.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.txtNombreCliente.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(37)))), ((int)(((byte)(41)))));
            this.txtNombreCliente.Location = new System.Drawing.Point(120, 86);
            this.txtNombreCliente.Name = "txtNombreCliente";
            this.txtNombreCliente.ReadOnly = true;
            this.txtNombreCliente.Size = new System.Drawing.Size(690, 27);
            this.txtNombreCliente.TabIndex = 5;
            this.txtNombreCliente.TabStop = false;
            // 
            // lblNombreCliente
            // 
            this.lblNombreCliente.AutoSize = true;
            this.lblNombreCliente.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblNombreCliente.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(117)))), ((int)(((byte)(125)))));
            this.lblNombreCliente.Location = new System.Drawing.Point(120, 68);
            this.lblNombreCliente.Name = "lblNombreCliente";
            this.lblNombreCliente.Size = new System.Drawing.Size(129, 13);
            this.lblNombreCliente.TabIndex = 4;
            this.lblNombreCliente.Text = "NOMBRES COMPLETOS";
            // 
            // lblAvatar
            // 
            this.lblAvatar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(101)))), ((int)(((byte)(52)))));
            this.lblAvatar.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblAvatar.ForeColor = System.Drawing.Color.White;
            this.lblAvatar.Location = new System.Drawing.Point(24, 72);
            this.lblAvatar.Name = "lblAvatar";
            this.lblAvatar.Size = new System.Drawing.Size(72, 72);
            this.lblAvatar.TabIndex = 3;
            this.lblAvatar.Text = "?";
            this.lblAvatar.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlSeparador
            // 
            this.pnlSeparador.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlSeparador.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(226)))), ((int)(((byte)(230)))));
            this.pnlSeparador.Location = new System.Drawing.Point(20, 50);
            this.pnlSeparador.Name = "pnlSeparador";
            this.pnlSeparador.Size = new System.Drawing.Size(802, 1);
            this.pnlSeparador.TabIndex = 2;
            // 
            // lblEstadoCliente
            // 
            this.lblEstadoCliente.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblEstadoCliente.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(236)))), ((int)(((byte)(239)))));
            this.lblEstadoCliente.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblEstadoCliente.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(73)))), ((int)(((byte)(80)))), ((int)(((byte)(87)))));
            this.lblEstadoCliente.Location = new System.Drawing.Point(674, 12);
            this.lblEstadoCliente.Name = "lblEstadoCliente";
            this.lblEstadoCliente.Size = new System.Drawing.Size(150, 26);
            this.lblEstadoCliente.TabIndex = 1;
            this.lblEstadoCliente.Text = "SIN CONSULTAR";
            this.lblEstadoCliente.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTituloDatos
            // 
            this.lblTituloDatos.AutoSize = true;
            this.lblTituloDatos.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTituloDatos.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(101)))), ((int)(((byte)(52)))));
            this.lblTituloDatos.Location = new System.Drawing.Point(20, 14);
            this.lblTituloDatos.Name = "lblTituloDatos";
            this.lblTituloDatos.Size = new System.Drawing.Size(170, 20);
            this.lblTituloDatos.TabIndex = 0;
            this.lblTituloDatos.Text = "Información del cliente";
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
            // txtDni
            // 
            this.txtDni.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtDni.Location = new System.Drawing.Point(72, 55);
            this.txtDni.MaxLength = 15;
            this.txtDni.Name = "txtDni";
            this.txtDni.Size = new System.Drawing.Size(160, 24);
            this.txtDni.TabIndex = 2;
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
            // lblTituloCliente
            // 
            this.lblTituloCliente.AutoSize = true;
            this.lblTituloCliente.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTituloCliente.Location = new System.Drawing.Point(12, 14);
            this.lblTituloCliente.Name = "lblTituloCliente";
            this.lblTituloCliente.Size = new System.Drawing.Size(221, 25);
            this.lblTituloCliente.TabIndex = 0;
            this.lblTituloCliente.Text = "Paso 1: Datos del Cliente";
            // 
            // pnlReservaFusion
            // 
            this.pnlReservaFusion.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlReservaFusion.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(250)))));
            this.pnlReservaFusion.Controls.Add(this.pnlPieFusion);
            this.pnlReservaFusion.Controls.Add(this.flpMesasDisponibles);
            this.pnlReservaFusion.Controls.Add(this.btnVerDisponibles);
            this.pnlReservaFusion.Controls.Add(this.nudComensales);
            this.pnlReservaFusion.Controls.Add(this.lblComensales);
            this.pnlReservaFusion.Controls.Add(this.cmbHoraFin);
            this.pnlReservaFusion.Controls.Add(this.lblHoraFin);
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
            // btnRegistrarReserva
            // 
            this.btnRegistrarReserva.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRegistrarReserva.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(101)))), ((int)(((byte)(52)))));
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
            // lblFusionDetalle
            // 
            this.lblFusionDetalle.AutoSize = true;
            this.lblFusionDetalle.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblFusionDetalle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(110)))), ((int)(((byte)(253)))));
            this.lblFusionDetalle.Location = new System.Drawing.Point(12, 32);
            this.lblFusionDetalle.Name = "lblFusionDetalle";
            this.lblFusionDetalle.Size = new System.Drawing.Size(197, 15);
            this.lblFusionDetalle.TabIndex = 1;
            this.lblFusionDetalle.Text = "Fusión: ninguna mesa seleccionada";
            // 
            // lblCapacidadSuma
            // 
            this.lblCapacidadSuma.AutoSize = true;
            this.lblCapacidadSuma.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblCapacidadSuma.Location = new System.Drawing.Point(12, 10);
            this.lblCapacidadSuma.Name = "lblCapacidadSuma";
            this.lblCapacidadSuma.Size = new System.Drawing.Size(273, 17);
            this.lblCapacidadSuma.TabIndex = 0;
            this.lblCapacidadSuma.Text = "Capacidad seleccionada: 0 de 2 comensales";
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
            // nudComensales
            // 
            this.nudComensales.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.nudComensales.Location = new System.Drawing.Point(596, 49);
            this.nudComensales.Maximum = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.nudComensales.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudComensales.Name = "nudComensales";
            this.nudComensales.Size = new System.Drawing.Size(60, 23);
            this.nudComensales.TabIndex = 6;
            this.nudComensales.Value = new decimal(new int[] {
            2,
            0,
            0,
            0});
            // 
            // lblComensales
            // 
            this.lblComensales.AutoSize = true;
            this.lblComensales.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblComensales.Location = new System.Drawing.Point(494, 52);
            this.lblComensales.Name = "lblComensales";
            this.lblComensales.Size = new System.Drawing.Size(86, 15);
            this.lblComensales.TabIndex = 5;
            this.lblComensales.Text = "Comensales * :";
            // 
            // cmbHoraFin
            // 
            this.cmbHoraFin.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbHoraFin.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbHoraFin.FormattingEnabled = true;
            this.cmbHoraFin.Location = new System.Drawing.Point(398, 49);
            this.cmbHoraFin.Name = "cmbHoraFin";
            this.cmbHoraFin.Size = new System.Drawing.Size(80, 23);
            this.cmbHoraFin.TabIndex = 11;
            // 
            // lblHoraFin
            // 
            this.lblHoraFin.AutoSize = true;
            this.lblHoraFin.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblHoraFin.Location = new System.Drawing.Point(352, 52);
            this.lblHoraFin.Name = "lblHoraFin";
            this.lblHoraFin.Size = new System.Drawing.Size(37, 15);
            this.lblHoraFin.TabIndex = 10;
            this.lblHoraFin.Text = "Fin * :";
            // 
            // cmbHora
            // 
            this.cmbHora.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbHora.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbHora.FormattingEnabled = true;
            this.cmbHora.Location = new System.Drawing.Point(258, 49);
            this.cmbHora.Name = "cmbHora";
            this.cmbHora.Size = new System.Drawing.Size(80, 23);
            this.cmbHora.TabIndex = 4;
            // 
            // lblHora
            // 
            this.lblHora.AutoSize = true;
            this.lblHora.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblHora.Location = new System.Drawing.Point(194, 52);
            this.lblHora.Name = "lblHora";
            this.lblHora.Size = new System.Drawing.Size(51, 15);
            this.lblHora.TabIndex = 3;
            this.lblHora.Text = "Inicio * :";
            // 
            // dtpFecha
            // 
            this.dtpFecha.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpFecha.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFecha.Location = new System.Drawing.Point(74, 49);
            this.dtpFecha.Name = "dtpFecha";
            this.dtpFecha.Size = new System.Drawing.Size(105, 23);
            this.dtpFecha.TabIndex = 2;
            // 
            // lblFecha
            // 
            this.lblFecha.AutoSize = true;
            this.lblFecha.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblFecha.Location = new System.Drawing.Point(14, 52);
            this.lblFecha.Name = "lblFecha";
            this.lblFecha.Size = new System.Drawing.Size(53, 15);
            this.lblFecha.TabIndex = 1;
            this.lblFecha.Text = "Fecha * :";
            // 
            // lblTituloReserva
            // 
            this.lblTituloReserva.AutoSize = true;
            this.lblTituloReserva.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTituloReserva.Location = new System.Drawing.Point(12, 12);
            this.lblTituloReserva.Name = "lblTituloReserva";
            this.lblTituloReserva.Size = new System.Drawing.Size(339, 25);
            this.lblTituloReserva.TabIndex = 0;
            this.lblTituloReserva.Text = "Paso 2: Fecha, Horario, Mesas y Fusión";
            // 
            // ReservaMesa
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(250)))));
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
            this.pnlDatosCliente.ResumeLayout(false);
            this.pnlDatosCliente.PerformLayout();
            this.pnlReservaFusion.ResumeLayout(false);
            this.pnlReservaFusion.PerformLayout();
            this.pnlPieFusion.ResumeLayout(false);
            this.pnlPieFusion.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudComensales)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlPrincipal;
        private System.Windows.Forms.Label lblTituloPrincipal;
        private System.Windows.Forms.Button btnNuevaReserva;
        private System.Windows.Forms.Button btnVolverMenu;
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
        private System.Windows.Forms.Panel pnlDatosCliente;
        private System.Windows.Forms.Label lblTituloDatos;
        private System.Windows.Forms.Label lblEstadoCliente;
        private System.Windows.Forms.Panel pnlSeparador;
        private System.Windows.Forms.Label lblAvatar;
        private System.Windows.Forms.Label lblNombreCliente;
        private System.Windows.Forms.TextBox txtNombreCliente;
        private System.Windows.Forms.Label lblDocumentoCliente;
        private System.Windows.Forms.TextBox txtDocumentoCliente;
        private System.Windows.Forms.Label lblTelefonoCliente;
        private System.Windows.Forms.TextBox txtTelefonoCliente;
        private System.Windows.Forms.Button btnAtrasCliente;
        private System.Windows.Forms.Button btnSiguienteCliente;
        private System.Windows.Forms.Panel pnlReservaFusion;
        private System.Windows.Forms.Label lblTituloReserva;
        private System.Windows.Forms.Label lblFecha;
        private System.Windows.Forms.DateTimePicker dtpFecha;
        private System.Windows.Forms.Label lblHora;
        private System.Windows.Forms.ComboBox cmbHora;
        private System.Windows.Forms.Label lblHoraFin;
        private System.Windows.Forms.ComboBox cmbHoraFin;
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