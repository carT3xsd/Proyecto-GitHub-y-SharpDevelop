/*
 * Creado por SharpDevelop.
 * Usuario: oscar
 * Fecha: 01/12/2026
 * Hora: 07:48 a. m.
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;
using System.Drawing;
using System.Windows.Forms;

namespace PRODUCTOS
{
	/// <summary>
	/// Description of Form1.
	/// </summary>
	public partial class Form1 : Form
	{
		public Form1()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}
		
		void ProductosToolStripMenuItemClick(object sender, EventArgs e)
		{
			
		}
		
		void EliminarToolStripMenuItemClick(object sender, EventArgs e)
		{
			Form3 tercerFormulario = new Form3();
			tercerFormulario.Show();
		}
		
		void EnviarPedidoToolStripMenuItemClick(object sender, EventArgs e)
		{
			Form4 cuartoFormulario = new Form4();
			cuartoFormulario.Show();
		}
		
		void SalirToolStripMenuItemClick(object sender, EventArgs e)
		{
			Application.Exit();
		}
		
		void IrAProductosToolStripMenuItemClick(object sender, EventArgs e)
		{
			Form2 segundoFormulario = new Form2();
			segundoFormulario.Show();
		}
	}
}
