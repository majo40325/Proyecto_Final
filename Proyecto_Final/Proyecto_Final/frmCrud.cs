/*
 * Creado por SharpDevelop.
 * Usuario: aland
 * Fecha: 09/12/2026
 * Hora: 06:06 p. m.
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Windows.Forms;

namespace Proyecto_Final
{
	/// <summary>
	/// Description of frmCrud.
	/// </summary>
	public partial class frmCrud : Form
	{
		private string cadenaConexion = @"Provider=Microsoft.Jet.OleDB.4.0;Data Source=Usuarios.mdb;";
		public frmCrud()
		{
			InitializeComponent();
			this.Text="Alumnos";
			CargarDatos();
		}
		
		void BtnCerrarClick(object sender, EventArgs e)
		{
			this.Close();
			frmUsuarios Usuarios = new frmUsuarios();
			Usuarios.Focus();
		}
		
		private void CargarDatos()
		{
			using (OleDbConnection conn= new OleDbConnection(cadenaConexion))
			       {
			       	try {
			       		conn.Open();
			       		string query = "SELECT IdGestion, Nombre, Apellido, Edad, Semestre, Especialidad FROM TablaPrincipal";
			       		OleDbDataAdapter da = new OleDbDataAdapter(query, conn);
			       		DataTable dt = new DataTable();
			       		da.Fill(dt);
			       		dgvAlumnos.DataSource = dt;
						}
					catch (Exception ex)
	   					  {
		       			  MessageBox.Show("Error al cargar datos:\n"+ex.Message,"Error",MessageBoxButtons.OK,MessageBoxIcon.Error);
					      }
					}
		}
		
		private void LimpiarCampos()
		{
			txtBuscar.Clear();
			txtApellido.Clear();
			txtEspecialidad.Clear();
			txtSemestre.Clear();
			txtEdad.Clear();
			txtNombre.Clear();
			txtNombre.Focus();
		}
	
		void BtnRegistrarClick(object sender, EventArgs e)
		{
			if(string.IsNullOrWhiteSpace(txtNombre.Text) || string.IsNullOrWhiteSpace(txtApellido.Text) || string.IsNullOrWhiteSpace(txtEdad.Text) || string.IsNullOrWhiteSpace(txtSemestre.Text) || string.IsNullOrWhiteSpace(txtEspecialidad.Text))
			  {
				MessageBox.Show("Rellena todos los campos con la información requerida.","Campos vacíos",MessageBoxButtons.OK,MessageBoxIcon.Warning);
				return;
			  }
			
			int numero;
			if (!int.TryParse(txtEdad.Text, out numero) || !int.TryParse(txtSemestre.Text, out numero))
			    {
			        MessageBox.Show("Debes ingresar un número válido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			    }
			
			using (OleDbConnection conn = new OleDbConnection(cadenaConexion))
				   	{
						try {
							conn.Open();
							string query = "INSERT INTO TablaPrincipal (Nombre, Apellido, Edad, Semestre, Especialidad) Values (?, ?, ? ,? ,?)";
							using ( OleDbCommand cmd = new OleDbCommand(query, conn))
							      {
							       	cmd.Parameters.AddWithValue("@Nombre", txtNombre.Text.Trim());
							       	cmd.Parameters.AddWithValue("@Apellido", txtApellido.Text.Trim());
							       	cmd.Parameters.AddWithValue("@Edad", txtEdad.Text.Trim());
							       	cmd.Parameters.AddWithValue("@Semestre", txtSemestre.Text.Trim());
							       	cmd.Parameters.AddWithValue("@Especialidad", txtEspecialidad.Text.Trim());
							       	cmd.ExecuteNonQuery();
							       	MessageBox.Show("Alumno registrado correctamente","Exito",MessageBoxButtons.OK,MessageBoxIcon.Information);
							       	LimpiarCampos();
							      	CargarDatos();
							      }
							}
						catch (Exception ex)
		   					  {
			       			  MessageBox.Show("Error al guardar datos:\n"+ex.Message,"Error",MessageBoxButtons.OK,MessageBoxIcon.Error);
						      }
							
					}			
		}
		
		void BtnEditarClick(object sender, EventArgs e)
		{
			if(string.IsNullOrWhiteSpace(txtBuscar.Text))
     		  {
				MessageBox.Show("Selecciona el usuario que quieras editar.","Aviso",MessageBoxButtons.OK,MessageBoxIcon.Warning);
				return;
			  }
			
			using (OleDbConnection conn = new OleDbConnection(cadenaConexion))
				   	{
						try {
							conn.Open();
							string query = "UPDATE TablaPrincipal SET Nombre = ?, Apellido = ?, Edad = ?, Semestre = ?, Especialidad = ?, WHERE IdGestion = ?";
							using ( OleDbCommand cmd = new OleDbCommand(query, conn))
							      {
							       	cmd.Parameters.AddWithValue("@Nombre", txtNombre.Text.Trim());
							       	cmd.Parameters.AddWithValue("@Apellido", txtApellido.Text.Trim());
							       	cmd.Parameters.AddWithValue("@Edad", txtEdad.Text.Trim());
							       	cmd.Parameters.AddWithValue("@Semestre", txtSemestre.Text.Trim());
							       	cmd.Parameters.AddWithValue("@Especialidad", txtEspecialidad.Text.Trim());
							       	cmd.Parameters.AddWithValue("@Id", Convert.ToInt32(txtBuscar.Text));
							       	cmd.ExecuteNonQuery();
							       	MessageBox.Show("Usuario actualizado correctamente","Exito",MessageBoxButtons.OK,MessageBoxIcon.Information);
							       	LimpiarCampos();
							      	CargarDatos();
							      }
							}
						catch (Exception ex)
		   					  {
			       			  MessageBox.Show("Error al actualizar datos:\n"+ex.Message,"Error",MessageBoxButtons.OK,MessageBoxIcon.Error);
						      }
							
					}			
		}
		
		void BtnEliminarClick(object sender, EventArgs e)
		{
			if(string.IsNullOrWhiteSpace(txtBuscar.Text))
				{
					MessageBox.Show("Selecciona un alumno de la tabla primero","Aviso",MessageBoxButtons.OK,MessageBoxIcon.Warning);
					return;
				}
			
		   DialogResult confirmacion = MessageBox.Show("¿Segur@ de que quieres eliminar este usuario?","Advertencia",MessageBoxButtons.YesNo,MessageBoxIcon.Question);
		   if (confirmacion == DialogResult.No)
		   		return;
		   using ( OleDbConnection conn = new OleDbConnection(cadenaConexion))
				  {
				  	try{
				   	    conn.Open();
				   	    string query = "DELETE FROM TablaPrincipal WHERE IdGestion = ?";
				   	    using (OleDbCommand cmd = new OleDbCommand(query, conn))
						   	    {
						   	    	cmd.Parameters.AddWithValue("@Id", Convert.ToInt32(txtBuscar.Text));
						   	    	cmd.ExecuteNonQuery();
						   	    	MessageBox.Show("Usuario eleminado","Exito",MessageBoxButtons.OK,MessageBoxIcon.Information);
						   	    	LimpiarCampos();
						   	    	CargarDatos();
						   	    }
						}catch (Exception ex)
		   					{
			       			  MessageBox.Show("Error al eliminar:\n"+ex.Message,"Error",MessageBoxButtons.OK,MessageBoxIcon.Error);
		   					}
			   	   } 		
		}
		
		void DgvAlumnosCellClick(object sender, DataGridViewCellEventArgs e)
		{
			if (e.RowIndex >= 0)
				{
					DataGridViewRow fila = dgvAlumnos.Rows[e.RowIndex];
				    txtBuscar.Text = fila.Cells["IdGestion"].Value.ToString();
				    txtNombre.Text = fila.Cells["Nombre"].Value.ToString();
				    txtApellido.Text = fila.Cells["Apellido"].Value.ToString();
				    txtSemestre.Text = fila.Cells["Semestre"].Value.ToString();
				    txtEspecialidad.Text = fila.Cells["Especialidad"].Value.ToString();
				    txtEdad.Text = fila.Cells["Edad"].Value.ToString();
				}
		}
		
		void BtnSalirClick(object sender, EventArgs e)
		{
			Application.Exit();	
		}
		
		void BtnBuscarClick(object sender, EventArgs e)
		{
		    string idBuscar = txtBuscar.Text;
		    dgvAlumnos.ClearSelection();
		    foreach (DataGridViewRow fila in dgvAlumnos.Rows)
		    {
		        if (fila.Cells["IdGestion"].Value.ToString() == idBuscar)
		        {
		            fila.Selected = true;
		            dgvAlumnos.CurrentCell = fila.Cells["IdGestion"];
		            dgvAlumnos.FirstDisplayedScrollingRowIndex = fila.Index;
		            MessageBox.Show("Usuario encontrado", "Exito", MessageBoxButtons.OK);
		            return;
		        }
		    }
		    MessageBox.Show("No se encontró ningún alumno con ese id.");			
		}
	}
}
