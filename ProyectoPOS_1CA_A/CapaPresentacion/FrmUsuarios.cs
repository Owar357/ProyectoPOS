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
	public partial class FrmUsuarios : Form
	{
		public FrmUsuarios()
		{
			InitializeComponent();
		}

		private void FrmUsuarios_Load(object sender, EventArgs e)
		{
			CargarUsuarios();
			CmbRol.Items.AddRange(new string[] { "Admin", "Cajero", "Mesero" });

		}

		private void CargarUsuarios()
		{
			DgvUsuarios.DataSource = UsuarioBLL.Listar().Select(u => new {
				u.IdUsuario,
				u.NombreUsuario,
				u.Rol,
				Estado = u.Estado ? "Activo" : "Inactivo"
			}).ToList();
		}

		private void BtnNuevo_Click(object sender, EventArgs e)
		{
			try
			{
				int id = UsuarioBLL.Insertar(TxtNombreUsuario.Text.Trim(), TxtClave.Text.Trim(),CmbRol.Text);
				MessageBox.Show("Usuario creado ID: " + id);
				Limpiar();
				CargarUsuarios();
			}
			catch (Exception ex)
			{
				MessageBox.Show("Error: " + ex.Message);
			}

		}

		private void BtnActualizar_Click(object sender, EventArgs e)
		{
			try
			{
				int id = int.Parse(TxtId.Text);
				bool estado = ChkEstado.Checked;
				bool ok = UsuarioBLL.Actualizar(id, TxtNombreUsuario.Text.Trim(), CmbRol.Text, estado);
				MessageBox.Show(ok ? "Actualizado" : "No se actualizó");
				CargarUsuarios();
				Limpiar();
			}
			catch (Exception ex)
			{
				MessageBox.Show("Error: " + ex.Message);
			}

		}

		private void BtnEliminar_Click(object sender, EventArgs e)
		{
			try
			{
				int id = int.Parse(TxtId.Text);
				var r = MessageBox.Show("¿Eliminar usuario?", "Confirmar", MessageBoxButtons.YesNo);
				if (r == DialogResult.Yes)
				{
					bool ok = UsuarioBLL.Eliminar(id);
					MessageBox.Show(ok ? "Eliminado" : "No eliminado");
					CargarUsuarios();
					Limpiar();
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Error: " + ex.Message);
			}

		}

		private void DgvUsuarios_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			if (e.RowIndex >= 0)
			{
				TxtId.Text = DgvUsuarios.Rows[e.RowIndex].Cells["IdUsuario"].Value.ToString();
				TxtNombreUsuario.Text = DgvUsuarios.Rows[e.RowIndex].Cells["NombreUsuario"].Value.ToString();
				CmbRol.Text = DgvUsuarios.Rows[e.RowIndex].Cells["Rol"].Value.ToString();
				ChkEstado.Checked = DgvUsuarios.Rows[e.RowIndex].Cells["Estado"].Value.ToString() == "Activo";
			}

		}

		private void Limpiar()
		{
			TxtId.Text = "";
			TxtNombreUsuario.Text = "";
			TxtClave.Text = "";
			CmbRol.SelectedIndex = -1;
			ChkEstado.Checked = false;
		}


		private void BtnRefrescar_Click(object sender, EventArgs e)
		{
			CargarUsuarios();

		}
	}
}
