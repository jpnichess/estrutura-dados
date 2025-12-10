using System;

// 09 - Crie uma aplicação console que receba uma nota de 0 a 100
// e classifique como "Aprovado" (nota ≥ 60) ou "Reprovado".

namespace atividade9
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("==== CLASSIFICAÇÃO NOTA ====");
            Console.Write("Digite a sua nota de zero a cem: ");

            int nota = int.Parse(Console.ReadLine());
            if (nota >= 60 && nota <= 100)
            {
                Console.WriteLine($"Você tirou {nota}. Aprovado!");
            }
            else if (nota < 60 && nota >= 0)
            {
                Console.WriteLine($"Você tirou {nota}. Reprovado.");
            }
            else
            {
                Console.WriteLine($"Nota {nota} é inválida.");
            }
        }
    }
}
