using System;

// 12 - Crie uma aplicação console que
// exiba uma contagem regressiva de 10 até 0.

namespace atividade12
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("===== CONTAGEM INICIADA =====");
            int indice = 10;

            do
            {
                Console.Write($"{indice}  ");
                Thread.Sleep(1000);
                indice--;
            } while (indice > 0);

            Thread.Sleep(500);
            Console.WriteLine("\n==== CONTAGEM FINALIZADA ====");
        }
    }
}
