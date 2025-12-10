using System;

namespace atividade16
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("==== MAIOR NÚMERO ====");

            Console.Write("Digite o primeiro número: ");
            int numeroUm = int.Parse(Console.ReadLine());

            Console.Write("Digite o segundo número: ");
            int numeroDois = int.Parse(Console.ReadLine());

            Console.Write("Digite o terceiro número: ");
            int numeroTres = int.Parse(Console.ReadLine());

            Console.Write("Digite o quarto número: ");
            int numeroQuatro = int.Parse(Console.ReadLine());

            Console.Write("Digite o quinto número: ");
            int numeroCinco = int.Parse(Console.ReadLine());

            int maior = numeroUm;

            if (numeroDois > maior)
                maior = numeroDois;
            if (numeroTres > maior)
                maior = numeroTres;
            if (numeroQuatro > maior)
                maior = numeroQuatro;
            if (numeroCinco > maior)
                maior = numeroCinco;

            Console.WriteLine($"\nO maior número digitado foi: {maior}");
        }
    }
}
