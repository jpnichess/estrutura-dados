using System;

namespace atividade2
{
    class Program
    {
        public static void Main(string[] args)
        {
            Pessoa p1 = new Pessoa("João", 25);
            Pessoa p2 = new Pessoa("Carla", 30);

            Console.WriteLine($"Pessoa criada: {p1.Nome}, {p1.Idade} anos");
            Console.WriteLine($"Pessoa criada: {p2.Nome}, {p2.Idade} anos");
        }
    }
}
