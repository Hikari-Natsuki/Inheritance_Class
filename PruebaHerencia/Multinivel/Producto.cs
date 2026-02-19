using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PruebaHerencia.Multinivel
{
    public class Producto
    {
        // Atributos
        public string nombre { get; set; }
        public double precio { get; set; }

        // Constructor
        public Producto(string nombre, double precio)
        {
            this.nombre = nombre;
            this.precio = precio;
        }
    }
}
