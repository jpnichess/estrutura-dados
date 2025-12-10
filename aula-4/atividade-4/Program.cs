using System;

// 4 - Crie uma função CalcularMediaDesvioPadrao que receba um vetor de inteiros e retorne a média e o desvio padrão dos elementos.

namespace atividade4
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== CÁLCULO DA MÉDIA E DESVIO PADRÃO ===");

            int[] vetor = new int[5];

            for (int i = 0; i < vetor.Length; i++)
            {
                Console.Write($"Digite o {i + 1}° número: ");
                vetor[i] = int.Parse(Console.ReadLine());
            }

            (double media, double desvio) = CalcularMediaDesvioPadrao(vetor);

            Console.WriteLine($"\nMédia: {media:F2}");
            Console.WriteLine($"Desvio Padrão: {desvio:F2}");
        }

        public static (double, double) CalcularMediaDesvioPadrao(int[] vetor)
        {
            double soma = 0;
            foreach (int num in vetor)
            {
                soma += num;
            }
            double media = soma / vetor.Length;

            double somaQuadrados = 0;
            foreach (int num in vetor)
            {
                somaQuadrados += Math.Pow(num - media, 2);
            }
            double desvio = Math.Sqrt(somaQuadrados / vetor.Length);

            return (media, desvio);
        }
    }
}
