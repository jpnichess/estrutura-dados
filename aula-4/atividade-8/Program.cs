using System;

// 8 - Implemente uma função ContarElementos que receba um vetor de inteiros
// e um número x, e retorne a quantidade de vezes que x aparece no vetor.



namespace atividade8
{
    class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("==== CONTAR ELEMENTOS ====");

            int[] vetor = new int[5];
            for (int i = 0; i < vetor.Length; i++)
            {
                Console.Write("Digite um número: ");
                vetor[i] = int.Parse(Console.ReadLine());
            }

            Console.Write("Digite o número a contar: ");
            int x = int.Parse(Console.ReadLine());

            int contagem = ContarElementos(vetor, x);
            Console.WriteLine($"Número {x} aparece {contagem} vezes.");
        }

        public static int ContarElementos(int[] vetor, int x)
        {
            int contador = 0;
            for (int i = 0; i < vetor.Length; i++)
            {
                if (vetor[i] == x)
                    contador++;
            }
            return contador;
        }
    }
}
