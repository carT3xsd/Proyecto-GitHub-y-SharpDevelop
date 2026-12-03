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
	partial class Form4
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
			this.btnguardar = new System.Windows.Forms.Button();
			this.btncancelar = new System.Windows.Forms.Button();
			this.lblclave = new System.Windows.Forms.Label();
			this.lblnombre = new System.Windows.Forms.Label();
			this.lblprecio = new System.Windows.Forms.Label();
			this.txtClave = new System.Windows.Forms.TextBox();
			this.txtNombre = new System.Windows.Forms.TextBox();
			this.txtPrecio = new System.Windows.Forms.TextBox();
			this.SuspendLayout();
			// 
			// btnguardar
			// 
			this.btnguardar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
			this.btnguardar.Location = new System.Drawing.Point(39, 191);
			this.btnguardar.Name = "btnguardar";
			this.btnguardar.Size = new System.Drawing.Size(75, 33);
			this.btnguardar.TabIndex = 0;
			this.btnguardar.Text = "Guardar";
			this.btnguardar.UseVisualStyleBackColor = false;
			// 
			// btncancelar
			// 
			this.btncancelar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
			this.btncancelar.Location = new System.Drawing.Point(159, 191);
			this.btncancelar.Name = "btncancelar";
			this.btncancelar.Size = new System.Drawing.Size(75, 33);
			this.btncancelar.TabIndex = 1;
			this.btncancelar.Text = "Cancelar";
			this.btncancelar.UseVisualStyleBackColor = false;
			// 
			// lblclave
			// 
			this.lblclave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
			this.lblclave.Location = new System.Drawing.Point(13, 13);
			this.lblclave.Name = "lblclave";
			this.lblclave.Size = new System.Drawing.Size(100, 23);
			this.lblclave.TabIndex = 2;
			this.lblclave.Text = "Clave:";
			//this.lblclave.Click += new System.EventHandler(this.LblclaveClick);
			// 
			// lblnombre
			// 
			this.lblnombre.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
			this.lblnombre.Location = new System.Drawing.Point(12, 52);
			this.lblnombre.Name = "lblnombre";
			this.lblnombre.Size = new System.Drawing.Size(100, 23);
			this.lblnombre.TabIndex = 3;
			this.lblnombre.Text = "Nombre:";
			// 
			// lblprecio
			// 
			this.lblprecio.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
			this.lblprecio.Location = new System.Drawing.Point(13, 95);
			this.lblprecio.Name = "lblprecio";
			this.lblprecio.Size = new System.Drawing.Size(100, 23);
			this.lblprecio.TabIndex = 4;
			this.lblprecio.Text = "Precio:";
			// 
			// txtClave
			// 
			this.txtClave.Location = new System.Drawing.Point(134, 16);
			this.txtClave.Name = "txtClave";
			this.txtClave.Size = new System.Drawing.Size(123, 20);
			this.txtClave.TabIndex = 5;
			// 
			// txtNombre
			// 
			this.txtNombre.Location = new System.Drawing.Point(134, 54);
			this.txtNombre.Name = "txtNombre";
			this.txtNombre.Size = new System.Drawing.Size(123, 20);
			this.txtNombre.TabIndex = 6;
			// 
			// txtPrecio
			// 
			this.txtPrecio.Location = new System.Drawing.Point(134, 95);
			this.txtPrecio.Name = "txtPrecio";
			this.txtPrecio.Size = new System.Drawing.Size(123, 20);
			this.txtPrecio.TabIndex = 7;
			// 
			// Form4
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
			this.ClientSize = new System.Drawing.Size(284, 261);
			this.Controls.Add(this.txtPrecio);
			this.Controls.Add(this.txtNombre);
			this.Controls.Add(this.txtClave);
			this.Controls.Add(this.lblprecio);
			this.Controls.Add(this.lblnombre);
			this.Controls.Add(this.lblclave);
			this.Controls.Add(this.btncancelar);
			this.Controls.Add(this.btnguardar);
			this.Name = "Form4";
			this.Text = "Form4";
			this.ResumeLayout(false);
			this.PerformLayout();
		}
		private System.Windows.Forms.TextBox txtPrecio;
		private System.Windows.Forms.TextBox txtNombre;
		private System.Windows.Forms.TextBox txtClave;
		private System.Windows.Forms.Label lblprecio;
		private System.Windows.Forms.Label lblnombre;
		private System.Windows.Forms.Label lblclave;
		private System.Windows.Forms.Button btncancelar;
		private System.Windows.Forms.Button btnguardar;
	}
}
