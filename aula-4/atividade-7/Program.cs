using System;

namespace atividade7
{
    class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("==== REMOVER DUPLICADOS ====");

            int[] vetor = new int[5];
            for (int i = 0; i < vetor.Length; i++)
            {
                Console.Write("Digite um número: ");
                vetor[i] = int.Parse(Console.ReadLine());
            }

            int[] resultado = RemoverDuplicados(vetor);
            Console.WriteLine("Vetor sem Duplicados: { " + string.Join(", ", resultado) + " }");
        }

        public static int[] RemoverDuplicados(int[] vetor)
        {
            int[] temp = new int[vetor.Length];
            int tamanho = 0;

            for (int i = 0; i < vetor.Length; i++)
            {
                bool duplicado = false;
                for (int j = 0; j < tamanho; j++)
                {
                    if (vetor[i] == temp[j])
                    {
                        duplicado = true;
                        break;
                    }
                }
                if (!duplicado)
                {
                    temp[tamanho] = vetor[i];
                    tamanho++;
                }
            }

            int[] resultado = new int[tamanho];
            for (int i = 0; i < tamanho; i++)
            {
                resultado[i] = temp[i];
            }

            return resultado;
        }
    }
}
