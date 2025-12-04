namespace ProyectoPOS_1CA_A.CapaPresentacion
{
	partial class FrmUsuarios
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
			this.DgvUsuarios = new System.Windows.Forms.DataGridView();
			this.TxtNombreUsuario = new System.Windows.Forms.TextBox();
			this.label1 = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.TxtClave = new System.Windows.Forms.TextBox();
			this.CmbRol = new System.Windows.Forms.ComboBox();
			this.label3 = new System.Windows.Forms.Label();
			this.label4 = new System.Windows.Forms.Label();
			this.ChkEstado = new System.Windows.Forms.CheckBox();
			this.BtnNuevo = new System.Windows.Forms.Button();
			this.BtnActualizar = new System.Windows.Forms.Button();
			this.BtnEliminar = new System.Windows.Forms.Button();
			this.BtnRefrescar = new System.Windows.Forms.Button();
			this.label5 = new System.Windows.Forms.Label();
			this.TxtId = new System.Windows.Forms.TextBox();
			((System.ComponentModel.ISupportInitialize)(this.DgvUsuarios)).BeginInit();
			this.SuspendLayout();
			// 
			// DgvUsuarios
			// 
			this.DgvUsuarios.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
			this.DgvUsuarios.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.DgvUsuarios.Location = new System.Drawing.Point(95, 90);
			this.DgvUsuarios.Name = "DgvUsuarios";
			this.DgvUsuarios.RowHeadersWidth = 51;
			this.DgvUsuarios.RowTemplate.Height = 24;
			this.DgvUsuarios.Size = new System.Drawing.Size(848, 263);
			this.DgvUsuarios.TabIndex = 0;
			this.DgvUsuarios.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DgvUsuarios_CellClick);
			// 
			// TxtNombreUsuario
			// 
			this.TxtNombreUsuario.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.TxtNombreUsuario.Location = new System.Drawing.Point(124, 397);
			this.TxtNombreUsuario.Multiline = true;
			this.TxtNombreUsuario.Name = "TxtNombreUsuario";
			this.TxtNombreUsuario.Size = new System.Drawing.Size(383, 41);
			this.TxtNombreUsuario.TabIndex = 1;
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label1.ForeColor = System.Drawing.Color.White;
			this.label1.Location = new System.Drawing.Point(12, 410);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(104, 28);
			this.label1.TabIndex = 2;
			this.label1.Text = "USUARIO:";
			// 
			// label2
			// 
			this.label2.AutoSize = true;
			this.label2.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label2.ForeColor = System.Drawing.Color.White;
			this.label2.Location = new System.Drawing.Point(12, 485);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(76, 28);
			this.label2.TabIndex = 3;
			this.label2.Text = "CLAVE:";
			// 
			// TxtClave
			// 
			this.TxtClave.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.TxtClave.Location = new System.Drawing.Point(124, 472);
			this.TxtClave.Multiline = true;
			this.TxtClave.Name = "TxtClave";
			this.TxtClave.Size = new System.Drawing.Size(383, 41);
			this.TxtClave.TabIndex = 4;
			// 
			// CmbRol
			// 
			this.CmbRol.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.CmbRol.FormattingEnabled = true;
			this.CmbRol.ItemHeight = 28;
			this.CmbRol.Location = new System.Drawing.Point(704, 394);
			this.CmbRol.Name = "CmbRol";
			this.CmbRol.Size = new System.Drawing.Size(239, 36);
			this.CmbRol.TabIndex = 5;
			// 
			// label3
			// 
			this.label3.AutoSize = true;
			this.label3.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label3.ForeColor = System.Drawing.Color.White;
			this.label3.Location = new System.Drawing.Point(643, 397);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(55, 28);
			this.label3.TabIndex = 6;
			this.label3.Text = "ROL:";
			// 
			// label4
			// 
			this.label4.AutoSize = true;
			this.label4.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label4.ForeColor = System.Drawing.Color.White;
			this.label4.Location = new System.Drawing.Point(643, 485);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(94, 28);
			this.label4.TabIndex = 7;
			this.label4.Text = "ESTADO:";
			// 
			// ChkEstado
			// 
			this.ChkEstado.AutoSize = true;
			this.ChkEstado.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.ChkEstado.ForeColor = System.Drawing.Color.White;
			this.ChkEstado.Location = new System.Drawing.Point(743, 485);
			this.ChkEstado.Name = "ChkEstado";
			this.ChkEstado.Size = new System.Drawing.Size(106, 32);
			this.ChkEstado.TabIndex = 8;
			this.ChkEstado.Text = "ACTIVO";
			this.ChkEstado.UseVisualStyleBackColor = true;
			// 
			// BtnNuevo
			// 
			this.BtnNuevo.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.BtnNuevo.ForeColor = System.Drawing.Color.Black;
			this.BtnNuevo.Location = new System.Drawing.Point(124, 569);
			this.BtnNuevo.Name = "BtnNuevo";
			this.BtnNuevo.Size = new System.Drawing.Size(154, 58);
			this.BtnNuevo.TabIndex = 9;
			this.BtnNuevo.Text = "GUARDAR";
			this.BtnNuevo.UseVisualStyleBackColor = true;
			this.BtnNuevo.Click += new System.EventHandler(this.BtnNuevo_Click);
			// 
			// BtnActualizar
			// 
			this.BtnActualizar.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.BtnActualizar.ForeColor = System.Drawing.Color.Black;
			this.BtnActualizar.Location = new System.Drawing.Point(319, 569);
			this.BtnActualizar.Name = "BtnActualizar";
			this.BtnActualizar.Size = new System.Drawing.Size(154, 58);
			this.BtnActualizar.TabIndex = 10;
			this.BtnActualizar.Text = "ACTUALIZAR";
			this.BtnActualizar.UseVisualStyleBackColor = true;
			this.BtnActualizar.Click += new System.EventHandler(this.BtnActualizar_Click);
			// 
			// BtnEliminar
			// 
			this.BtnEliminar.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.BtnEliminar.ForeColor = System.Drawing.Color.Black;
			this.BtnEliminar.Location = new System.Drawing.Point(513, 569);
			this.BtnEliminar.Name = "BtnEliminar";
			this.BtnEliminar.Size = new System.Drawing.Size(154, 58);
			this.BtnEliminar.TabIndex = 11;
			this.BtnEliminar.Text = "ELIMINAR";
			this.BtnEliminar.UseVisualStyleBackColor = true;
			this.BtnEliminar.Click += new System.EventHandler(this.BtnEliminar_Click);
			// 
			// BtnRefrescar
			// 
			this.BtnRefrescar.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.BtnRefrescar.ForeColor = System.Drawing.Color.Black;
			this.BtnRefrescar.Location = new System.Drawing.Point(704, 569);
			this.BtnRefrescar.Name = "BtnRefrescar";
			this.BtnRefrescar.Size = new System.Drawing.Size(154, 58);
			this.BtnRefrescar.TabIndex = 12;
			this.BtnRefrescar.Text = "REFRESCAR";
			this.BtnRefrescar.UseVisualStyleBackColor = true;
			this.BtnRefrescar.Click += new System.EventHandler(this.BtnRefrescar_Click);
			// 
			// label5
			// 
			this.label5.AutoSize = true;
			this.label5.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label5.ForeColor = System.Drawing.Color.White;
			this.label5.Location = new System.Drawing.Point(376, 30);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(291, 35);
			this.label5.TabIndex = 13;
			this.label5.Text = "GESTIÓN DE USUARIOS";
			// 
			// TxtId
			// 
			this.TxtId.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.TxtId.Location = new System.Drawing.Point(17, 312);
			this.TxtId.Multiline = true;
			this.TxtId.Name = "TxtId";
			this.TxtId.Size = new System.Drawing.Size(51, 41);
			this.TxtId.TabIndex = 14;
			// 
			// FrmUsuarios
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.Firebrick;
			this.ClientSize = new System.Drawing.Size(985, 639);
			this.Controls.Add(this.TxtId);
			this.Controls.Add(this.label5);
			this.Controls.Add(this.BtnRefrescar);
			this.Controls.Add(this.BtnEliminar);
			this.Controls.Add(this.BtnActualizar);
			this.Controls.Add(this.BtnNuevo);
			this.Controls.Add(this.ChkEstado);
			this.Controls.Add(this.label4);
			this.Controls.Add(this.label3);
			this.Controls.Add(this.CmbRol);
			this.Controls.Add(this.TxtClave);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.label1);
			this.Controls.Add(this.TxtNombreUsuario);
			this.Controls.Add(this.DgvUsuarios);
			this.Name = "FrmUsuarios";
			this.Text = "FrmUsuarios";
			this.Load += new System.EventHandler(this.FrmUsuarios_Load);
			((System.ComponentModel.ISupportInitialize)(this.DgvUsuarios)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.DataGridView DgvUsuarios;
		private System.Windows.Forms.TextBox TxtNombreUsuario;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.TextBox TxtClave;
		private System.Windows.Forms.ComboBox CmbRol;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.Label label4;
		private System.Windows.Forms.CheckBox ChkEstado;
		private System.Windows.Forms.Button BtnNuevo;
		private System.Windows.Forms.Button BtnActualizar;
		private System.Windows.Forms.Button BtnEliminar;
		private System.Windows.Forms.Button BtnRefrescar;
		private System.Windows.Forms.Label label5;
		private System.Windows.Forms.TextBox TxtId;
	}
}