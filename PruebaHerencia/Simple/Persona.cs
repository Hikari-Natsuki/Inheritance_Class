using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Console;

namespace PruebaHerencia
{
    public class Persona
    {
        //Esta será la clase padre
        // Aributos.
        string nombre { get; set; } = string.Empty;
        int edad { get; set; } = 0;

        // Constructor.
        public Persona(string nombre, int edad)
        {
            this.nombre = nombre;
            this.edad = edad;
        }

        //METODOS
        public void MostrarInfo()
        {
            WriteLine($"Nombre: {this.nombre}\nEdad: {this.edad} años\n");
        }
    }
}
