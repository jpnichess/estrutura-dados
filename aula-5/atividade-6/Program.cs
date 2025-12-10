using System;

namespace atividade5
{
    class Program
    {
        public static void Main(string[] args)
        {
            Carro c = new Carro("VW", "Gol", 2010);
            c.AtualizarAno(2026);
            c.AtualizarAno(2021);
            c.ExibirDetalhes();
        }
    }
}
