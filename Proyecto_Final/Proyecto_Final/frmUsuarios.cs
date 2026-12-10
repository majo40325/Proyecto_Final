/*
 * Created by SharpDevelop.
 * User: CC2_PC45
 * Date: 08/12/2026
 * Time: 07:34 a. m.
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Proyecto_Final
{
	/// <summary>
	/// Description of frmUsuarios.
	/// </summary>
	public partial class frmUsuarios : Form
	{
		public frmUsuarios()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}
		
		void ToolStripButton4Click(object sender, EventArgs e)
		{
			Application.Exit();
		}
		
		void ToolStripButton3Click(object sender, EventArgs e)
		{
	   		 if (MessageBox.Show("¿Deseas cerrar sesión?", "Cerrar Sesión",
	        MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
  	  	{
	        this.Hide();
	        MainForm login = new MainForm();
	        login.ShowDialog();
	        this.Close();
		}
		}
		
		void ToolStripButton2Click(object sender, EventArgs e)
		{
		    foreach (Form frm in Application.OpenForms)
		    {
		        if (frm is frmAcercaDe)
		        {
		            if (frm.WindowState == FormWindowState.Minimized)
		                frm.WindowState = FormWindowState.Normal;
		            
		            frm.BringToFront();
		            frm.Activate();
		            return;
		        }
		    }
		    
		    frmAcercaDe k = new frmAcercaDe();
		    k.Show(this);
		}
		
		void ToolStripButton1Click(object sender, EventArgs e)
		{
		    foreach (Form frm in Application.OpenForms)
		    {
		        if (frm is frmCrud)
		        {
		            if (frm.WindowState == FormWindowState.Minimized)
		                frm.WindowState = FormWindowState.Normal;
		            
		            frm.BringToFront();
		            frm.Activate();
		            return;
		        }
		    }

		    frmCrud c = new frmCrud();
		    c.Show(this);
		}
	}
}
