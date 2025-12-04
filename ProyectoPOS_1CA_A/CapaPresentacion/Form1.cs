using ProyectoPOS_1CA_A.CapaEntidades;
using ProyectoPOS_1CA_A.CapaPresentacion;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProyectoPOS_1CA_A
{
	public partial class FrmMenuPrincipal : Form
	{
		public FrmMenuPrincipal()
		{
			InitializeComponent();
		}

		private void btnProductos_Click(object sender, EventArgs e)
		{
			//creo una instancia del formulario FrmProductos
			FrmProductos frm = new FrmProductos();
			//muestro el formulario
			frm.ShowDialog();
		}

		private void btnClientes_Click(object sender, EventArgs e)
		{
			Clientes formClientes = new Clientes();
			formClientes.ShowDialog();
		}

		private void FrmMenuPrincipal_Load(object sender, EventArgs e)
		{
			lblUsuario.Text = $"Usuario: {SesionActual.NombreUsuario} - Rol: {SesionActual.Rol}";


			/// Control básico por rol
			//Con este codigo deshabilitamos un botón de prueba para el usuario cajero, por ejemplo que no pueda Registrar Cliente(ojo esto es solo prueba)
			switch (SesionActual.Rol)
			{
				case "Admin":
					// todo habilitado
					break;
				case "Cajero":
					btnClientes.Enabled = false;
					BtnUsuarios.Enabled = false;
					break;
				default:
					btnClientes.Enabled = false;
					BtnUsuarios.Enabled = false;
					break;

			}
		}

		private void BtnUsuarios_Click(object sender, EventArgs e)
		{
        	FrmUsuarios frmUsuarios = new FrmUsuarios();
			frmUsuarios.ShowDialog();
		}

		private void cambiarClaveToolStripMenuItem_Click(object sender, EventArgs e)
		{
			FrmCambiarClave frm = new FrmCambiarClave();
			frm.ShowDialog();

		}

		private void btnSalir_Click(object sender, EventArgs e)
		{
			 this.Close();
			FrmLogin frmLogin = new FrmLogin();
			frmLogin.Show();
		}

		private void agregarCategoríaToolStripMenuItem_Click(object sender, EventArgs e)
		{
			FrmCategoria frm = new FrmCategoria();
			frm.ShowDialog();
		}

		private void btnCorteCaja_Click(object sender, EventArgs e)
		{
			FrmReporteVentas frm = new FrmReporteVentas();
			frm.ShowDialog();
		}
	}
}
