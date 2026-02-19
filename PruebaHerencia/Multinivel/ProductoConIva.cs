using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PruebaHerencia.Multinivel
{
    public class ProductoConIva: ProductoConDescuento
    {
        //Atributos
        public double iva { get; set; }

        public ProductoConIva(string nombre, double precio, double descuento, double iva)
            : base (nombre, descuento, precio)
        {
            this.iva = iva;
        }

        //Constructor
        public double CalcularPrecioFinal()
        {
            return  this.precio + ((this.iva / 100) * this.precio);
        }
    }
}
