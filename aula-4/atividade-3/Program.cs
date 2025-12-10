using System;

// 3 - Implemente uma função OrdenarVetor que receba um vetor de inteiros e retorne um novo vetor
//  com os elementos em ordem crescente. Não utilize funções prontas de ordenação da linguagem.

namespace atividade3
{
    class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("=== ORDENAÇÃO DE VETOR ===");

            int[] vetor = new int[5];

            for (int i = 0; i < vetor.Length; i++)
            {
                Console.Write($"Digite o {i + 1}º número: ");
                vetor[i] = int.Parse(Console.ReadLine());
            }

            int[] vetorOrdenado = OrdenarVetor(vetor);

            Console.WriteLine("\nVetor Ordenado: { " + string.Join(", ", vetorOrdenado) + " }");
        }

        public static int[] OrdenarVetor(int[] vetor)
        {
            int[] copia = (int[])vetor.Clone();
            for (int i = 0; i < copia.Length - 1; i++)
            {
                for (int j = 0; j < copia.Length - i - 1; j++)
                {
                    if (copia[j] > copia[j + 1])
                    {
                        int temp = copia[j];
                        copia[j] = copia[j + 1];
                        copia[j + 1] = temp;
                    }
                }
            }
            return copia;
        }
    }
}
