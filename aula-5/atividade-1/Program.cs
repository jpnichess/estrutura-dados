using System;

namespace atividade1
{
    class Program
    {
        public static void Main(string[] args)
        {
            Console.Write("Digite o nome: ");
            string n = Console.ReadLine();
            Console.Write("Digite a idade: ");
            int i = int.Parse(Console.ReadLine());

            Pessoa p = new Pessoa();
            p.Nome = n;
            p.Idade = i;

            Console.WriteLine($"Pessoa criada: {p.Nome}, {p.Idade} anos");
        }
    }
}
