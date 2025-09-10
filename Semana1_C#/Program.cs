using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Configuration;
using System.Text;
using System.Threading.Tasks;

namespace Semana1_C_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ejer5();
            Console.ReadKey();
        }

        static void MaIn(string[] args) 
        {

        }

        static void ejer1()
        {
            //Declarando variables
            string nombre, carrera;

            Console.Write("Ingresar su nombre: ");
            nombre = Console.ReadLine();

            Console.Write("Ingresar su Carrera: ");
            carrera = Console.ReadLine();

            Console.WriteLine($"\n{nombre}, bienvenido al curso de FA de la carrera {carrera}");
        }

        static void ejer2()
            {
            Console.Write("\"Brandon\"");
        }

        static void ejer3() 
            {
            Console.Write("\nIngrese numero 1: ");
            int num1 = int.Parse(Console.ReadLine());
            Console.Write("Ingrese numero 2: ");
            int num2 = int.Parse(Console.ReadLine());

            double Divi= (double)num1 / (double)num2;

            Console.WriteLine("Suma: " + (num1 + num2));
            Console.WriteLine("Resta: " + (num1 - num2));
            Console.WriteLine("Multiplicacion: " + (num1 * num2));
            Console.WriteLine("Division: " + (num1 / num2));

        }
        
        static void ejer4()
            {
            Console.Write("Ingrese un numero decimal: ");
            double num = double.Parse (Console.ReadLine());

            double raiz_2= Math.Sqrt(num);
            double redon = Math.Round(num,0);
            double cubo = Math.Pow(num,3);
            double raiz_3= Math.Pow(num,1/3d);

            Console.WriteLine("Raiz 2: " + raiz_2);
            Console.WriteLine("Redondeado: " + redon);
            Console.WriteLine("Al cubo: " + cubo);
            Console.WriteLine("Raiz cubica: " + raiz_3);
        }

        static void ejer5() 
            {
            Console.Write("Ingrese un numero: ");
            string num = Console.ReadLine();

            int entero = int.Parse(num);
            double deci = double.Parse(num);

            Console.WriteLine("Resto: " + (entero % 2));
            Console.WriteLine("Dividido 3: " + (deci / 3));
        }

        static void ejer6()
            { }
    }
}
