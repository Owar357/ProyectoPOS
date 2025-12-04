using ProyectoPOS_1CA_A.CapaDatos;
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
	public partial class FrmCambiarClave : Form
	{
		public FrmCambiarClave()
		{
			InitializeComponent();
		}

		private void BtnCambiar_Click(object sender, EventArgs e)
		{

			try
			{
				int id = SesionActual.IdUsuario;
				if (id == 0) throw new Exception("No hay sesión activa.");

				// Verificar clave actual
				var user = UsuarioDAL.Login(SesionActual.NombreUsuario, PruebaHash(TxtClaveActual.Text));
				if (user == null)
				{
					MessageBox.Show("La contraseña actual es incorrecta.");
					return;
				}

				if (TxtNuevaClave.Text != TxtConfirmar.Text)
				{
					MessageBox.Show("La nueva contraseña y su confirmación no coinciden.");
					return;
				}

				bool ok = UsuarioBLL.CambiarClave(id, TxtNuevaClave.Text);
				MessageBox.Show(ok ? "Contraseña actualizada." : "No se pudo actualizar.");
				if (ok) this.Close();
				SesionActual.Cerrar();
				FrmLogin frm = new FrmLogin();
				frm.ShowDialog();
			}
			catch (Exception ex)
			{
				MessageBox.Show("Error: " + ex.Message);
			}


		}

		private string PruebaHash(string pass)
		{
			return Seguridad.Hash_SHA256(pass);
		}

		private void BtnCancelar_Click(object sender, EventArgs e)
		{
			this.Close();
		}
	}
}
