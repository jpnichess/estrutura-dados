using System;

// 13 - Crie uma aplicação console que exiba todos os números pares de 1 a 100.

namespace atividade13
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("==== NÚMEROS PARES ====");

            int contador = 0;

            for (int i = 2; i < 101; i++)
            {
                if (i % 2 == 0)
                {
                    Console.Write($" {i} |");
                    contador++;
                }
                if (contador % 5 == 0)
                {
                    Console.Write("\n");
                }
            }
        }
    }
}
