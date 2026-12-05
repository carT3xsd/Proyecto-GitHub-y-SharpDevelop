/*
 * Creado por SharpDevelop.
 * Usuario: oscar
 * Fecha: 01/12/2026
 * Hora: 07:38 a. m.
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace PRODUCTOS
{
	/// <summary>
	/// Description of MainForm.
	/// </summary>
	public partial class MainForm : Form
	{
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
		
		void BtnIngresarClick(object sender, EventArgs e)
		{
			if(txtContraseña.Text != "1234" && txtUsuario.Text != "Admin")
			{
				MessageBox.Show("Contrasaña incorrecta");
			}
			else if(txtContraseña.Text == "1234" && txtUsuario.Text == "Admin")
			{
				Form1 f = new Form1();
				f.Show();
				this.Hide();
			}
		}
	}
}
