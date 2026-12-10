/*
 * Creado por SharpDevelop.
 * Usuario: ADMIN
 * Fecha: 09/12/2026
 * Hora: 07:39 p. m.
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Proyecto_Final
{
	/// <summary>
	/// Description of frmAcercaDe.
	/// </summary>
	public partial class frmAcercaDe : Form
	{
		public frmAcercaDe()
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
			this.Close();
			frmUsuarios Usuarios = new frmUsuarios();
			Usuarios.Focus();
		}
		
		void FrmAcercaDeLoad(object sender, EventArgs e)
		{
			
		}
	}
}
