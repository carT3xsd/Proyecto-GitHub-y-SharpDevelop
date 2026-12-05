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
		    Form3 frm = new Form3();
		    frm.ShowDialog();
		
		    if (!string.IsNullOrWhiteSpace(frm.nombreProducto))
		    {
		        foreach (DataGridViewRow fila in dataGridView1.Rows)
		        {
		            if (fila.Cells[0].Value != null && fila.Cells[0].Value.ToString() == frm.nombreProducto)
		            {
		                int cantidadActual = Convert.ToInt32(fila.Cells[1].Value);
		                int nuevaCantidad = cantidadActual + frm.cantidadProducto;
		
		                fila.Cells[1].Value = nuevaCantidad;
		                fila.Cells[2].Value = nuevaCantidad * frm.precioProducto;
		                frm.Close();
		                return;
		            }
		        }
		
		        dataGridView1.Rows.Add(frm.nombreProducto,frm.cantidadProducto,frm.cantidadProducto * frm.precioProducto);
		    }
		    frm.Close();
		}
		
		void Button2Click(object sender, EventArgs e)
		{
			if (dataGridView1.CurrentRow == null || dataGridView1.CurrentRow.IsNewRow)
		    {
		        MessageBox.Show("Selecciona un producto de la tabla para eliminar.","Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
		        return;
		    }
		
		    DialogResult respuesta = MessageBox.Show("¿Estás seguro que quieres eliminar este producto?","Confirmar eliminación",MessageBoxButtons.YesNo,MessageBoxIcon.Warning);
		
		    if (respuesta == DialogResult.Yes)
		    {
		        dataGridView1.Rows.Remove(dataGridView1.CurrentRow);
		        MessageBox.Show("Producto eliminado", "Confirmación",MessageBoxButtons.OK,MessageBoxIcon.Information);
		        return;
		    }
		    else if (respuesta == DialogResult.No)
		    {
		        MessageBox.Show("Cancelar eliminación","Cancelado", MessageBoxButtons.OK,MessageBoxIcon.Information);
		        return;
		    }
		}
		
		void Button3Click(object sender, EventArgs e)
		{
    		DialogResult respuesta = MessageBox.Show(
        		"¿Estás seguro que quieres eliminar tu producto?","Confirmar eliminación",MessageBoxButtons.YesNo,MessageBoxIcon.Warning);

	    	if (respuesta == DialogResult.Yes)
	    	{
	        	dataGridView1.Rows.Clear();
	        	comboBox1.SelectedIndex = -1;
	        	MessageBox.Show("Producto eliminado","Confirmacion",MessageBoxButtons.OK,MessageBoxIcon.Information);
	        	return;
	    	}
	    	else if(respuesta == DialogResult.No)
	    	{
	    		MessageBox.Show("Cancelar eliminacion","Cancelado",MessageBoxButtons.OK,MessageBoxIcon.Information);
	    		return;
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
		
		        foreach (DataGridViewRow fila in dataGridView1.Rows)
		        {
		            if (fila.IsNewRow) continue;
		
		            if (fila.Cells[0].Value != null && fila.Cells[0].Value.ToString() == producto)
		            {
		                int cantidadActual = Convert.ToInt32(fila.Cells[1].Value);
		                int nuevaCantidad = cantidadActual + cantidad;
		
		                fila.Cells[1].Value = nuevaCantidad;
		                fila.Cells[2].Value = (nuevaCantidad * precio).ToString("0.00");
		                return;
		            }
		        }
		
		        dataGridView1.Rows.Add(producto, cantidad, precio.ToString("0.00"));
		    }
		}
		
		void VolverToolStripMenuItemClick(object sender, EventArgs e)
		{
			Form1 f = new Form1();
		    f.Show();
		    this.Close();
		}
		
		void SalirToolStripMenuItemClick(object sender, EventArgs e)
		{
			Application.Exit();
		}
	}
}
