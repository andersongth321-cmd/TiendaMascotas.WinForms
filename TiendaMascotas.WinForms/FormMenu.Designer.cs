namespace TiendaMascotas.WinForms
{
    partial class FormMenu
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnClientes = new Button();
            btnProductos = new Button();
            btnMascotas = new Button();
            btnVentas = new Button();
            btnReporteCategorias = new Button();
            SuspendLayout();
            // 
            // btnClientes
            // 
            btnClientes.Location = new Point(97, 95);
            btnClientes.Name = "btnClientes";
            btnClientes.Size = new Size(94, 29);
            btnClientes.TabIndex = 0;
            btnClientes.Text = "Clientes";
            btnClientes.UseVisualStyleBackColor = true;
            btnClientes.Click += btnClientes_Click;
            // 
            // btnProductos
            // 
            btnProductos.Location = new Point(214, 95);
            btnProductos.Name = "btnProductos";
            btnProductos.Size = new Size(94, 29);
            btnProductos.TabIndex = 1;
            btnProductos.Text = "Productos";
            btnProductos.UseVisualStyleBackColor = true;
            btnProductos.Click += btnProductos_Click;
            // 
            // btnMascotas
            // 
            btnMascotas.Location = new Point(97, 148);
            btnMascotas.Name = "btnMascotas";
            btnMascotas.Size = new Size(94, 32);
            btnMascotas.TabIndex = 2;
            btnMascotas.Text = "Mascotas";
            btnMascotas.UseVisualStyleBackColor = true;
            btnMascotas.Click += btnMascotas_Click_1;
            // 
            // btnVentas
            // 
            btnVentas.Location = new Point(328, 98);
            btnVentas.Name = "btnVentas";
            btnVentas.Size = new Size(96, 26);
            btnVentas.TabIndex = 3;
            btnVentas.Text = "Ventas";
            btnVentas.UseVisualStyleBackColor = true;
            // 
            // btnReporteCategorias
            // 
            btnReporteCategorias.Location = new Point(231, 148);
            btnReporteCategorias.Name = "btnReporteCategorias";
            btnReporteCategorias.Size = new Size(168, 53);
            btnReporteCategorias.TabIndex = 4;
            btnReporteCategorias.Text = "Reporte Categorías";
            btnReporteCategorias.UseVisualStyleBackColor = true;
            // 
            // FormMenu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnReporteCategorias);
            Controls.Add(btnVentas);
            Controls.Add(btnMascotas);
            Controls.Add(btnProductos);
            Controls.Add(btnClientes);
            Name = "FormMenu";
            Text = "FormMenu";
            ResumeLayout(false);
        }

        #endregion

        private Button btnClientes;
        private Button btnProductos;
        private Button btnMascotas;
        private Button btnVentas;
        private Button btnReporteCategorias;
    }
}