using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using global::TiendaMascotas.WinForms.Data;
using global::TiendaMascotas.WinForms.Models;
using TiendaMascotas.WinForms.Context;
using TiendaMascotas.WinForms.Models;

namespace TiendaMascotas.WinForms
{


    public partial class FormMascotas : Form
    {
        private readonly AppDbContext _context;

        public FormMascotas()
        {
            InitializeComponent();
            _context = new AppDbContext();
            CargarClientes();
            CargarMascotas();
        }

        private void CargarClientes()
        {
            NewMethod();
            cmbCliente.DisplayMember = "Nombre";
            cmbCliente.ValueMember = "Id";

            void NewMethod()
            {
                NewMethod1();

                void NewMethod1() => cmbCliente.DataSource = _context.Clientes.ToList();
            }
        }

        private void CargarMascotas()
        {
            dgvMascotas.DataSource = _context.Mascotas
                .Select(m => new
                {
                    m.Id,
                    m.Nombre,
                    m.Raza,
                    m.Edad,
                    Cliente = m.Cliente.Nombre
                })
                .ToList();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            var mascota = new Mascota
            {
                Nombre = txtNombre.Text,
                Raza = txtRaza.Text,
                Edad = int.Parse(txtEdad.Text),
                ClienteId = (int)cmbCliente.SelectedValue
            };

            _context.Mascotas.Add(mascota);
            _context.SaveChanges();
            CargarMascotas();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dgvMascotas.CurrentRow == null) return;

            int id = (int)dgvMascotas.CurrentRow.Cells["Id"].Value;
            var mascota = _context.Mascotas.Find(id);

            mascota.Nombre = txtNombre.Text;
            mascota.Raza = txtRaza.Text;
            mascota.Edad = int.Parse(txtEdad.Text);
            mascota.ClienteId = (int)GetSelectedValue();

            _context.SaveChanges();
            CargarMascotas();

            object GetSelectedValue()
            {
                return cmbCliente.SelectedValue;
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)

        {
            if (dgvMascotas.CurrentRow == null) return;

            int id = (int)dgvMascotas.CurrentRow.Cells["Id"].Value;
            var mascota = _context.Mascotas.Find(id);

            _context.Mascotas.Remove(mascota);
            _context.SaveChanges();
            CargarMascotas();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtNombre.Clear();
            txtRaza.Clear();
            txtEdad.Clear();
            //cmbCliente.SelectedIndex = 0;
        }

        private void DgvMascotas_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvMascotas.CurrentRow == null) return;

            txtNombre.Text = dgvMascotas.CurrentRow.Cells["Nombre"].Value.ToString();
            txtRaza.Text = dgvMascotas.CurrentRow.Cells["Raza"].Value.ToString();
            txtEdad.Text = dgvMascotas.CurrentRow.Cells["Edad"].Value.ToString();
            cmbCliente.Text = dgvMascotas.CurrentRow.Cells["Cliente"].Value.ToString();
        }
        private bool ValidarCampos()
        {
            // Validar nombre
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Debe ingresar el nombre de la mascota.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return false;
            }

            // Validar raza
            if (string.IsNullOrWhiteSpace(txtRaza.Text))
            {
                MessageBox.Show("Debe ingresar la raza.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtRaza.Focus();
                return false;
            }

            // Validar edad
            if (string.IsNullOrWhiteSpace(txtEdad.Text))
            {
                MessageBox.Show("Debe ingresar la edad.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEdad.Focus();
                return false;
            }

            // Validar que edad sea numérica
            if (!int.TryParse(txtEdad.Text, out int edad) || edad <= 0)
            {
                MessageBox.Show("La edad debe ser un número entero mayor a 0.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEdad.Focus();
                return false;
            }

            // Validar cliente seleccionado
            if (cmbCliente.SelectedIndex == -1)
            {
                MessageBox.Show("Debe seleccionar un cliente.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbCliente.Focus();
                return false;
            }

            return true;
        }


        private void txtNombre_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtRaza_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtEdad_TextChanged(object sender, EventArgs e)
        {

        }

        private void cmbCliente_TextChanged(object sender, EventArgs e)
        {

        }

        private void FormMascotas_Load(object sender, EventArgs e)
        {

        }

        private void btnAgregar_Click_1(object sender, EventArgs e)
        {
            if (!ValidarCampos())
                return;

            MessageBox.Show("Mascota agregada correctamente.");
        
        }

        private void btnEditar_Click_1(object sender, EventArgs e)
        {
            if (!ValidarCampos())
                return;

            MessageBox.Show("Mascota editada correctamente.");
        }

        private void btnEliminar_Click_1(object sender, EventArgs e)
        {
            var result = MessageBox.Show("¿Está seguro de eliminar esta mascota?", "Confirmación",
       MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                MessageBox.Show("Mascota eliminada.");
            }
        }

        private void btnLimpiar_Click_1(object sender, EventArgs e)
        {
            txtNombre.Text = "";
            txtRaza.Text = "";
            txtEdad.Text = "";
            cmbCliente.SelectedIndex = -1;

            txtNombre.Focus();
        }
    }
}
