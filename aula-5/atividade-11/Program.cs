using System;

namespace atividade11
{
    class Program
    {
        public static void Main(string[] args)
        {
            Calculadora calc = new Calculadora();
            Console.WriteLine($"Soma: {calc.Somar(5, 3)}");
            Console.WriteLine($"Divisão: {calc.Dividir(10, 2)}");
        }
    }
}
