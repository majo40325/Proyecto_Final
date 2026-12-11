/*
 * Created by SharpDevelop.
 * User: CC2_PC45
 * Date: 08/12/2026
 * Time: 07:17 a. m.
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Data;
using System.Data.OleDb;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Proyecto_Final
{
	/// <summary>
	/// Description of MainForm.
	/// </summary>
	public partial class MainForm : Form
	{
		private string cadenaConexion=@"Provider=Microsoft.Jet.OleDB.4.0;Data Source=Usuarios.mdb;";
		public MainForm()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}
		
		void Button1Click(object sender, EventArgs e)
		{
			//1. Validar que los campos no estén vacios
			if(string.IsNullOrWhiteSpace(txtUsuario.Text) || string.IsNullOrWhiteSpace(txtContraseña.Text))
			{
			    MessageBox.Show("Por favor, ingresa Usuario y Contraseña.","Aviso",MessageBoxButtons.OK,MessageBoxIcon.Warning);
			    return;
			}
			//2.Conectar y consultar en Access
			using (OleDbConnection conn=new OleDbConnection(cadenaConexion))
			{
				try 
				{
					conn.Open();
					string query = "SELECT COUNT(*) FROM Usuarios WHERE Usuario=? AND Contraseña=?";
					
					using (OleDbCommand cmd=new OleDbCommand(query, conn))
					{
						//En OleDB el orden de los parametros debe coincidir con los signos ?
						cmd.Parameters.AddWithValue("@Usuario", txtUsuario.Text.Trim());
						cmd.Parameters.AddWithValue("@Contraseña", txtContraseña.Text.Trim());
						//ExecuteScalar devuelve el numero de coincidencias encontradas
						int coincidencias= Convert.ToInt32(cmd.ExecuteScalar());
						if(coincidencias > 0)
						{
							MessageBox.Show("¡Bienvenido al sistema, " + txtUsuario.Text +" !", "Acceso Correcto", MessageBoxButtons.OK, MessageBoxIcon.Information);
							
							//Abrir el siguiente formulario (frmUsuarios)
							frmUsuarios menu = new frmUsuarios();
							menu.Show();
							this.Hide();
						}
						else
						{
							MessageBox.Show("Usuario o contraseña incorrectos", "Error de Acceso", MessageBoxButtons.OK, MessageBoxIcon.Error);
						}
					}
				}
				catch (Exception ex)
				{
					MessageBox.Show("Error de conexión con la base de datos:\n" + ex.Message, "Error Crítico", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				}
			}
		}
		
		void Button2Click(object sender, EventArgs e)
		{
			frmCrud c = new frmCrud();
		    c.Show(this);			
		}
	}
}
