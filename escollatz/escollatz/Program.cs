// See https://aka.ms/new-console-template for more information
using System;

namespace MyApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n;
            Console.WriteLine("Inserisci un numero");
            bool a=int.TryParse(Console.ReadLine(), out n);
            if (!a||n<0)
            {
                Console.WriteLine("input non valido");
                return;
            }
            while (n != 1)
            {
                if (n % 2 == 0)
                {
                    n /= 2;
                    Console.Write(n + ", ");
                }
                else
                {
                    n = n * 3 + 1;
                    Console.Write(n + ", ");
                }
            }
        }
    }
}