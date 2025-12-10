using System;

// 03 - Crie uma aplicação console que receba uma temperatura
// em Celsius e converta para Fahrenheit (F = C * 9/5 + 32).

namespace atividade3
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("==== CONVERTER FAHRENHEIT ====");
            Console.WriteLine("Digite uma tempera em Graus Celcius:");
            int celcius = int.Parse(Console.ReadLine());

            double convert = celcius * 9 / 5 + 32;

            Console.WriteLine($"{celcius} graus Celcius são {convert} em Fahrenheit");
        }
    }
}
