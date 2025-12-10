using System;

// 14 - Crie uma aplicação console que solicite um número
// N e calcule a soma de todos os números de 1 até N.

namespace atividade14
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("==== SOMA DE NÚMEROS ATÉ LIMITE ====");

            Console.WriteLine("Digite um limite para soma");
            float N = float.Parse(Console.ReadLine());

            float soma = 0;

            for (float i = 1; i <= N; i++)
            {
                soma += i;
            }
            Console.WriteLine(soma);
        }
    }
}
