using System;

// 2 - Escreva uma função chamada EncontrarExtremos que receba um vetor de inteiros e retorne o maior e o menor valor desse vetor.

namespace atividade2
{
    class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("=== ENCONTRAR MAIOR E MENOR VALOR ===");

            int[] vetor = new int[5];

            for (int i = 0; i < vetor.Length; i++)
            {
                Console.Write($"Digite o {i + 1}° número: ");
                vetor[i] = int.Parse(Console.ReadLine());
            }

            (int maior, int menor) = EncontrarExtremos(vetor);

            Console.WriteLine($"\nMaior: {maior}");
            Console.WriteLine($"Menor: {menor}");
        }

        public static (int, int) EncontrarExtremos(int[] vetor)
        {
            int maior = vetor[0];
            int menor = vetor[0];

            for (int i = 1; i < vetor.Length; i++)
            {
                if (vetor[i] > maior)
                    maior = vetor[i];
                if (vetor[i] < menor)
                    menor = vetor[i];
            }

            return (maior, menor);
        }
    }
}