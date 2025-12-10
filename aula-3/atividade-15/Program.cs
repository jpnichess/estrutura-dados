using System;

// 15 - Crie uma aplicação console que solicite um número e calcule o seu fatorial.

namespace atividade15
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("==== CÁLCULO DE FATORIAL ====");

            Console.Write("Digite um número para cálculo de fatorial: ");
            float numero = float.Parse(Console.ReadLine());

            for (float i = numero - 1; i > 0; i--)
            {
                numero *= i;
            }
            Console.WriteLine(numero);
        }
    }
}
