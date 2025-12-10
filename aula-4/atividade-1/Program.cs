using System;

// 1 - Crie uma função chamada SomarElementos que receba um vetor de inteiros e retorne a soma de todos os seus elementos. O vetor deve ser preenchido pelo usuário.

namespace atividade1
{
    class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("=== SOMA DE ELEMENTOS DE UM VETOR ===");

            int[] vetor = new int[5];

            for (int i = 0; i < vetor.Length; i++)
            {
                Console.Write($"Digite o {i + 1}° número: ");
                vetor[i] = int.Parse(Console.ReadLine());
            }

            int resultado = SomarElementos(vetor);

            Console.WriteLine($"\nResultado: {resultado}");
        }

        public static int SomarElementos(int[] vetor)
        {
            int soma = 0;
            for (int i = 0; i < vetor.Length; i++)
            {
                soma += vetor[i];
            }
            return soma;
        }
    }
}