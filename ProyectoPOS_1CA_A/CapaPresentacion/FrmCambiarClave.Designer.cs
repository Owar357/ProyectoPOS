namespace ProyectoPOS_1CA_A.CapaPresentacion
{
	partial class FrmCambiarClave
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
			this.label1 = new System.Windows.Forms.Label();
			this.TxtClaveActual = new System.Windows.Forms.TextBox();
			this.label2 = new System.Windows.Forms.Label();
			this.TxtNuevaClave = new System.Windows.Forms.TextBox();
			this.label3 = new System.Windows.Forms.Label();
			this.TxtConfirmar = new System.Windows.Forms.TextBox();
			this.BtnCambiar = new System.Windows.Forms.Button();
			this.BtnCancelar = new System.Windows.Forms.Button();
			this.SuspendLayout();
			// 
			// label5
			// 
			this.label5.AutoSize = true;
			this.label5.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label5.ForeColor = System.Drawing.Color.White;
			this.label5.Location = new System.Drawing.Point(239, 27);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(330, 35);
			this.label5.TabIndex = 14;
			this.label5.Text = "CAMBIO DE CONTRASEÑA";
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label1.ForeColor = System.Drawing.Color.White;
			this.label1.Location = new System.Drawing.Point(28, 95);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(233, 28);
			this.label1.TabIndex = 15;
			this.label1.Text = "CONTRASEÑA ACTUAL:";
			// 
			// TxtClaveActual
			// 
			this.TxtClaveActual.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.TxtClaveActual.Location = new System.Drawing.Point(309, 82);
			this.TxtClaveActual.Multiline = true;
			this.TxtClaveActual.Name = "TxtClaveActual";
			this.TxtClaveActual.PasswordChar = '*';
			this.TxtClaveActual.Size = new System.Drawing.Size(414, 41);
			this.TxtClaveActual.TabIndex = 16;
			// 
			// label2
			// 
			this.label2.AutoSize = true;
			this.label2.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label2.ForeColor = System.Drawing.Color.White;
			this.label2.Location = new System.Drawing.Point(28, 160);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(224, 28);
			this.label2.TabIndex = 17;
			this.label2.Text = "NUEVA CONTRASEÑA:";
			// 
			// TxtNuevaClave
			// 
			this.TxtNuevaClave.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.TxtNuevaClave.Location = new System.Drawing.Point(309, 147);
			this.TxtNuevaClave.Multiline = true;
			this.TxtNuevaClave.Name = "TxtNuevaClave";
			this.TxtNuevaClave.PasswordChar = '*';
			this.TxtNuevaClave.Size = new System.Drawing.Size(414, 41);
			this.TxtNuevaClave.TabIndex = 18;
			// 
			// label3
			// 
			this.label3.AutoSize = true;
			this.label3.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label3.ForeColor = System.Drawing.Color.White;
			this.label3.Location = new System.Drawing.Point(28, 222);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(275, 28);
			this.label3.TabIndex = 19;
			this.label3.Text = "CONFIRMAR CONTRASEÑA:";
			// 
			// TxtConfirmar
			// 
			this.TxtConfirmar.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.TxtConfirmar.Location = new System.Drawing.Point(309, 209);
			this.TxtConfirmar.Multiline = true;
			this.TxtConfirmar.Name = "TxtConfirmar";
			this.TxtConfirmar.PasswordChar = '*';
			this.TxtConfirmar.Size = new System.Drawing.Size(414, 41);
			this.TxtConfirmar.TabIndex = 20;
			// 
			// BtnCambiar
			// 
			this.BtnCambiar.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.BtnCambiar.ForeColor = System.Drawing.Color.Black;
			this.BtnCambiar.Location = new System.Drawing.Point(87, 344);
			this.BtnCambiar.Name = "BtnCambiar";
			this.BtnCambiar.Size = new System.Drawing.Size(186, 58);
			this.BtnCambiar.TabIndex = 21;
			this.BtnCambiar.Text = "CAMBIAR CLAVE";
			this.BtnCambiar.UseVisualStyleBackColor = true;
			this.BtnCambiar.Click += new System.EventHandler(this.BtnCambiar_Click);
			// 
			// BtnCancelar
			// 
			this.BtnCancelar.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.BtnCancelar.ForeColor = System.Drawing.Color.Black;
			this.BtnCancelar.Location = new System.Drawing.Point(376, 344);
			this.BtnCancelar.Name = "BtnCancelar";
			this.BtnCancelar.Size = new System.Drawing.Size(154, 58);
			this.BtnCancelar.TabIndex = 22;
			this.BtnCancelar.Text = "CANCELAR";
			this.BtnCancelar.UseVisualStyleBackColor = true;
			this.BtnCancelar.Click += new System.EventHandler(this.BtnCancelar_Click);
			// 
			// FrmCambiarClave
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.SystemColors.Highlight;
			this.ClientSize = new System.Drawing.Size(800, 450);
			this.Controls.Add(this.BtnCancelar);
			this.Controls.Add(this.BtnCambiar);
			this.Controls.Add(this.TxtConfirmar);
			this.Controls.Add(this.label3);
			this.Controls.Add(this.TxtNuevaClave);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.TxtClaveActual);
			this.Controls.Add(this.label1);
			this.Controls.Add(this.label5);
			this.Name = "FrmCambiarClave";
			this.Text = "FrmCambiarClave";
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.Label label5;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.TextBox TxtClaveActual;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.TextBox TxtNuevaClave;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.TextBox TxtConfirmar;
		private System.Windows.Forms.Button BtnCambiar;
		private System.Windows.Forms.Button BtnCancelar;
	}
}