using System;

namespace atividade9
{
    class Program
    {
        public static void Main(string[] args)
        {
            ContaBancaria c = new ContaBancaria("João", 200.0);
            c.ExibirSaldo();
            c.Depositar(100);
            c.ExibirSaldo();
        }
    }
}
