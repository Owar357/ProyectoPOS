using ProyectoPOS_1CA_A.CapaEntidades;
using ProyectoPOS_1CA_A.CapaNegocio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProyectoPOS_1CA_A.CapaPresentacion
{
	public partial class FrmLogin : Form
	{
		public FrmLogin()
		{
			InitializeComponent();
		}

		private void BtnIngresar_Click(object sender, EventArgs e)
		{
			try
			{
				Usuario u = UsuarioBLL.Login(TxtUsuario.Text.Trim(), TxtClave.Text.Trim());

				if (u == null)
				{
					MessageBox.Show("Usuario o contraseña incorrectos.", "Acceso denegado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
					return;
				}

				// Guardar sesión
				SesionActual.IdUsuario = u.IdUsuario;
				SesionActual.NombreUsuario = u.NombreUsuario;
				SesionActual.Rol = u.Rol;

				// Abrir principal
				FrmMenuPrincipal main = new FrmMenuPrincipal();
				main.Show();
				this.Hide();
			}
			catch (Exception ex)
			{
				MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}

		}

		private void BtnSalir_Click(object sender, EventArgs e)
		{
			this.Close();	
		}
	}
}
