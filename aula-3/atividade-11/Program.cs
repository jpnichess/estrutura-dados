using System;

//  11 - Crie uma aplicação console que
// solicite um número e exiba sua tabuada de 1 a 10.

namespace atividade11
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("==== TABUADA DO NÚMERO SOLICITADO ====");
            Console.Write("Digite um número: ");

            int numero = int.Parse(Console.ReadLine());
            int indice = 1;

            do
            {
                int tabuada = numero * indice;
                Console.WriteLine($"{numero} x {indice} = {tabuada}");
                indice++;
            } while (indice < 11);
        }
    }
}