/*
 * Creado por SharpDevelop.
 * Usuario: CC2_PC42
 * Fecha: 02/12/2026
 * Hora: 07:17 a. m.
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
namespace PRODUCTOS
{
	partial class Form2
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
			this.dataGridView1 = new System.Windows.Forms.DataGridView();
			this.producto = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.cantidad = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.precio = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.comboBox1 = new System.Windows.Forms.ComboBox();
			this.btnAgregarProducto = new System.Windows.Forms.Button();
			this.btnEliminarProducto = new System.Windows.Forms.Button();
			this.btnEliminarPedido = new System.Windows.Forms.Button();
			this.menuStrip1 = new System.Windows.Forms.MenuStrip();
			this.menuToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.volverToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.salirToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
			this.menuStrip1.SuspendLayout();
			this.SuspendLayout();
			// 
			// dataGridView1
			// 
			this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
									this.producto,
									this.cantidad,
									this.precio});
			this.dataGridView1.Location = new System.Drawing.Point(36, 127);
			this.dataGridView1.Margin = new System.Windows.Forms.Padding(4);
			this.dataGridView1.Name = "dataGridView1";
			this.dataGridView1.Size = new System.Drawing.Size(436, 225);
			this.dataGridView1.TabIndex = 0;
			// 
			// producto
			// 
			this.producto.HeaderText = "Producto";
			this.producto.Name = "producto";
			// 
			// cantidad
			// 
			this.cantidad.HeaderText = "Cantidad";
			this.cantidad.Name = "cantidad";
			// 
			// precio
			// 
			this.precio.HeaderText = "Precio";
			this.precio.Name = "precio";
			// 
			// comboBox1
			// 
			this.comboBox1.FormattingEnabled = true;
			this.comboBox1.ItemHeight = 16;
			this.comboBox1.Items.AddRange(new object[] {
									"Jabón corporal",
									"Gel de baño",
									"Champú",
									"Acondicionador",
									"Pasta dental",
									"Cepillo de dientes",
									"Hilo dental",
									"Enjuague bucal",
									"Desodorante",
									"Antitranspirante",
									"Jabón facial",
									"Crema hidratante",
									"Protector solar",
									"Bálsamo labial",
									"Papel higiénico"});
			this.comboBox1.Location = new System.Drawing.Point(36, 75);
			this.comboBox1.Margin = new System.Windows.Forms.Padding(4);
			this.comboBox1.Name = "comboBox1";
			this.comboBox1.Size = new System.Drawing.Size(433, 24);
			this.comboBox1.TabIndex = 1;
			this.comboBox1.SelectedIndexChanged += new System.EventHandler(this.ComboBox1SelectedIndexChanged);
			// 
			// btnAgregarProducto
			// 
			this.btnAgregarProducto.Location = new System.Drawing.Point(36, 380);
			this.btnAgregarProducto.Margin = new System.Windows.Forms.Padding(4);
			this.btnAgregarProducto.Name = "btnAgregarProducto";
			this.btnAgregarProducto.Size = new System.Drawing.Size(124, 58);
			this.btnAgregarProducto.TabIndex = 2;
			this.btnAgregarProducto.Text = "Agregar producto";
			this.btnAgregarProducto.UseVisualStyleBackColor = true;
			this.btnAgregarProducto.Click += new System.EventHandler(this.Button1Click);
			// 
			// btnEliminarProducto
			// 
			this.btnEliminarProducto.Location = new System.Drawing.Point(190, 380);
			this.btnEliminarProducto.Margin = new System.Windows.Forms.Padding(4);
			this.btnEliminarProducto.Name = "btnEliminarProducto";
			this.btnEliminarProducto.Size = new System.Drawing.Size(124, 58);
			this.btnEliminarProducto.TabIndex = 3;
			this.btnEliminarProducto.Text = "Eliminar producto";
			this.btnEliminarProducto.UseVisualStyleBackColor = true;
			this.btnEliminarProducto.Click += new System.EventHandler(this.Button2Click);
			// 
			// btnEliminarPedido
			// 
			this.btnEliminarPedido.Location = new System.Drawing.Point(348, 380);
			this.btnEliminarPedido.Margin = new System.Windows.Forms.Padding(4);
			this.btnEliminarPedido.Name = "btnEliminarPedido";
			this.btnEliminarPedido.Size = new System.Drawing.Size(124, 58);
			this.btnEliminarPedido.TabIndex = 4;
			this.btnEliminarPedido.Text = "Eliminar pedido";
			this.btnEliminarPedido.UseVisualStyleBackColor = true;
			this.btnEliminarPedido.Click += new System.EventHandler(this.Button3Click);
			// 
			// menuStrip1
			// 
			this.menuStrip1.BackColor = System.Drawing.SystemColors.ActiveCaption;
			this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
									this.menuToolStripMenuItem,
									this.salirToolStripMenuItem});
			this.menuStrip1.Location = new System.Drawing.Point(0, 0);
			this.menuStrip1.Name = "menuStrip1";
			this.menuStrip1.Size = new System.Drawing.Size(499, 28);
			this.menuStrip1.TabIndex = 5;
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
			this.volverToolStripMenuItem.Size = new System.Drawing.Size(152, 24);
			this.volverToolStripMenuItem.Text = "Volver ";
			this.volverToolStripMenuItem.Click += new System.EventHandler(this.VolverToolStripMenuItemClick);
			// 
			// salirToolStripMenuItem
			// 
			this.salirToolStripMenuItem.Name = "salirToolStripMenuItem";
			this.salirToolStripMenuItem.Size = new System.Drawing.Size(50, 24);
			this.salirToolStripMenuItem.Text = "Salir";
			this.salirToolStripMenuItem.Click += new System.EventHandler(this.SalirToolStripMenuItemClick);
			// 
			// Form2
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
			this.ClientSize = new System.Drawing.Size(499, 462);
			this.Controls.Add(this.btnEliminarPedido);
			this.Controls.Add(this.btnEliminarProducto);
			this.Controls.Add(this.btnAgregarProducto);
			this.Controls.Add(this.comboBox1);
			this.Controls.Add(this.dataGridView1);
			this.Controls.Add(this.menuStrip1);
			this.ForeColor = System.Drawing.SystemColors.ControlText;
			this.MainMenuStrip = this.menuStrip1;
			this.Margin = new System.Windows.Forms.Padding(4);
			this.Name = "Form2";
			this.Text = "Menu seleccion de productos";
			((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
			this.menuStrip1.ResumeLayout(false);
			this.menuStrip1.PerformLayout();
			this.ResumeLayout(false);
			this.PerformLayout();
		}
		private System.Windows.Forms.ToolStripMenuItem salirToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem volverToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem menuToolStripMenuItem;
		private System.Windows.Forms.MenuStrip menuStrip1;
		private System.Windows.Forms.DataGridViewTextBoxColumn precio;
		private System.Windows.Forms.DataGridViewTextBoxColumn cantidad;
		private System.Windows.Forms.DataGridViewTextBoxColumn producto;
		private System.Windows.Forms.Button btnEliminarPedido;
		private System.Windows.Forms.Button btnEliminarProducto;
		private System.Windows.Forms.Button btnAgregarProducto;
		private System.Windows.Forms.ComboBox comboBox1;
		private System.Windows.Forms.DataGridView dataGridView1;
	}
}
