/*
 * Creado por SharpDevelop.
 * Usuario: CC2_PC42
 * Fecha: 02/12/2026
 * Hora: 07:17 a. m.
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;
using System.Drawing;
using System.Windows.Forms;

namespace PRODUCTOS
{
	/// <summary>
	/// Description of Form2.
	/// </summary>
	public partial class Form2 : Form
	{
		public Form2()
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
			Form3 f = new Form3();
			f.Show();
			this.Hide();
		}
		
		void Button2Click(object sender, EventArgs e)
		{
			Form3 f = new Form3();
			f.Show();
			this.Hide();
		}
		
		void Button3Click(object sender, EventArgs e)
		{
    		DialogResult respuesta = MessageBox.Show(
        		"¿Estás seguro que quieres eliminar tu pedido?",
        		"Confirmar eliminación",
        		MessageBoxButtons.OKCancel,
       	 		MessageBoxIcon.Warning
    		);

    	if (respuesta == DialogResult.OK)
    	{
        	dataGridView1.Rows.Clear();
        	comboBox1.SelectedIndex = -1;
        	MessageBox.Show("Pedido eliminado.");
    	}


		}
		
		void ComboBox1SelectedIndexChanged(object sender, EventArgs e)
		{

    		if (comboBox1.SelectedIndex != -1 && comboBox1.SelectedItem != null)
    		{
        		string producto = comboBox1.SelectedItem.ToString();
        		int cantidad = 1;
       		    decimal precio = 0;

        
        		switch (producto)
        		{
            		case "Jabón corporal": precio = 35.00m; break;
            		case "Champú": precio = 65.00m; break;
            		case "Pasta dental": precio = 28.00m; break;
           		    case "Cepillo de dientes": precio = 25.00m; break;
            		case "Desodorante": precio = 48.00m; break;
            		case "Papel higiénico": precio = 55.00m; break;
           		    default: precio = 20.00m; break; 
        		}
        		
        		dataGridView1.Rows.Add(producto, cantidad, precio);
    		}
		


		}
	}
}
