using System;

// 10 - Crie uma aplicação console que receba um número
// e indique se ele é positivo, negativo ou zero.

namespace atividade10
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("==== TIPO NÚMERO ====");
            Console.Write("Digite um número: ");

            int numero = int.Parse(Console.ReadLine());

            if (numero > 0)
            {
                Console.WriteLine($"O número {numero} é positivo.");
            }
            else if (numero == 0)
            {
                Console.WriteLine("O número não é nem positivo, nem negativo. Numero = 0");
            }
            else
            {
                Console.WriteLine($"O número {numero} é negativo.");
            }
        }
    }
}
