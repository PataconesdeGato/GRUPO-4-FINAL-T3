namespace Estampida_Proyecto_____Final___Grupo4
{
    partial class frmPrePreparaciones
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
            this.lblTitulo = new System.Windows.Forms.Label();
            this.grpRegistro = new System.Windows.Forms.GroupBox();
            this.btnActualizar = new System.Windows.Forms.Button();
            this.btnRegistrar = new System.Windows.Forms.Button();
            this.txtObservacion = new System.Windows.Forms.TextBox();
            this.lblObservacion = new System.Windows.Forms.Label();
            this.cboUsuario = new System.Windows.Forms.ComboBox();
            this.lblUsuario = new System.Windows.Forms.Label();
            this.numCantidad = new System.Windows.Forms.NumericUpDown();
            this.lblCantidad = new System.Windows.Forms.Label();
            this.cboInsumo = new System.Windows.Forms.ComboBox();
            this.lblInsumo = new System.Windows.Forms.Label();
            this.grpEstado = new System.Windows.Forms.GroupBox();
            this.btnCambiarEstado = new System.Windows.Forms.Button();
            this.cboEstado = new System.Windows.Forms.ComboBox();
            this.lblNuevoEstado = new System.Windows.Forms.Label();
            this.lblSeleccionado = new System.Windows.Forms.Label();
            this.dgvPrePreparaciones = new System.Windows.Forms.DataGridView();
            this.grpRegistro.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numCantidad)).BeginInit();
            this.grpEstado.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPrePreparaciones)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.Location = new System.Drawing.Point(20, 15);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(425, 25);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "CORE — Gestión de Pre-Preparaciones (Cocina)";
            // 
            // grpRegistro
            // 
            this.grpRegistro.Controls.Add(this.btnActualizar);
            this.grpRegistro.Controls.Add(this.btnRegistrar);
            this.grpRegistro.Controls.Add(this.txtObservacion);
            this.grpRegistro.Controls.Add(this.lblObservacion);
            this.grpRegistro.Controls.Add(this.cboUsuario);
            this.grpRegistro.Controls.Add(this.lblUsuario);
            this.grpRegistro.Controls.Add(this.numCantidad);
            this.grpRegistro.Controls.Add(this.lblCantidad);
            this.grpRegistro.Controls.Add(this.cboInsumo);
            this.grpRegistro.Controls.Add(this.lblInsumo);
            this.grpRegistro.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.grpRegistro.Location = new System.Drawing.Point(20, 50);
            this.grpRegistro.Name = "grpRegistro";
            this.grpRegistro.Size = new System.Drawing.Size(880, 122);
            this.grpRegistro.TabIndex = 1;
            this.grpRegistro.TabStop = false;
            this.grpRegistro.Text = "Registrar Complemento / Acondicionamiento Previo";
            // 
            // lblInsumo
            // 
            this.lblInsumo.AutoSize = true;
            this.lblInsumo.Location = new System.Drawing.Point(18, 26);
            this.lblInsumo.Name = "lblInsumo";
            this.lblInsumo.Size = new System.Drawing.Size(141, 17);
            this.lblInsumo.TabIndex = 0;
            this.lblInsumo.Text = "Insumo / Complemento:";
            // 
            // cboInsumo
            // 
            this.cboInsumo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboInsumo.FormattingEnabled = true;
            this.cboInsumo.Location = new System.Drawing.Point(18, 46);
            this.cboInsumo.Name = "cboInsumo";
            this.cboInsumo.Size = new System.Drawing.Size(260, 24);
            this.cboInsumo.TabIndex = 1;
            // 
            // lblCantidad
            // 
            this.lblCantidad.AutoSize = true;
            this.lblCantidad.Location = new System.Drawing.Point(295, 26);
            this.lblCantidad.Name = "lblCantidad";
            this.lblCantidad.Size = new System.Drawing.Size(65, 17);
            this.lblCantidad.TabIndex = 2;
            this.lblCantidad.Text = "Cantidad:";
            // 
            // numCantidad
            // 
            this.numCantidad.DecimalPlaces = 2;
            this.numCantidad.Location = new System.Drawing.Point(295, 47);
            this.numCantidad.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            this.numCantidad.Name = "numCantidad";
            this.numCantidad.Size = new System.Drawing.Size(120, 24);
            this.numCantidad.TabIndex = 3;
            // 
            // lblUsuario
            // 
            this.lblUsuario.AutoSize = true;
            this.lblUsuario.Location = new System.Drawing.Point(435, 26);
            this.lblUsuario.Name = "lblUsuario";
            this.lblUsuario.Size = new System.Drawing.Size(134, 17);
            this.lblUsuario.TabIndex = 4;
            this.lblUsuario.Text = "Usuario Responsable:";
            // 
            // cboUsuario
            // 
            this.cboUsuario.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboUsuario.FormattingEnabled = true;
            this.cboUsuario.Location = new System.Drawing.Point(435, 46);
            this.cboUsuario.Name = "cboUsuario";
            this.cboUsuario.Size = new System.Drawing.Size(195, 24);
            this.cboUsuario.TabIndex = 5;
            // 
            // lblObservacion
            // 
            this.lblObservacion.AutoSize = true;
            this.lblObservacion.Location = new System.Drawing.Point(18, 82);
            this.lblObservacion.Name = "lblObservacion";
            this.lblObservacion.Size = new System.Drawing.Size(218, 17);
            this.lblObservacion.TabIndex = 6;
            this.lblObservacion.Text = "Observación (Tipo de corte / cocción):";
            // 
            // txtObservacion
            // 
            this.txtObservacion.Location = new System.Drawing.Point(242, 79);
            this.txtObservacion.Name = "txtObservacion";
            this.txtObservacion.Size = new System.Drawing.Size(388, 24);
            this.txtObservacion.TabIndex = 7;
            // 
            // btnRegistrar
            // 
            this.btnRegistrar.BackColor = System.Drawing.Color.DarkRed;
            this.btnRegistrar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegistrar.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnRegistrar.ForeColor = System.Drawing.Color.White;
            this.btnRegistrar.Location = new System.Drawing.Point(655, 42);
            this.btnRegistrar.Name = "btnRegistrar";
            this.btnRegistrar.Size = new System.Drawing.Size(105, 60);
            this.btnRegistrar.TabIndex = 8;
            this.btnRegistrar.Text = "Registrar";
            this.btnRegistrar.UseVisualStyleBackColor = false;
            this.btnRegistrar.Click += new System.EventHandler(this.btnRegistrar_Click);
            // 
            // btnActualizar
            // 
            this.btnActualizar.Location = new System.Drawing.Point(770, 42);
            this.btnActualizar.Name = "btnActualizar";
            this.btnActualizar.Size = new System.Drawing.Size(92, 60);
            this.btnActualizar.TabIndex = 9;
            this.btnActualizar.Text = "Refrescar";
            this.btnActualizar.UseVisualStyleBackColor = true;
            this.btnActualizar.Click += new System.EventHandler(this.btnActualizar_Click);
            // 
            // grpEstado
            // 
            this.grpEstado.Controls.Add(this.btnCambiarEstado);
            this.grpEstado.Controls.Add(this.cboEstado);
            this.grpEstado.Controls.Add(this.lblNuevoEstado);
            this.grpEstado.Controls.Add(this.lblSeleccionado);
            this.grpEstado.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.grpEstado.Location = new System.Drawing.Point(20, 180);
            this.grpEstado.Name = "grpEstado";
            this.grpEstado.Size = new System.Drawing.Size(880, 62);
            this.grpEstado.TabIndex = 2;
            this.grpEstado.TabStop = false;
            this.grpEstado.Text = "Actualizar Avance (Clic en una fila de la tabla para seleccionar)";
            // 
            // lblSeleccionado
            // 
            this.lblSeleccionado.AutoSize = true;
            this.lblSeleccionado.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblSeleccionado.ForeColor = System.Drawing.Color.DarkSlateBlue;
            this.lblSeleccionado.Location = new System.Drawing.Point(18, 28);
            this.lblSeleccionado.Name = "lblSeleccionado";
            this.lblSeleccionado.Size = new System.Drawing.Size(208, 17);
            this.lblSeleccionado.TabIndex = 0;
            this.lblSeleccionado.Text = "Registro seleccionado: Ninguno";
            // 
            // lblNuevoEstado
            // 
            this.lblNuevoEstado.AutoSize = true;
            this.lblNuevoEstado.Location = new System.Drawing.Point(340, 28);
            this.lblNuevoEstado.Name = "lblNuevoEstado";
            this.lblNuevoEstado.Size = new System.Drawing.Size(92, 17);
            this.lblNuevoEstado.TabIndex = 1;
            this.lblNuevoEstado.Text = "Nuevo Estado:";
            // 
            // cboEstado
            // 
            this.cboEstado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboEstado.FormattingEnabled = true;
            this.cboEstado.Location = new System.Drawing.Point(438, 25);
            this.cboEstado.Name = "cboEstado";
            this.cboEstado.Size = new System.Drawing.Size(170, 24);
            this.cboEstado.TabIndex = 2;
            // 
            // btnCambiarEstado
            // 
            this.btnCambiarEstado.BackColor = System.Drawing.Color.SeaGreen;
            this.btnCambiarEstado.Enabled = false;
            this.btnCambiarEstado.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCambiarEstado.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnCambiarEstado.ForeColor = System.Drawing.Color.White;
            this.btnCambiarEstado.Location = new System.Drawing.Point(655, 20);
            this.btnCambiarEstado.Name = "btnCambiarEstado";
            this.btnCambiarEstado.Size = new System.Drawing.Size(207, 32);
            this.btnCambiarEstado.TabIndex = 3;
            this.btnCambiarEstado.Text = "Actualizar Estado";
            this.btnCambiarEstado.UseVisualStyleBackColor = false;
            this.btnCambiarEstado.Click += new System.EventHandler(this.btnCambiarEstado_Click);
            // 
            // dgvPrePreparaciones
            // 
            this.dgvPrePreparaciones.AllowUserToAddRows = false;
            this.dgvPrePreparaciones.AllowUserToDeleteRows = false;
            this.dgvPrePreparaciones.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPrePreparaciones.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPrePreparaciones.Location = new System.Drawing.Point(20, 254);
            this.dgvPrePreparaciones.Name = "dgvPrePreparaciones";
            this.dgvPrePreparaciones.ReadOnly = true;
            this.dgvPrePreparaciones.RowHeadersVisible = false;
            this.dgvPrePreparaciones.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPrePreparaciones.Size = new System.Drawing.Size(880, 260);
            this.dgvPrePreparaciones.TabIndex = 3;
            this.dgvPrePreparaciones.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPrePreparaciones_CellClick);
            // 
            // frmPrePreparaciones
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(920, 532);
            this.Controls.Add(this.dgvPrePreparaciones);
            this.Controls.Add(this.grpEstado);
            this.Controls.Add(this.grpRegistro);
            this.Controls.Add(this.lblTitulo);
            this.Name = "frmPrePreparaciones";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "La Estampida — CORE Pre-Preparaciones";
            this.Load += new System.EventHandler(this.frmPrePreparaciones_Load);
            this.grpRegistro.ResumeLayout(false);
            this.grpRegistro.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numCantidad)).EndInit();
            this.grpEstado.ResumeLayout(false);
            this.grpEstado.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPrePreparaciones)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.GroupBox grpRegistro;
        private System.Windows.Forms.Label lblInsumo;
        private System.Windows.Forms.ComboBox cboInsumo;
        private System.Windows.Forms.Label lblCantidad;
        private System.Windows.Forms.NumericUpDown numCantidad;
        private System.Windows.Forms.Label lblUsuario;
        private System.Windows.Forms.ComboBox cboUsuario;
        private System.Windows.Forms.Label lblObservacion;
        private System.Windows.Forms.TextBox txtObservacion;
        private System.Windows.Forms.Button btnRegistrar;
        private System.Windows.Forms.Button btnActualizar;
        private System.Windows.Forms.GroupBox grpEstado;
        private System.Windows.Forms.Label lblSeleccionado;
        private System.Windows.Forms.Label lblNuevoEstado;
        private System.Windows.Forms.ComboBox cboEstado;
        private System.Windows.Forms.Button btnCambiarEstado;
        private System.Windows.Forms.DataGridView dgvPrePreparaciones;
    }
}
