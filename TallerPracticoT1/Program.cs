using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TallerPracticoT1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Elaborar un algoritmo que lea n números enteros y
            //muestre cuántos son impares y positivos


            Console.Write("Ingrese la cantidad de números: ");
            int n = int.Parse(Console.ReadLine());
            int contadorImparesPositivos = 0;

            for (int i = 0; i < n; i++)
            {
                Console.Write($"Ingrese el número {i + 1}: ");
                int numero = int.Parse(Console.ReadLine());

                if (numero > 0 && numero % 2 != 0)
                {
                    contadorImparesPositivos++;
                }
            }

            Console.WriteLine($"Cantidad de números impares y positivos: {contadorImparesPositivos}");


        }
    }
}
