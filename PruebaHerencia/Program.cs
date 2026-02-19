using PruebaHerencia.Jerarquica;
using PruebaHerencia.Multinivel;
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
        static Profesor prof = null;
        static Estudiante est = null;
        static ProductoConDescuento prodDescuento = null;
        static ProductoConIva prodIva = null;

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

        //Metodo para herencia jerarquica

        public static void HerenciaJerarquica()
        {
            Clear();
            WriteLine("1. Ingresar estudiante | 2. Ingresar profesor: ");
            int opc2 = int.Parse(ReadLine());
            if(opc2 == 1)
            {
                // Ingresar datos
                WriteLine("Nombre del estudiante: ");
                string nombre = ReadLine();

                WriteLine("Edad: ");
                int edad = int.Parse(ReadLine());

                //Ingresar las notas
                double[] notas = new double[4]; // Inicializar array double[4]
                for(int i = 0; i < 4; i++)
                {
                    WriteLine("Ingrese la nota: " + (i + 1));
                    notas[i] = double.Parse(ReadLine());
                }
                est = new Estudiante(nombre, edad, notas);

                est.MostrarInfo();
                WriteLine($"El promedio del estudiante {est.CalcularPromedio()}");

                WriteLine("Presione cualquier tecla para continuar...");
                ReadKey();
            } else if (opc2 == 2)
            {
                Clear();
                // Ingresar datos
                WriteLine("Nombre del profesor: ");
                string nombre = ReadLine();

                WriteLine("Edad: ");
                int edad = int.Parse(ReadLine());

                WriteLine("Salario base: ");
                double salarioBase = double.Parse(ReadLine());

                WriteLine("Cantidad horas extras: ");
                int horaExtra = int.Parse(ReadLine());

                // Crear el objeto
                prof = new Profesor(nombre, edad, salarioBase, horaExtra);

                prof.MostrarInfo();

                WriteLine($"El salario a pagar es {prof.CalcularSalario(5000)}");
            }
        }
        public static void HerenciaMultinivel()
        {
            Clear();
            WriteLine("1. Ingresar precio con descuento | 2. Calcular precio con IVA");
            int opc2 = int.Parse(ReadLine());

            // Ingresar datos
            WriteLine("Nombre del producto: ");
            string nombre = ReadLine();

            WriteLine("Precio: ");
            double precio = int.Parse(ReadLine());

            WriteLine("Descuento: ");
            double descuento = double.Parse(ReadLine());
            if (opc2 == 1)
            {
                prodDescuento = new ProductoConDescuento(nombre, precio, descuento);
                WriteLine($"Producto con descuento: {prodDescuento.CalcularDescuento()}");
            }
            if (opc2 == 2) 
            {
                WriteLine("IVA: ");
                double IVA = double.Parse(ReadLine());

                prodIva = new ProductoConIva(nombre, precio, descuento, IVA);
                WriteLine($"Producto con descuento: {prodIva.CalcularDescuento()}");
                WriteLine($"Producto con iva: {prodIva.CalcularPrecioFinal()}"); 
            }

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
                        HerenciaJerarquica();
                        break;
                    case 3:
                        HerenciaMultinivel();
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
