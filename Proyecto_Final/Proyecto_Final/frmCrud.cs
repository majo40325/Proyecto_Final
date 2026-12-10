/*
 * Creado por SharpDevelop.
 * Usuario: aland
 * Fecha: 09/12/2026
 * Hora: 06:06 p. m.
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Proyecto_Final
{
	/// <summary>
	/// Description of frmCrud.
	/// </summary>
	public partial class frmCrud : Form
	{
		public frmCrud()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}
		
		void BtnCerrarClick(object sender, EventArgs e)
		{
			this.Close();
			frmUsuarios Usuarios = new frmUsuarios();
			Usuarios.Focus();
		}
	}
}
