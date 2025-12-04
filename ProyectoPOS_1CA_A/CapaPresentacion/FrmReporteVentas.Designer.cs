namespace ProyectoPOS_1CA_A.CapaPresentacion
{
	partial class FrmReporteVentas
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
			this.label5 = new System.Windows.Forms.Label();
			this.lblInicio = new System.Windows.Forms.Label();
			this.lblFin = new System.Windows.Forms.Label();
			this.dtpInicio = new System.Windows.Forms.DateTimePicker();
			this.dtpFin = new System.Windows.Forms.DateTimePicker();
			this.btnGenerar = new System.Windows.Forms.Button();
			this.btnCerrar = new System.Windows.Forms.Button();
			this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
			this.SuspendLayout();
			// 
			// label5
			// 
			this.label5.AutoSize = true;
			this.label5.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label5.ForeColor = System.Drawing.Color.White;
			this.label5.Location = new System.Drawing.Point(245, 18);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(291, 35);
			this.label5.TabIndex = 14;
			this.label5.Text = "GESTIÓN DE USUARIOS";
			// 
			// lblInicio
			// 
			this.lblInicio.AutoSize = true;
			this.lblInicio.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblInicio.ForeColor = System.Drawing.Color.White;
			this.lblInicio.Location = new System.Drawing.Point(12, 113);
			this.lblInicio.Name = "lblInicio";
			this.lblInicio.Size = new System.Drawing.Size(184, 28);
			this.lblInicio.TabIndex = 15;
			this.lblInicio.Text = "FECHA DE INICIO :";
			// 
			// lblFin
			// 
			this.lblFin.AutoSize = true;
			this.lblFin.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblFin.ForeColor = System.Drawing.Color.White;
			this.lblFin.Location = new System.Drawing.Point(438, 114);
			this.lblFin.Name = "lblFin";
			this.lblFin.Size = new System.Drawing.Size(117, 28);
			this.lblFin.TabIndex = 16;
			this.lblFin.Text = "FECHA FIN:";
			// 
			// dtpInicio
			// 
			this.dtpInicio.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.dtpInicio.Format = System.Windows.Forms.DateTimePickerFormat.Short;
			this.dtpInicio.Location = new System.Drawing.Point(202, 108);
			this.dtpInicio.Name = "dtpInicio";
			this.dtpInicio.Size = new System.Drawing.Size(129, 34);
			this.dtpInicio.TabIndex = 17;
			// 
			// dtpFin
			// 
			this.dtpFin.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.dtpFin.Format = System.Windows.Forms.DateTimePickerFormat.Short;
			this.dtpFin.Location = new System.Drawing.Point(571, 113);
			this.dtpFin.Name = "dtpFin";
			this.dtpFin.Size = new System.Drawing.Size(129, 34);
			this.dtpFin.TabIndex = 18;
			// 
			// btnGenerar
			// 
			this.btnGenerar.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnGenerar.ForeColor = System.Drawing.Color.Black;
			this.btnGenerar.Location = new System.Drawing.Point(183, 196);
			this.btnGenerar.Name = "btnGenerar";
			this.btnGenerar.Size = new System.Drawing.Size(220, 58);
			this.btnGenerar.TabIndex = 19;
			this.btnGenerar.Text = "GENERAR REPORTE";
			this.btnGenerar.UseVisualStyleBackColor = true;
			this.btnGenerar.Click += new System.EventHandler(this.btnGenerar_Click);
			// 
			// btnCerrar
			// 
			this.btnCerrar.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnCerrar.ForeColor = System.Drawing.Color.Black;
			this.btnCerrar.Location = new System.Drawing.Point(485, 196);
			this.btnCerrar.Name = "btnCerrar";
			this.btnCerrar.Size = new System.Drawing.Size(154, 58);
			this.btnCerrar.TabIndex = 20;
			this.btnCerrar.Text = "SALIR";
			this.btnCerrar.UseVisualStyleBackColor = true;
			this.btnCerrar.Click += new System.EventHandler(this.btnCerrar_Click);
			// 
			// FrmReporteVentas
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.DarkViolet;
			this.ClientSize = new System.Drawing.Size(800, 287);
			this.Controls.Add(this.btnCerrar);
			this.Controls.Add(this.btnGenerar);
			this.Controls.Add(this.dtpFin);
			this.Controls.Add(this.dtpInicio);
			this.Controls.Add(this.lblFin);
			this.Controls.Add(this.lblInicio);
			this.Controls.Add(this.label5);
			this.Name = "FrmReporteVentas";
			this.Text = "FrmReporteVentas";
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.Label label5;
		private System.Windows.Forms.Label lblInicio;
		private System.Windows.Forms.Label lblFin;
		private System.Windows.Forms.DateTimePicker dtpInicio;
		private System.Windows.Forms.DateTimePicker dtpFin;
		private System.Windows.Forms.Button btnGenerar;
		private System.Windows.Forms.Button btnCerrar;
		private System.Windows.Forms.SaveFileDialog saveFileDialog1;
	}
}