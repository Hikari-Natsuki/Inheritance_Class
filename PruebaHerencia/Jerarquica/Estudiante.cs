using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Console;

namespace PruebaHerencia.Jerarquica
{
    public class Estudiante: Persona
    {
        // Atributos
        public double[] calificaciones { get; set; }

        // Constructor
        public Estudiante(string nombre, int edad, double[] calificaciones) 
            : base(nombre, edad)
        {
            this.calificaciones = calificaciones;
        }
        //Calcular el promedio de las calificaciones
        public double CalcularPromedio()
        {
            double suma = 0;
            foreach (var nota in this.calificaciones)
            {
                suma += nota;
            }
            return suma / this.calificaciones.Length;
        }
        // Metodos
    }
}
