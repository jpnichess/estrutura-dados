using System;

namespace atividade7
{
    class Program
    {
        public static void Main(string[] args)
        {
            Aluno a = new Aluno("Marina", 7.5);
            Console.WriteLine(a.Aprovado() ? "Aprovado" : "Reprovado");
        }
    }
}
