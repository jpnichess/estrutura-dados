using System;

// 20 - Crie uma aplicação console que implemente um jogo onde o usuário deve adivinhar um número aleatório entre 1 e 100,
// recebendo dicas de "maior" ou "menor". Exemplo de saída:

namespace atividade20
{
    using System;

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("==== JOGO DE ADIVINHAR NÚMERO ====");
            Random random = new Random();

            Console.WriteLine("Número escolhido!");
            int numero = random.Next(0, 101);
            int escolha = 0;
            int tentativas = 0;

            while (escolha != numero)
            {
                Console.WriteLine($"Digite o primero número: ");
                escolha = int.Parse(Console.ReadLine());
                tentativas++;

                if (escolha > numero)
                {
                    Console.WriteLine($"O número escolhido é menor que {escolha}");
                }
                else if (escolha < numero)
                {
                    Console.WriteLine($"O número escolhido é maior que {escolha}");
                }
                else
                {
                    Console.WriteLine("Parabéns, você acertou!");
                    Console.WriteLine($"Número de tentativas: {tentativas}.");
                }
            }
        }
    }
}
