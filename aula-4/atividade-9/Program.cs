using System;

// 9 - Crie uma função EhPalindromo que receba um vetor de inteiros e verifique se ele é um palíndromo (o vetor é igual ao seu reverso).

namespace atividade9
{
    class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("==== VERIFICAR PALÍNDROMO ====");

            int[] vetor = new int[5];
            for (int i = 0; i < vetor.Length; i++)
            {
                Console.Write("Digite um número: ");
                vetor[i] = int.Parse(Console.ReadLine());
            }

            bool resultado = EhPalindromo(vetor);
            Console.WriteLine("Resultado: " + resultado);
        }

        public static bool EhPalindromo(int[] vetor)
        {
            int i = 0;
            int j = vetor.Length - 1;
            while (i < j)
            {
                if (vetor[i] != vetor[j])
                    return false;
                i++;
                j--;
            }
            return true;
        }
    }
}
