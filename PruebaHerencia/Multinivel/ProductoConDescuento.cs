using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PruebaHerencia.Multinivel
{
    public class ProductoConDescuento: Producto
    {
        //Atributos
        public double descuento { get; set; }

        //Constructor
        public ProductoConDescuento(string nombre, double precio, double descuento)
            : base (nombre, precio)
        {
            this.descuento = descuento;
        }
        //Calcular descuento
        public double CalcularDescuento()
        {
            return this.precio - ((descuento / 100) * this.precio);
        }
    }
}
