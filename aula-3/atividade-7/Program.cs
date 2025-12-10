using System;

// 07 - Crie uma aplicação console que solicite dois
// números e um operador (+, -, *, /), e exiba o resultado.

namespace atividade7
{
    class Program
    {
        static async Task Main(string[] args)
        {
            //SOLICITAÇÃO DO PRIMEIRO NÚMERO
            char novaOperacao;
            do
            {
                Console.WriteLine("==== CALCULADORA SIMPLES ====");
                Console.WriteLine("DIgite o primeiro número:");
                int numeroUm = int.Parse(Console.ReadLine());

                //SOLICITAÇÃO DO SEGUNDO NÚMERO
                Console.WriteLine("DIgite o segundo número:");
                int numeroDois = int.Parse(Console.ReadLine());

                //SOLICITAÇÃO DA OPERAÇÃO
                Console.WriteLine(
                    "Digite a operação desejada:\nAdição: +\nSubtração: -\nMultiplicação: *\nDivisão: /"
                );
                char operador = char.Parse(Console.ReadLine());

                //SAÍDA
                switch (operador)
                {
                    case '+':
                        Console.WriteLine($"Resultado: {numeroUm + numeroDois}");
                        break;
                    case '-':
                        Console.WriteLine($"Resultado: {numeroUm - numeroDois}");
                        break;

                    case '*':
                        Console.WriteLine($"Resultado: {numeroUm * numeroDois}");
                        break;
                    case '/':
                        Console.WriteLine($"Resultado: {numeroUm * numeroDois}");
                        break;
                    default:
                        Console.WriteLine("Operador Inválido...\nDigite novavente:");
                        operador = char.Parse(Console.ReadLine());
                        break;
                }
                Console.WriteLine("Deseja realizar outra ooperação?\nS para sim\nN para não");
                novaOperacao = char.Parse(Console.ReadLine());
            } while (novaOperacao != 'n' || novaOperacao != 'N');
        }
    }
}
