using PruebaHerencia.Simple;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Console;

namespace PruebaHerencia
{
    internal class Program
    {
        public static void Menu()
        {
            WriteLine("***************** MENÚ DE OPCIONES ****************");
            WriteLine("1. Herencia simple");
            WriteLine("2. Herencia jerarquica");
            WriteLine("3. Herencia multiple");
            WriteLine("4. Salir");
        }
        // En herencia siempre se debe instanciar del hijo, ya que es mucho más especializado y compledo
        static Empleado emp = null;

        //Método para la herencia simple
        private static void HerenciaSimple()
        {
            Clear();
            WriteLine("Nombre del empleado: ");
            string nombre = ReadLine();

            WriteLine("Edad: ");
            int edad = int.Parse(ReadLine());

            WriteLine("Salario por hora: ");
            double salarioHora = double.Parse(ReadLine());

            WriteLine("Valor de horas trabajadas: ");
            int valorHora = int.Parse(ReadLine());

            emp = new Empleado(nombre, edad, salarioHora, valorHora);
            WriteLine("");
            emp.MostrarInfo();
            WriteLine($"Su salario final es: {emp.CalcularSalario()}");
            
            WriteLine("Presione cualquier tecla para continuar...");
            ReadKey();
        }
        static void Main(string[] args)
        {
            
            int opcion = 0;
            bool salir = false;
            do
            {
                Menu();
                opcion = int.Parse(ReadLine());

                switch(opcion)
                {
                    case 1:
                        HerenciaSimple();
                        break;
                    case 2:
                        break;
                    case 3:
                        break;
                    case 4:
                        salir = true;
                        break;
                    default:
                        WriteLine("Opción no válida, intente de nuevo.");
                        break;
                }
            } while (!salir);
        }
    }
}
