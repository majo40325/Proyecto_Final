/*
 * Creado por SharpDevelop.
 * Usuario: aland
 * Fecha: 09/12/2026
 * Hora: 04:50 p. m.
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Proyecto_Final
{
	/// <summary>
	/// Description of frm.
	/// </summary>
	public partial class frm : Form
	{
		public frm()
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
			this.Hide();
			frmUsuarios n = new frmUsuarios();
			n.Show();
		}
	}
}
