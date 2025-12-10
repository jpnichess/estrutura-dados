using System;

namespace atividade3
{
    class Program
    {
        public static void Main(string[] args)
        {
            Console.Write("Nome do produto: ");
            string n = Console.ReadLine();
            Console.Write("Preço: ");
            double pr = double.Parse(Console.ReadLine());

            Produto prod = new Produto(n, pr);
            Console.WriteLine($"Produto: {prod.Nome} - Preço: {prod.Preco}");
        }
    }
}
