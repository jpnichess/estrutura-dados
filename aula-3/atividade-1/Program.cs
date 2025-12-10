using System;

// 01 - Crie uma aplicação console para solicitar ao
// usuário dois números inteiros e exibir a soma deles.

namespace atividade1
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("==== SOMAR NÚMEROS ====");
            Console.WriteLine("Digite o primeiro número:");
            int numeroUm = int.Parse(Console.ReadLine());

            Console.WriteLine("Digite o segundo número:");
            int numeroDois = int.Parse(Console.ReadLine());

            Console.WriteLine($"Soma dos números: {numeroUm + numeroDois}");
        }
    }
}
