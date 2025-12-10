using System;

// 19 - Crie uma aplicação console que liste os N primeiros números da sequência de Fibonacci.

namespace atividade19
{
    using System;

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("==== SEQUÊNCIA DE FIBONACCI ====");
            Console.Write("Digite o valor de N: ");
            int N = int.Parse(Console.ReadLine());

            int a = 0,
                b = 1,
                aux;

            Console.Write("Sequência de Fibonacci: ");

            for (int i = 0; i < N; i++)
            {
                Console.Write(a + " ");
                aux = a + b;
                a = b;
                b = aux;
            }
        }
    }
}
