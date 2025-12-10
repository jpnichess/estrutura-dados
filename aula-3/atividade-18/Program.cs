using System;

// 18 - Crie uma aplicação console que solicite uma frase e conte o número de vogais presentes.

namespace atividade18
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("==== NÚMERO DE VOGAIS ====");

            Console.Write("Digite a frase: ");
            string frase = Console.ReadLine();
            string text = frase.ToLower();
            string vogais = "aeiouãõíàéóá";
            int contador = 0;

            foreach (char c in text)
            {
                if (vogais.Contains(c))
                {
                    contador++;
                }
            }
            Console.WriteLine($"A frase possui {contador} vogais.");
        }
    }
}
