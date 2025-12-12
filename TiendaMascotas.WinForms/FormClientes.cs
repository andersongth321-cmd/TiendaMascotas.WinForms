using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TiendaMascotas.WinForms.Data;
using TiendaMascotas.WinForms.Models;

namespace TiendaMascotas.WinForms
{
    public partial class FormClientes : Form
    {
        private readonly AppDbContext _context;

        public FormClientes()
        {
            InitializeComponent();
            _context = new AppDbContext();
            CargarClientes();
        }

        private void CargarClientes()
        {
            dgvClientes.DataSource = _context.Clientes.ToList();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            var cliente = new Cliente
            {
                Nombre = txtNombre.Text,
                Apellido = txtApellido.Text,
                Telefono = txtTelefono.Text,
                Direccion = txtDireccion.Text
            };

            _context.Clientes.Add(cliente);
            _context.SaveChanges();
            CargarClientes();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dgvClientes.CurrentRow == null) return;

            int id = (int)dgvClientes.CurrentRow.Cells["Id"].Value;
            var cliente = _context.Clientes.Find(id);

            cliente.Nombre = txtNombre.Text;
            cliente.Apellido = txtApellido.Text;
            cliente.Telefono = txtTelefono.Text;
            cliente.Direccion = txtDireccion.Text;

            _context.SaveChanges();
            CargarClientes();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvClientes.CurrentRow == null) return;

            int id = (int)dgvClientes.CurrentRow.Cells["Id"].Value;
            var cliente = _context.Clientes.Find(id);

            _context.Clientes.Remove(cliente);
            _context.SaveChanges();
            CargarClientes();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtNombre.Clear();
            txtApellido.Clear();
            txtTelefono.Clear();
            txtDireccion.Clear();
        }

        private void dgvClientes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvClientes.CurrentRow == null) return;

            txtNombre.Text = dgvClientes.CurrentRow.Cells["Nombre"].Value.ToString();
            txtApellido.Text = dgvClientes.CurrentRow.Cells["Apellido"].Value.ToString();
            txtTelefono.Text = dgvClientes.CurrentRow.Cells["Telefono"].Value.ToString();
            txtDireccion.Text = dgvClientes.CurrentRow.Cells["Direccion"].Value.ToString();
        }

        private void FormClientes_Load(object sender, EventArgs e)
        {

        }

        private void btnAgregar_Click_1(object sender, EventArgs e)
        {
            new FormClientes().ShowDialog();

            {
                // Validar nombre
                if (string.IsNullOrWhiteSpace(txtNombre.Text))
                {
                    MessageBox.Show("El campo NOMBRE es obligatorio.");
                    txtNombre.Focus();
                    return;
                }

                // Validar apellido
                if (string.IsNullOrWhiteSpace(txtApellido.Text))
                {
                    MessageBox.Show("El campo APELLIDO es obligatorio.");
                    txtApellido.Focus();
                    return;
                }

                // Validar teléfono (solo números)
                if (!long.TryParse(txtTelefono.Text, out _))
                {
                    MessageBox.Show("El teléfono solo debe contener números.");
                    txtTelefono.Focus();
                    return;
                }

                // Validar dirección
                if (string.IsNullOrWhiteSpace(txtDireccion.Text))
                {
                    MessageBox.Show("El campo DIRECCIÓN es obligatorio.");
                    txtDireccion.Focus();
                    return;
                }

                // Si todo está bien → guardar cliente
                MessageBox.Show("Cliente agregado correctamente.");
            }

        }

        private void btnEditar_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
       string.IsNullOrWhiteSpace(txtApellido.Text) ||
       string.IsNullOrWhiteSpace(txtDireccion.Text))
            {
                MessageBox.Show("Todos los campos son obligatorios para editar.");
                return;
            }

            if (!long.TryParse(txtTelefono.Text, out _))
            {
                MessageBox.Show("El teléfono solo debe contener números.");
                return;
            }

            MessageBox.Show("Cliente editado correctamente.");
        }

        private void btnEliminar_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Seleccione un cliente antes de eliminar.");
                return;
            }

            MessageBox.Show("Cliente eliminado correctamente.");
        }

        private void btnLimpiar_Click_1(object sender, EventArgs e)
        {
            txtNombre.Clear();
            txtApellido.Clear();
            txtTelefono.Clear();
            txtDireccion.Clear();
            txtNombre.Focus();
        }
    }
}
