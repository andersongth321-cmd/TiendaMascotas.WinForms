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
using System;
using System.Windows.Forms;


namespace TiendaMascotas.WinForms
{
    public partial class FormProductos : Form
    {
        private readonly AppDbContext _context;

        public FormProductos()
        {
            InitializeComponent();
            _context = new AppDbContext();
            CargarProductos();
        }

        private void CargarProductos()
        {
            dgvProductos.DataSource = _context.Productos
                .Select(p => new
                {
                    p.Id,
                    p.Nombre,
                    p.Categoria,
                    p.Precio
                })
                .ToList();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            var producto = new Producto
            {
                Nombre = txtNombre.Text,
                Categoria = txtCategoria.Text,
                Precio = decimal.Parse(txtPrecio.Text)
            };

            _context.Productos.Add(producto);
            _context.SaveChanges();
            CargarProductos();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dgvProductos.CurrentRow == null) return;

            int id = (int)dgvProductos.CurrentRow.Cells["Id"].Value;
            var producto = _context.Productos.Find(id);

            producto.Nombre = txtNombre.Text;
            producto.Categoria = txtCategoria.Text;
            producto.Precio = decimal.Parse(txtPrecio.Text);

            _context.SaveChanges();
            CargarProductos();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvProductos.CurrentRow == null) return;

            int id = (int)dgvProductos.CurrentRow.Cells["Id"].Value;
            var producto = _context.Productos.Find(id);

            _context.Productos.Remove(producto);
            _context.SaveChanges();
            CargarProductos();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtNombre.Clear();
            txtCategoria.Clear();
            txtPrecio.Clear();
        }

        private void dgvProductos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvProductos.CurrentRow == null) return;

            txtNombre.Text = dgvProductos.CurrentRow.Cells["Nombre"].Value.ToString();
            txtCategoria.Text = dgvProductos.CurrentRow.Cells["Categoria"].Value.ToString();
            txtPrecio.Text = dgvProductos.CurrentRow.Cells["Precio"].Value.ToString();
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

        }
    }
}
