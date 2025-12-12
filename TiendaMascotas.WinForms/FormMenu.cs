using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TiendaMascotas.WinForms
{
    public partial class FormMenu : Form
    {
        public FormMenu()
        {
            InitializeComponent();
        }

        private void btnClientes_Click(object sender, EventArgs e)
        {
            new FormClientes().ShowDialog();
        }
        private void btnMascotas_Click(object sender, EventArgs e)
        {
            new FormMascotas().ShowDialog();
        }

        private void btnMascotas_Click_1(object sender, EventArgs e)
        {
            new FormClientes().ShowDialog();
        }

        private void btnProductos_Click(object sender, EventArgs e)
        {
            new FormProductos().ShowDialog();
        
    }
    }
}
