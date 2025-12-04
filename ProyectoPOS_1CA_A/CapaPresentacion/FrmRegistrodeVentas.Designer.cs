namespace ProyectoPOS_1CA_A.CapaPresentacion
{
    partial class FrmRegistrodeVentas
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
			this.label1 = new System.Windows.Forms.Label();
			this.groupBox1 = new System.Windows.Forms.GroupBox();
			this.dtpFecha = new System.Windows.Forms.DateTimePicker();
			this.lblFecha = new System.Windows.Forms.Label();
			this.cboTipoPago = new System.Windows.Forms.ComboBox();
			this.lblPago = new System.Windows.Forms.Label();
			this.btnNuevoCliente = new System.Windows.Forms.Button();
			this.cboCliente = new System.Windows.Forms.ComboBox();
			this.lblCliente = new System.Windows.Forms.Label();
			this.groupBox2 = new System.Windows.Forms.GroupBox();
			this.dgvProductos = new System.Windows.Forms.DataGridView();
			this.btnAgregarProducto = new System.Windows.Forms.Button();
			this.btnBuscarProducto = new System.Windows.Forms.Button();
			this.txtBuscarProducto = new System.Windows.Forms.TextBox();
			this.lblBuscar = new System.Windows.Forms.Label();
			this.groupBox3 = new System.Windows.Forms.GroupBox();
			this.btnLimpiarDetalle = new System.Windows.Forms.Button();
			this.btnQuitar = new System.Windows.Forms.Button();
			this.dgvDetalles = new System.Windows.Forms.DataGridView();
			this.lblTotal = new System.Windows.Forms.Label();
			this.btnRegistrarVenta = new System.Windows.Forms.Button();
			this.btnCancelar = new System.Windows.Forms.Button();
			this.groupBox1.SuspendLayout();
			this.groupBox2.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.dgvProductos)).BeginInit();
			this.groupBox3.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.dgvDetalles)).BeginInit();
			this.SuspendLayout();
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label1.Location = new System.Drawing.Point(440, 22);
			this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(403, 28);
			this.label1.TabIndex = 0;
			this.label1.Text = "FORMUALRIO POS - REGISTRO DE VENTA";
			// 
			// groupBox1
			// 
			this.groupBox1.BackColor = System.Drawing.SystemColors.ActiveCaption;
			this.groupBox1.Controls.Add(this.dtpFecha);
			this.groupBox1.Controls.Add(this.lblFecha);
			this.groupBox1.Controls.Add(this.cboTipoPago);
			this.groupBox1.Controls.Add(this.lblPago);
			this.groupBox1.Controls.Add(this.btnNuevoCliente);
			this.groupBox1.Controls.Add(this.cboCliente);
			this.groupBox1.Controls.Add(this.lblCliente);
			this.groupBox1.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.groupBox1.ForeColor = System.Drawing.SystemColors.Menu;
			this.groupBox1.Location = new System.Drawing.Point(16, 84);
			this.groupBox1.Margin = new System.Windows.Forms.Padding(4);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Padding = new System.Windows.Forms.Padding(4);
			this.groupBox1.Size = new System.Drawing.Size(1333, 101);
			this.groupBox1.TabIndex = 1;
			this.groupBox1.TabStop = false;
			this.groupBox1.Text = "DATOS GENERALES ";
			// 
			// dtpFecha
			// 
			this.dtpFecha.Format = System.Windows.Forms.DateTimePickerFormat.Short;
			this.dtpFecha.Location = new System.Drawing.Point(1017, 35);
			this.dtpFecha.Margin = new System.Windows.Forms.Padding(4);
			this.dtpFecha.Name = "dtpFecha";
			this.dtpFecha.Size = new System.Drawing.Size(120, 32);
			this.dtpFecha.TabIndex = 6;
			// 
			// lblFecha
			// 
			this.lblFecha.AutoSize = true;
			this.lblFecha.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblFecha.Location = new System.Drawing.Point(940, 42);
			this.lblFecha.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.lblFecha.Name = "lblFecha";
			this.lblFecha.Size = new System.Drawing.Size(69, 23);
			this.lblFecha.TabIndex = 5;
			this.lblFecha.Text = "FECHA:";
			// 
			// cboTipoPago
			// 
			this.cboTipoPago.FormattingEnabled = true;
			this.cboTipoPago.Location = new System.Drawing.Point(711, 33);
			this.cboTipoPago.Margin = new System.Windows.Forms.Padding(4);
			this.cboTipoPago.Name = "cboTipoPago";
			this.cboTipoPago.Size = new System.Drawing.Size(201, 33);
			this.cboTipoPago.TabIndex = 4;
			// 
			// lblPago
			// 
			this.lblPago.AutoSize = true;
			this.lblPago.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblPago.Location = new System.Drawing.Point(541, 41);
			this.lblPago.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.lblPago.Name = "lblPago";
			this.lblPago.Size = new System.Drawing.Size(127, 23);
			this.lblPago.TabIndex = 3;
			this.lblPago.Text = "TIPO DE PAGO:";
			// 
			// btnNuevoCliente
			// 
			this.btnNuevoCliente.BackColor = System.Drawing.Color.MediumTurquoise;
			this.btnNuevoCliente.Location = new System.Drawing.Point(346, 29);
			this.btnNuevoCliente.Margin = new System.Windows.Forms.Padding(4);
			this.btnNuevoCliente.Name = "btnNuevoCliente";
			this.btnNuevoCliente.Size = new System.Drawing.Size(145, 44);
			this.btnNuevoCliente.TabIndex = 2;
			this.btnNuevoCliente.Text = "REGISTRAR";
			this.btnNuevoCliente.UseVisualStyleBackColor = false;
			// 
			// cboCliente
			// 
			this.cboCliente.FormattingEnabled = true;
			this.cboCliente.Location = new System.Drawing.Point(127, 34);
			this.cboCliente.Margin = new System.Windows.Forms.Padding(4);
			this.cboCliente.Name = "cboCliente";
			this.cboCliente.Size = new System.Drawing.Size(211, 33);
			this.cboCliente.TabIndex = 1;
			// 
			// lblCliente
			// 
			this.lblCliente.AutoSize = true;
			this.lblCliente.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblCliente.Location = new System.Drawing.Point(35, 34);
			this.lblCliente.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.lblCliente.Name = "lblCliente";
			this.lblCliente.Size = new System.Drawing.Size(81, 23);
			this.lblCliente.TabIndex = 0;
			this.lblCliente.Text = "CLIENTE:";
			// 
			// groupBox2
			// 
			this.groupBox2.BackColor = System.Drawing.SystemColors.ActiveCaption;
			this.groupBox2.Controls.Add(this.dgvProductos);
			this.groupBox2.Controls.Add(this.btnAgregarProducto);
			this.groupBox2.Controls.Add(this.btnBuscarProducto);
			this.groupBox2.Controls.Add(this.txtBuscarProducto);
			this.groupBox2.Controls.Add(this.lblBuscar);
			this.groupBox2.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.groupBox2.ForeColor = System.Drawing.SystemColors.Menu;
			this.groupBox2.Location = new System.Drawing.Point(16, 224);
			this.groupBox2.Margin = new System.Windows.Forms.Padding(4);
			this.groupBox2.Name = "groupBox2";
			this.groupBox2.Padding = new System.Windows.Forms.Padding(4);
			this.groupBox2.Size = new System.Drawing.Size(684, 532);
			this.groupBox2.TabIndex = 2;
			this.groupBox2.TabStop = false;
			this.groupBox2.Text = "PRODUCTOS";
			// 
			// dgvProductos
			// 
			this.dgvProductos.BackgroundColor = System.Drawing.Color.White;
			this.dgvProductos.ClipboardCopyMode = System.Windows.Forms.DataGridViewClipboardCopyMode.EnableAlwaysIncludeHeaderText;
			dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
			dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
			dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.ControlText;
			dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.dgvProductos.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
			this.dgvProductos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgvProductos.Cursor = System.Windows.Forms.Cursors.Arrow;
			dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
			dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.InfoText;
			dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.ControlText;
			dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
			this.dgvProductos.DefaultCellStyle = dataGridViewCellStyle2;
			this.dgvProductos.GridColor = System.Drawing.SystemColors.ActiveCaptionText;
			this.dgvProductos.Location = new System.Drawing.Point(24, 124);
			this.dgvProductos.Margin = new System.Windows.Forms.Padding(4);
			this.dgvProductos.Name = "dgvProductos";
			this.dgvProductos.ReadOnly = true;
			this.dgvProductos.RowHeadersWidth = 51;
			this.dgvProductos.Size = new System.Drawing.Size(631, 185);
			this.dgvProductos.TabIndex = 4;
			this.dgvProductos.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvProductos_CellDoubleClick);
			// 
			// btnAgregarProducto
			// 
			this.btnAgregarProducto.BackColor = System.Drawing.Color.MediumTurquoise;
			this.btnAgregarProducto.ForeColor = System.Drawing.SystemColors.Menu;
			this.btnAgregarProducto.Location = new System.Drawing.Point(24, 317);
			this.btnAgregarProducto.Margin = new System.Windows.Forms.Padding(4);
			this.btnAgregarProducto.Name = "btnAgregarProducto";
			this.btnAgregarProducto.Size = new System.Drawing.Size(220, 41);
			this.btnAgregarProducto.TabIndex = 3;
			this.btnAgregarProducto.Text = "ENVIAR AL DETALLE";
			this.btnAgregarProducto.UseVisualStyleBackColor = false;
			this.btnAgregarProducto.Click += new System.EventHandler(this.btnAgregarProducto_Click);
			// 
			// btnBuscarProducto
			// 
			this.btnBuscarProducto.BackColor = System.Drawing.Color.MediumTurquoise;
			this.btnBuscarProducto.Location = new System.Drawing.Point(429, 39);
			this.btnBuscarProducto.Margin = new System.Windows.Forms.Padding(4);
			this.btnBuscarProducto.Name = "btnBuscarProducto";
			this.btnBuscarProducto.Size = new System.Drawing.Size(148, 41);
			this.btnBuscarProducto.TabIndex = 2;
			this.btnBuscarProducto.Text = "BUSCAR";
			this.btnBuscarProducto.UseVisualStyleBackColor = false;
			this.btnBuscarProducto.Click += new System.EventHandler(this.btnBuscarProducto_Click);
			// 
			// txtBuscarProducto
			// 
			this.txtBuscarProducto.Location = new System.Drawing.Point(127, 46);
			this.txtBuscarProducto.Margin = new System.Windows.Forms.Padding(4);
			this.txtBuscarProducto.Name = "txtBuscarProducto";
			this.txtBuscarProducto.Size = new System.Drawing.Size(284, 29);
			this.txtBuscarProducto.TabIndex = 1;
			this.txtBuscarProducto.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtBuscarProducto_KeyDown);
			// 
			// lblBuscar
			// 
			this.lblBuscar.AutoSize = true;
			this.lblBuscar.Location = new System.Drawing.Point(33, 49);
			this.lblBuscar.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.lblBuscar.Name = "lblBuscar";
			this.lblBuscar.Size = new System.Drawing.Size(81, 23);
			this.lblBuscar.TabIndex = 0;
			this.lblBuscar.Text = "FILTRAR:";
			// 
			// groupBox3
			// 
			this.groupBox3.BackColor = System.Drawing.SystemColors.ActiveCaption;
			this.groupBox3.Controls.Add(this.btnLimpiarDetalle);
			this.groupBox3.Controls.Add(this.btnQuitar);
			this.groupBox3.Controls.Add(this.dgvDetalles);
			this.groupBox3.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.groupBox3.ForeColor = System.Drawing.SystemColors.Menu;
			this.groupBox3.Location = new System.Drawing.Point(708, 224);
			this.groupBox3.Margin = new System.Windows.Forms.Padding(4);
			this.groupBox3.Name = "groupBox3";
			this.groupBox3.Padding = new System.Windows.Forms.Padding(4);
			this.groupBox3.Size = new System.Drawing.Size(652, 532);
			this.groupBox3.TabIndex = 3;
			this.groupBox3.TabStop = false;
			this.groupBox3.Text = "DETALLES DE VENTA";
			this.groupBox3.Enter += new System.EventHandler(this.groupBox3_Enter);
			// 
			// btnLimpiarDetalle
			// 
			this.btnLimpiarDetalle.BackColor = System.Drawing.Color.MediumTurquoise;
			this.btnLimpiarDetalle.Location = new System.Drawing.Point(440, 403);
			this.btnLimpiarDetalle.Margin = new System.Windows.Forms.Padding(4);
			this.btnLimpiarDetalle.Name = "btnLimpiarDetalle";
			this.btnLimpiarDetalle.Size = new System.Drawing.Size(184, 73);
			this.btnLimpiarDetalle.TabIndex = 2;
			this.btnLimpiarDetalle.Text = "LIMPIAR TODO";
			this.btnLimpiarDetalle.UseVisualStyleBackColor = false;
			this.btnLimpiarDetalle.Click += new System.EventHandler(this.btnLimpiarDetalle_Click);
			// 
			// btnQuitar
			// 
			this.btnQuitar.BackColor = System.Drawing.Color.MediumTurquoise;
			this.btnQuitar.Location = new System.Drawing.Point(49, 401);
			this.btnQuitar.Margin = new System.Windows.Forms.Padding(4);
			this.btnQuitar.Name = "btnQuitar";
			this.btnQuitar.Size = new System.Drawing.Size(184, 76);
			this.btnQuitar.TabIndex = 1;
			this.btnQuitar.Text = "QUITAR PRODUCTO";
			this.btnQuitar.UseVisualStyleBackColor = false;
			this.btnQuitar.Click += new System.EventHandler(this.btnQuitar_Click);
			// 
			// dgvDetalles
			// 
			this.dgvDetalles.AllowUserToAddRows = false;
			this.dgvDetalles.BackgroundColor = System.Drawing.Color.White;
			this.dgvDetalles.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window;
			dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.InfoText;
			dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.ControlText;
			dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
			this.dgvDetalles.DefaultCellStyle = dataGridViewCellStyle3;
			this.dgvDetalles.GridColor = System.Drawing.SystemColors.ActiveCaptionText;
			this.dgvDetalles.Location = new System.Drawing.Point(37, 30);
			this.dgvDetalles.Margin = new System.Windows.Forms.Padding(4);
			this.dgvDetalles.Name = "dgvDetalles";
			this.dgvDetalles.ReadOnly = true;
			this.dgvDetalles.RowHeadersWidth = 51;
			this.dgvDetalles.Size = new System.Drawing.Size(596, 363);
			this.dgvDetalles.TabIndex = 0;
			this.dgvDetalles.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDetalles_CellEndEdit);
			// 
			// lblTotal
			// 
			this.lblTotal.AutoSize = true;
			this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblTotal.Location = new System.Drawing.Point(109, 804);
			this.lblTotal.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.lblTotal.Name = "lblTotal";
			this.lblTotal.Size = new System.Drawing.Size(268, 28);
			this.lblTotal.TabIndex = 4;
			this.lblTotal.Text = "Monto total: \"Total: $0.00\"";
			// 
			// btnRegistrarVenta
			// 
			this.btnRegistrarVenta.BackColor = System.Drawing.Color.Green;
			this.btnRegistrarVenta.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnRegistrarVenta.Location = new System.Drawing.Point(793, 804);
			this.btnRegistrarVenta.Margin = new System.Windows.Forms.Padding(4);
			this.btnRegistrarVenta.Name = "btnRegistrarVenta";
			this.btnRegistrarVenta.Size = new System.Drawing.Size(204, 64);
			this.btnRegistrarVenta.TabIndex = 5;
			this.btnRegistrarVenta.Text = "REGISTAR VENTA";
			this.btnRegistrarVenta.UseVisualStyleBackColor = false;
			this.btnRegistrarVenta.Click += new System.EventHandler(this.btnRegistrarVenta_Click);
			// 
			// btnCancelar
			// 
			this.btnCancelar.BackColor = System.Drawing.Color.OrangeRed;
			this.btnCancelar.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnCancelar.Location = new System.Drawing.Point(1064, 804);
			this.btnCancelar.Margin = new System.Windows.Forms.Padding(4);
			this.btnCancelar.Name = "btnCancelar";
			this.btnCancelar.Size = new System.Drawing.Size(204, 64);
			this.btnCancelar.TabIndex = 6;
			this.btnCancelar.Text = "CANCELAR";
			this.btnCancelar.UseVisualStyleBackColor = false;
			this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
			// 
			// FrmRegistrodeVentas
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
			this.ClientSize = new System.Drawing.Size(1365, 922);
			this.Controls.Add(this.btnCancelar);
			this.Controls.Add(this.btnRegistrarVenta);
			this.Controls.Add(this.lblTotal);
			this.Controls.Add(this.groupBox3);
			this.Controls.Add(this.groupBox2);
			this.Controls.Add(this.groupBox1);
			this.Controls.Add(this.label1);
			this.Margin = new System.Windows.Forms.Padding(4);
			this.Name = "FrmRegistrodeVentas";
			this.Text = "FrmRegistrodeVentas";
			this.Load += new System.EventHandler(this.FrmRegistrodeVentas_Load);
			this.groupBox1.ResumeLayout(false);
			this.groupBox1.PerformLayout();
			this.groupBox2.ResumeLayout(false);
			this.groupBox2.PerformLayout();
			((System.ComponentModel.ISupportInitialize)(this.dgvProductos)).EndInit();
			this.groupBox3.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.dgvDetalles)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.DateTimePicker dtpFecha;
        private System.Windows.Forms.Label lblFecha;
        private System.Windows.Forms.ComboBox cboTipoPago;
        private System.Windows.Forms.Label lblPago;
        private System.Windows.Forms.Button btnNuevoCliente;
        private System.Windows.Forms.ComboBox cboCliente;
        private System.Windows.Forms.Label lblCliente;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button btnAgregarProducto;
        private System.Windows.Forms.Button btnBuscarProducto;
        private System.Windows.Forms.TextBox txtBuscarProducto;
        private System.Windows.Forms.Label lblBuscar;
        private System.Windows.Forms.DataGridView dgvProductos;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Button btnLimpiarDetalle;
        private System.Windows.Forms.Button btnQuitar;
        private System.Windows.Forms.DataGridView dgvDetalles;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Button btnRegistrarVenta;
        private System.Windows.Forms.Button btnCancelar;
    }
}