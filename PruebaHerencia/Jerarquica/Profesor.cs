using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PruebaHerencia.Jerarquica
{
    public class Profesor: Persona
    {
        public double salarioBase { get; set; }
        public int horasExtras { get; set; }
        public Profesor(string nombre, int edad, double salarioBase, int horasExtras)
            : base(nombre, edad)
        {
            this.salarioBase = salarioBase;
            this.horasExtras = horasExtras;
        }
        public double CalcularSalario(double valorHora)
        {

            return this.salarioBase + (this.horasExtras * valorHora);
        }
    }
}
