using System;

namespace atividade8
{
    class Program
    {
        public static void Main(string[] args)
        {
            ContaBancaria c = new ContaBancaria("Ana", 100.0);
            c.Depositar(50);
            bool ok = c.Sacar(120);
            Console.WriteLine($"Saque realizado? {ok}. Saldo: {c.Saldo}");
        }
    }
}
