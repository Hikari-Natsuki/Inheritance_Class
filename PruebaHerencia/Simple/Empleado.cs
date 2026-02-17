using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PruebaHerencia.Simple
{
    // Esta clase hereda de la clase Persona, por lo tanto es una clase hija o subclase.
    public class Empleado : Persona
    {
        // Atributos propios de la clase Empleado.
        public double salarioPorHora { get; set; } = 0;
        public int valorHora { get; set; } = 0;

        // Constructor de la clase Empleado, el cual recibe los atributos
        // de la clase padre y los propios de la clase hija.
        public Empleado(string nombre, int edad, double salarioPorHora, int valorHora)
            :base(nombre, edad) // Llama al constructor de la clase padre para inicializar los atributos heredados.
        {
            this.salarioPorHora = salarioPorHora;
            this.valorHora = valorHora;
        }

        //Metodo propio de la clasee
        public double CalcularSalario()
        {
            double pago = this.salarioPorHora * this.valorHora;
            return pago;
        }
    }
}
