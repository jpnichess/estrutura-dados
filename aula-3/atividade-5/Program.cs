using System;

//  05 - Crie uma aplicação console que solicite
// a idade de uma pessoa e informe se ela é maior de idade (idade ≥ 18).

namespace atividade5
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("==== VERIFICAÇÃO MAIOR DE IDADE ====");
            Console.WriteLine("Digite a sua idade:");
            int idade = int.Parse(Console.ReadLine());

            if (idade >= 18)
            {
                Console.WriteLine($"Você tem {idade} anos. Portanto já é maior de idade.");
            }
            else
            {
                Console.WriteLine($"Você tem {idade} anos. Portanto ainda não é maior de idade.");
            }
        }
    }
}
