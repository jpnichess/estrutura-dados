using System;

// 6 - Desenvolva uma função IntercalarVetores que receba dois vetores de inteiros,
// vetor1 e vetor2, e retorne um novo vetor intercalando os elementos de ambos.

namespace atividade6
{
    class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("==== INTERCALAR VETORES ====");

            int[] vetor1 = new int[5];
            for (int i = 0; i < vetor1.Length; i++)
            {
                Console.Write("Digite um número para adicionar ao vetor 1: ");
                vetor1[i] = int.Parse(Console.ReadLine());
            }

            int[] vetor2 = new int[5];
            for (int i = 0; i < vetor2.Length; i++)
            {
                Console.Write("Digite um número para adicionar ao vetor 2: ");
                vetor2[i] = int.Parse(Console.ReadLine());
            }

            int[] resultado = Intercalar(vetor1, vetor2);
            Console.WriteLine("Vetor Intercalado: { " + string.Join(", ", resultado) + " }");
        }

        public static int[] Intercalar(int[] a, int[] b)
        {
            int[] r = new int[a.Length + b.Length];
            int k = 0;
            for (int i = 0; i < a.Length; i++)
                r[k++] = a[i];
            for (int i = 0; i < b.Length; i++)
                r[k++] = b[i];
            return r;
        }
    }
}
