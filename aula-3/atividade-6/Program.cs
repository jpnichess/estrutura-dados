using System;

// 06 - Crie uma aplicação console que solicite um número e informe se ele é par ou ímpar

namespace atividade6
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("==== VERIFICAÇÃO DE PARES ====");
            Console.WriteLine("Digite um número:");
            int numero = int.Parse(Console.ReadLine());

            if (numero % 2 == 0)
            {
                Console.WriteLine($"O número {numero} é par");
            }
            else
            {
                Console.WriteLine($"O número {numero} é ímpar");
            }
        }
    }
}
