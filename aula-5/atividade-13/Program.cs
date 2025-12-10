using System;

namespace atividade13
{
    class Program
    {
        public static void Main(string[] args)
        {
            Retangulo r = new Retangulo(3.5, 2.0);
            Console.WriteLine($"Área: {r.CalcularArea()}");
            Console.WriteLine($"Perímetro: {r.CalcularPerimetro()}");
        }
    }
}
