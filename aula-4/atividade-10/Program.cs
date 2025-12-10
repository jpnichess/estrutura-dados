using System;

// 10 - Escreva uma função ProdutoEscalar que receba dois vetores de inteiros de mesma dimensão e retorne o produto escalar desses vetores.

namespace atividade10
{
    class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("==== PRODUTO ESCALAR ====");

            int[] vetor1 = new int[5];
            int[] vetor2 = new int[5];

            Console.WriteLine("Vetor 1:");
            for (int i = 0; i < vetor1.Length; i++)
            {
                Console.Write("Digite um número: ");
                vetor1[i] = int.Parse(Console.ReadLine());
            }

            Console.WriteLine("Vetor 2:");
            for (int i = 0; i < vetor2.Length; i++)
            {
                Console.Write("Digite um número: ");
                vetor2[i] = int.Parse(Console.ReadLine());
            }

            int resultado = ProdutoEscalar(vetor1, vetor2);
            Console.WriteLine("Produto Escalar: " + resultado);
        }

        public static int ProdutoEscalar(int[] v1, int[] v2)
        {
            int soma = 0;
            for (int i = 0; i < v1.Length; i++)
            {
                soma += v1[i] * v2[i];
            }
            return soma;
        }
    }
}
