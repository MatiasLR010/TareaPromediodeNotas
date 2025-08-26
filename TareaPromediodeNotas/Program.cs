using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tarea01
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Ingresa la primera nota: ");
            int nota1 = Convert.ToInt32(Console.ReadLine());

            Console.Write("Ingresa la segunda nota: ");
            int nota2 = Convert.ToInt32(Console.ReadLine());

            Console.Write("Ingresa la tercera nota: ");
            int nota3 = Convert.ToInt32(Console.ReadLine());


            int promedio = (nota1 + nota2 + nota3) / 3;

            Console.WriteLine("El promedio entero de las tres notas es: " + promedio);
        }
    }
}
