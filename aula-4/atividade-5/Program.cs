using System;

// 5 - Escreva uma função RotacionarVetor que receba um vetor de inteiros e um número n,
// e retorne o vetor com seus elementos rotacionados à direita por n posições.

namespace atividade5
{
    class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("=== ROTAÇÃO DE VETOR ===");

            int[] vetor = new int[5];

            for (int i = 0; i < vetor.Length; i++)
            {
                Console.Write($"Digite o {i + 1}° número: ");
                vetor[i] = int.Parse(Console.ReadLine());
            }

            Console.Write("Digite o número de posições para rotacionar: ");
            int n = int.Parse(Console.ReadLine());

            int[] vetorRotacionado = RotacionarVetor(vetor, n);

            Console.WriteLine(
                "\nVetor Rotacionado: { " + string.Join(", ", vetorRotacionado) + " }"
            );
        }

        public static int[] RotacionarVetor(int[] vetor, int n)
        {
            int tamanho = vetor.Length;
            int[] resultado = new int[tamanho];
            n = n % tamanho;

            for (int i = 0; i < tamanho; i++)
            {
                resultado[(i + n) % tamanho] = vetor[i];
            }

            return resultado;
        }
    }
}
