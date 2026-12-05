/*
 * Creado por SharpDevelop.
 * Usuario: CC2_PC42
 * Fecha: 02/12/2026
 * Hora: 07:28 a. m.
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
namespace PRODUCTOS
{
	partial class Form3
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		
		/// <summary>
		/// Disposes resources used by the form.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing) {
				if (components != null) {
					components.Dispose();
				}
			}
			base.Dispose(disposing);
		}
		
		/// <summary>
		/// This method is required for Windows Forms designer support.
		/// Do not change the method contents inside the source code editor. The Forms designer might
		/// not be able to load this method if it was changed manually.
		/// </summary>
		private void InitializeComponent()
		{
			this.label1 = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.label3 = new System.Windows.Forms.Label();
			this.Clave = new System.Windows.Forms.TextBox();
			this.txtNombre = new System.Windows.Forms.TextBox();
			this.txtPrecio = new System.Windows.Forms.TextBox();
			this.btnAgregarnuevo = new System.Windows.Forms.Button();
			this.btnCancelaciondeagregar = new System.Windows.Forms.Button();
			this.menuStrip1 = new System.Windows.Forms.MenuStrip();
			this.menuToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.volverToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.salirToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.txtCantidad = new System.Windows.Forms.TextBox();
			this.label4 = new System.Windows.Forms.Label();
			this.menuStrip1.SuspendLayout();
			this.SuspendLayout();
			// 
			// label1
			// 
			this.label1.Location = new System.Drawing.Point(34, 39);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(100, 23);
			this.label1.TabIndex = 0;
			this.label1.Text = "Clave:";
			this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			// 
			// label2
			// 
			this.label2.Location = new System.Drawing.Point(34, 89);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(100, 23);
			this.label2.TabIndex = 1;
			this.label2.Text = "Nombre: ";
			this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			// 
			// label3
			// 
			this.label3.Location = new System.Drawing.Point(34, 141);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(100, 23);
			this.label3.TabIndex = 2;
			this.label3.Text = "Precio:";
			this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			// 
			// Clave
			// 
			this.Clave.Location = new System.Drawing.Point(173, 39);
			this.Clave.Name = "Clave";
			this.Clave.ReadOnly = true;
			this.Clave.Size = new System.Drawing.Size(107, 22);
			this.Clave.TabIndex = 3;
			this.Clave.TextChanged += new System.EventHandler(this.ClaveTextChanged);
			// 
			// txtNombre
			// 
			this.txtNombre.Location = new System.Drawing.Point(173, 90);
			this.txtNombre.Name = "txtNombre";
			this.txtNombre.Size = new System.Drawing.Size(241, 22);
			this.txtNombre.TabIndex = 4;
			// 
			// txtPrecio
			// 
			this.txtPrecio.Location = new System.Drawing.Point(173, 142);
			this.txtPrecio.Name = "txtPrecio";
			this.txtPrecio.Size = new System.Drawing.Size(107, 22);
			this.txtPrecio.TabIndex = 5;
			// 
			// btnAgregarnuevo
			// 
			this.btnAgregarnuevo.Location = new System.Drawing.Point(61, 271);
			this.btnAgregarnuevo.Name = "btnAgregarnuevo";
			this.btnAgregarnuevo.Size = new System.Drawing.Size(132, 51);
			this.btnAgregarnuevo.TabIndex = 6;
			this.btnAgregarnuevo.Text = "Agregar";
			this.btnAgregarnuevo.UseVisualStyleBackColor = true;
			this.btnAgregarnuevo.Click += new System.EventHandler(this.BtnAgregarnuevoClick);
			// 
			// btnCancelaciondeagregar
			// 
			this.btnCancelaciondeagregar.Location = new System.Drawing.Point(239, 271);
			this.btnCancelaciondeagregar.Name = "btnCancelaciondeagregar";
			this.btnCancelaciondeagregar.Size = new System.Drawing.Size(132, 51);
			this.btnCancelaciondeagregar.TabIndex = 7;
			this.btnCancelaciondeagregar.Text = "Cancelar";
			this.btnCancelaciondeagregar.UseVisualStyleBackColor = true;
			this.btnCancelaciondeagregar.Click += new System.EventHandler(this.BtnCancelaciondeagregarClick);
			// 
			// menuStrip1
			// 
			this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
									this.menuToolStripMenuItem,
									this.salirToolStripMenuItem});
			this.menuStrip1.Location = new System.Drawing.Point(0, 0);
			this.menuStrip1.Name = "menuStrip1";
			this.menuStrip1.Size = new System.Drawing.Size(469, 28);
			this.menuStrip1.TabIndex = 8;
			this.menuStrip1.Text = "menuStrip1";
			// 
			// menuToolStripMenuItem
			// 
			this.menuToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
									this.volverToolStripMenuItem});
			this.menuToolStripMenuItem.Name = "menuToolStripMenuItem";
			this.menuToolStripMenuItem.Size = new System.Drawing.Size(58, 24);
			this.menuToolStripMenuItem.Text = "Menu";
			// 
			// volverToolStripMenuItem
			// 
			this.volverToolStripMenuItem.Name = "volverToolStripMenuItem";
			this.volverToolStripMenuItem.Size = new System.Drawing.Size(119, 24);
			this.volverToolStripMenuItem.Text = "Volver";
			this.volverToolStripMenuItem.Click += new System.EventHandler(this.VolverToolStripMenuItemClick);
			// 
			// salirToolStripMenuItem
			// 
			this.salirToolStripMenuItem.Name = "salirToolStripMenuItem";
			this.salirToolStripMenuItem.Size = new System.Drawing.Size(50, 24);
			this.salirToolStripMenuItem.Text = "Salir";
			this.salirToolStripMenuItem.Click += new System.EventHandler(this.SalirToolStripMenuItemClick);
			// 
			// txtCantidad
			// 
			this.txtCantidad.Location = new System.Drawing.Point(173, 197);
			this.txtCantidad.Name = "txtCantidad";
			this.txtCantidad.Size = new System.Drawing.Size(107, 22);
			this.txtCantidad.TabIndex = 9;
			// 
			// label4
			// 
			this.label4.Location = new System.Drawing.Point(34, 196);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(100, 23);
			this.label4.TabIndex = 10;
			this.label4.Text = "Cantidad:";
			this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			// 
			// Form3
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(469, 349);
			this.Controls.Add(this.label4);
			this.Controls.Add(this.txtCantidad);
			this.Controls.Add(this.btnCancelaciondeagregar);
			this.Controls.Add(this.btnAgregarnuevo);
			this.Controls.Add(this.txtPrecio);
			this.Controls.Add(this.txtNombre);
			this.Controls.Add(this.Clave);
			this.Controls.Add(this.label3);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.label1);
			this.Controls.Add(this.menuStrip1);
			this.MainMenuStrip = this.menuStrip1;
			this.Name = "Form3";
			this.Text = "Agregar producto";
			this.menuStrip1.ResumeLayout(false);
			this.menuStrip1.PerformLayout();
			this.ResumeLayout(false);
			this.PerformLayout();
		}
		private System.Windows.Forms.Label label4;
		private System.Windows.Forms.TextBox txtCantidad;
		private System.Windows.Forms.ToolStripMenuItem salirToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem volverToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem menuToolStripMenuItem;
		private System.Windows.Forms.MenuStrip menuStrip1;
		private System.Windows.Forms.Button btnCancelaciondeagregar;
		private System.Windows.Forms.Button btnAgregarnuevo;
		private System.Windows.Forms.TextBox txtPrecio;
		private System.Windows.Forms.TextBox txtNombre;
		private System.Windows.Forms.TextBox Clave;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.Label label1;
	}
}
