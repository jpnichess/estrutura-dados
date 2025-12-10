using System;

// 08 - Crie uma aplicação console que solicite um ano e determine se ele é bissexto.

namespace atividade8
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("==== ANO BISSEXTO ====");
            Console.Write("Digite um ano: ");
            int ano = int.Parse(Console.ReadLine());

            if (ano % 4 == 0)
            {
                Console.WriteLine($"O ano de {ano} é bissexto.");
            }
            else
            {
                Console.WriteLine($"O ano de {ano} não é bissexto.");
            }
        }
    }
}
