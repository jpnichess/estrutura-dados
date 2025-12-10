using System;

namespace atividade12
{
    class Program
    {
        public static void Main(string[] args)
        {
            Funcionario f = new Funcionario("Rita", 3000);
            f.AumentarSalario(10);
            Console.WriteLine($"{f.Nome} - Novo salário: {f.Salario}");
        }
    }
}
