namespace TiendaMascotas.WinForms
{
    partial class FormMascotas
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
            txtNombre = new TextBox();
            txtRaza = new TextBox();
            txtEdad = new TextBox();
            cmbCliente = new TextBox();
            dgvMascotas = new DataGridView();
            btnAgregar = new Button();
            btnEditar = new Button();
            btnEliminar = new Button();
            btnLimpiar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvMascotas).BeginInit();
            SuspendLayout();
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(35, 41);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(261, 27);
            txtNombre.TabIndex = 0;
            txtNombre.TextChanged += txtNombre_TextChanged;
            // 
            // txtRaza
            // 
            txtRaza.Location = new Point(35, 74);
            txtRaza.Name = "txtRaza";
            txtRaza.Size = new Size(261, 27);
            txtRaza.TabIndex = 1;
            txtRaza.TextChanged += txtRaza_TextChanged;
            // 
            // txtEdad
            // 
            txtEdad.Location = new Point(35, 107);
            txtEdad.Name = "txtEdad";
            txtEdad.Size = new Size(261, 27);
            txtEdad.TabIndex = 2;
            txtEdad.TextChanged += txtEdad_TextChanged;
            // 
            // cmbCliente
            // 
            cmbCliente.Location = new Point(35, 140);
            cmbCliente.Name = "cmbCliente";
            cmbCliente.Size = new Size(261, 27);
            cmbCliente.TabIndex = 3;
            cmbCliente.TextChanged += cmbCliente_TextChanged;
            // 
            // dgvMascotas
            // 
            dgvMascotas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMascotas.Location = new Point(386, 12);
            dgvMascotas.Name = "dgvMascotas";
            dgvMascotas.RowHeadersWidth = 51;
            dgvMascotas.Size = new Size(340, 305);
            dgvMascotas.TabIndex = 4;
            // 
            // btnAgregar
            // 
            btnAgregar.Location = new Point(38, 200);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(81, 39);
            btnAgregar.TabIndex = 5;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = true;
            btnAgregar.Click += btnAgregar_Click_1;
            // 
            // btnEditar
            // 
            btnEditar.Location = new Point(125, 200);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(91, 41);
            btnEditar.TabIndex = 6;
            btnEditar.Text = "Editar";
            btnEditar.UseVisualStyleBackColor = true;
            btnEditar.Click += btnEditar_Click_1;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(222, 200);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(102, 43);
            btnEliminar.TabIndex = 7;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click_1;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(125, 271);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(100, 46);
            btnLimpiar.TabIndex = 8;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click_1;
            // 
            // FormMascotas
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnLimpiar);
            Controls.Add(btnEliminar);
            Controls.Add(btnEditar);
            Controls.Add(btnAgregar);
            Controls.Add(dgvMascotas);
            Controls.Add(cmbCliente);
            Controls.Add(txtEdad);
            Controls.Add(txtRaza);
            Controls.Add(txtNombre);
            Name = "FormMascotas";
            Text = "FormMascotas";
            Load += FormMascotas_Load;
            ((System.ComponentModel.ISupportInitialize)dgvMascotas).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtNombre;
        private TextBox txtRaza;
        private TextBox txtEdad;
        private TextBox cmbCliente;
        private DataGridView dgvMascotas;
        private Button btnAgregar;
        private Button btnEditar;
        private Button btnEliminar;
        private Button btnLimpiar;
    }
}