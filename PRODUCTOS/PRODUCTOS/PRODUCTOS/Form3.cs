/*
 * Creado por SharpDevelop.
 * Usuario: CC2_PC42
 * Fecha: 02/12/2026
 * Hora: 07:28 a. m.
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;
using System.Drawing;
using System.Windows.Forms;

namespace PRODUCTOS
{
	/// <summary>
	/// Description of Form3.
	/// </summary>
	public partial class Form3 : Form
	{
		public Form3()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}
		
		public string nombreProducto;
		public int cantidadProducto;
		public decimal precioProducto;
		
		void BtnAgregarnuevoClick(object sender, EventArgs e)
		{
			int cantidad;
		    decimal precio;
		
		    if (string.IsNullOrWhiteSpace(txtNombre.Text))
		    {
		        MessageBox.Show("Escribe el nombre del producto","Aviso",MessageBoxButtons.OK,MessageBoxIcon.Warning);
		        return;
		    }
		
		    if (!int.TryParse(txtCantidad.Text, out cantidad) || cantidad <= 0)
		    {
		        MessageBox.Show("Escribe una cantidad válida","Aviso",MessageBoxButtons.OK,MessageBoxIcon.Warning);
		        return;
		    }
		
		    if (!decimal.TryParse(txtPrecio.Text, out precio) || precio <= 0)
		    {
		        MessageBox.Show("Escribe un precio válido.","Aviso",MessageBoxButtons.OK,MessageBoxIcon.Warning);
		        return;
		    }
		
		    nombreProducto = txtNombre.Text.Trim();
		    cantidadProducto = cantidad;
		    precioProducto = precio;
		
		    this.DialogResult = DialogResult.OK;
		    this.Close();
		}
		
		void BtnCancelaciondeagregarClick(object sender, EventArgs e)
		{
			DialogResult res = MessageBox.Show(
        		"¿Estás seguro que quieres eliminar tu nuevo producto?","Confirmar eliminación",MessageBoxButtons.YesNo,MessageBoxIcon.Warning);

	    	if (res == DialogResult.Yes)
	    	{
	        	txtNombre.Text="";
	        	txtPrecio.Text="";
	        	txtCantidad.Text="";
	        	MessageBox.Show("Pedido eliminado.");
	        	return;
	    	}
	    	else if(res == DialogResult.No)
	    	{
	    		MessageBox.Show("Cancelacion exitosa","Cancelacion",MessageBoxButtons.OK,MessageBoxIcon.Information);
	    		return;
	    	}

		}
		
		void SalirToolStripMenuItemClick(object sender, EventArgs e)
		{
			Application.Exit();
		}
		
		void VolverToolStripMenuItemClick(object sender, EventArgs e)
		{
			Form2 f = new Form2();
		    f.Show();
		    this.Close();
		}
		
		void ClaveTextChanged(object sender, EventArgs e)
		{
			//No entendi lo de la clave profe :(
		}
	}
}
