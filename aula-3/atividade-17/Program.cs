using System;

// 17 - Crie uma aplicação console que determine se um número informado é primo.

namespace atividade17
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("==== NÚMEROS PRIMOS ====");

            Console.Write("Digite um número para verificação de primos: ");
            int numero = int.Parse(Console.ReadLine());

            bool primo = true;

            if (numero <= 1)
            {
                primo = false;
            }
            else
            {
                for (int i = 2; i <= numero; i++)
                {
                    for (int j = 2; j < i; j++)
                    {
                        if (numero % j == 0)
                        {
                            primo = false;
                            break;
                        }
                    }
                }
                if (primo == true)
                {
                    Console.WriteLine($"O número {numero} é primo.");
                }
                else
                {
                    Console.WriteLine($"O número {numero} não é primo.");
                }
            }
        }
    }
}
