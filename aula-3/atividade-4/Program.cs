using System;

// 04 - Crie uma aplicação console que receba o raio de um
// círculo e calcule a área (A = π * r²).

namespace atividade4
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("==== ÁREA DE UM CÍRCULO ====");
            Console.WriteLine("Digite o raio de um círculo:");
            double raio = int.Parse(Console.ReadLine());

            double area = 3.1415 * (raio * raio);

            double formatado = Math.Round(area, 2);

            Console.WriteLine($"A área do círculo com base no raio de {raio}:\n{formatado}");
        }
    }
}
