using System;

// 02 - Crie uma aplicação console que solicite ao usuário três
// números inteiros e calcule a média aritmética. Exemplo de saída:

namespace atividade2
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("==== MÉDIA ARITMÉTICA ====");
            Console.WriteLine("Digite o primeiro número:");
            int numeroUm = int.Parse(Console.ReadLine());

            Console.WriteLine("Digite o segundo número:");
            int numeroDois = int.Parse(Console.ReadLine());

            Console.WriteLine("Digite o terceiro número:");
            int numeroTres = int.Parse(Console.ReadLine());

            Console.WriteLine($"Média aritmética: {(numeroUm + numeroDois + numeroTres) / 3}");
        }
    }
}
