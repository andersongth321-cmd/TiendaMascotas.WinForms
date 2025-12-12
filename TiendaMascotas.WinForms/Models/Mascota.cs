using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TiendaMascotas.WinForms.Models
{
    public class Mascota
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Especie { get; set; } = string.Empty;

        public int ClienteId { get; set; }
        public string Raza { get; internal set; }
        public int Edad { get; internal set; }
        public object Cliente { get; internal set; }
    }
}
