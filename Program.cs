using System;

namespace ManejoDeArreglos4
{
    class Program
    {
        public static void Main(string[] args)
        {
            variables.Array1 = new int[5];
            variables.Array2 = new int[5];
            variables.numero = new Random();
            variables.num = 0;
            Console.Write("Array 1:");
            For(variables.Array1, variables.numero);
            Console.Write("Array 2:");
            For(variables.Array2, variables.numero);
            Console.Write("Resultante:  ");
            multiplicacion.multi();
            Console.WriteLine("\n Presione cualquier tecla para SALIR");
            Console.ReadKey();

        }
        public static void For(int[] Array, Random numero)
        {
            for (int f = 0; f < 5; f++)
            {
                Array[f] = numero.Next(1, 9);
                Console.Write("  " + Array[f]);
            }
            Console.Write("\n\n");
        }
    }
}