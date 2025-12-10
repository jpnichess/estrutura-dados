using System;

namespace atividade5
{
    class Program
    {
        public static void Main(string[] args)
        {
            Carro c1 = new Carro("Toyota", "Corolla Cross", 2022);
            Carro c2 = new Carro("Volkswagen", "Gol", 2020);

            c1.ExibirDetalhes();
            c2.ExibirDetalhes();
        }
    }
}
