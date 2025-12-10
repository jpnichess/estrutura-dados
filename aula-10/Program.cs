using aula10;

public class Program
{
    public static void Main()
    {
        Lista lista = new Lista();
        string? escolha = null;

        while (escolha != "0")
        {
            Console.Clear();
            MostrarMenu();
            Console.Write("Escolha uma opção: ");
            escolha = Console.ReadLine();

            switch (escolha)
            {
                case "1":
                    AdicionarPessoa();
                    break;
                case "2":
                    LocalizarPorNome();
                    break;
                case "3":
                    LocalizarPorCodigo();
                    break;
                case "4":
                    RemoverPessoa();
                    break;
                case "5":
                    Quantidade();
                    break;
                case "6":
                    ListarTodas();
                    break;
                case "0":
                    Console.WriteLine("Programa finalizado.");
                    break;
                default:
                    Console.WriteLine("Opção inválida...");
                    LimparTela();
                    break;
            }

            void AdicionarPessoa()
            {
                string codigo = Ler("Informe o código: ");
                string nome = Ler("Informe o nome: ");

                if (string.IsNullOrEmpty(codigo) || string.IsNullOrEmpty(nome))
                {
                    Console.WriteLine("Código e nome são obrigatórios!");
                }
                else
                {
                    Pessoa novaPessoa = new Pessoa(codigo, nome);
                    lista.AdicionarPessoa(novaPessoa);
                    Console.WriteLine("Pessoa adicionada com sucesso!");
                }

                LimparTela();
            }

            void LocalizarPorNome()
            {
                string nome = Ler("Informe parte do nome: ");

                if (string.IsNullOrEmpty(nome))
                {
                    Console.WriteLine("Nome não pode ser vazio!");
                }
                else
                {
                    Pessoa? pessoa = lista.LocalizarPorNome(nome);

                    if (pessoa != null)
                    {
                        Console.WriteLine($"\nPessoa encontrada:");
                        MostrarPessoa(pessoa);
                    }
                    else
                    {
                        Console.WriteLine("\nPessoa não encontrada.");
                    }
                }

                LimparTela();
            }

            void LocalizarPorCodigo()
            {
                string codigo = Ler("Informe o código: ");

                if (string.IsNullOrEmpty(codigo))
                {
                    Console.WriteLine("Código não pode ser vazio!");
                }
                else
                {
                    Pessoa? pessoa = lista.LocalizarPorCodigo(codigo);

                    if (pessoa != null)
                    {
                        Console.WriteLine($"\nPessoa encontrada:");
                        MostrarPessoa(pessoa);
                    }
                    else
                    {
                        Console.WriteLine("\nPessoa não encontrada.");
                    }
                }

                LimparTela();
            }

            void RemoverPessoa()
            {
                string codigo = Ler("Informe o código da pessoa a remover: ");

                if (string.IsNullOrEmpty(codigo))
                {
                    Console.WriteLine("Código não pode ser vazio!");
                }
                else
                {
                    Pessoa? pessoa = lista.LocalizarPorCodigo(codigo);

                    if (pessoa != null)
                    {
                        lista.RemoverPessoa(pessoa);
                        Console.WriteLine("Pessoa removida com sucesso!");
                    }
                    else
                    {
                        Console.WriteLine("Pessoa não encontrada.");
                    }
                }

                LimparTela();
            }

            void Quantidade()
            {
                int quantidade = lista.Quantidade();
                Console.WriteLine($"\nQuantidade de pessoas cadastradas: {quantidade}");
                LimparTela();
            }

            void ListarTodas()
            {
                Console.WriteLine("\nLista de pessoas:");
                lista.ListarTodas();
                LimparTela();
            }

            void MostrarMenu()
            {
                Console.WriteLine("===== MENU =====");
                Console.WriteLine("1 - Adicionar pessoa");
                Console.WriteLine("2 - Localizar por nome");
                Console.WriteLine("3 - Localizar por código");
                Console.WriteLine("4 - Remover pessoa");
                Console.WriteLine("5 - Quantidade de pessoas");
                Console.WriteLine("6 - Listar todas");
                Console.WriteLine("0 - Sair");
                Console.WriteLine("================");
            }

            string Ler(string mensagem)
            {
                Console.Write(mensagem);
                return Console.ReadLine() ?? "";
            }

            void LimparTela()
            {
                Console.WriteLine("\n(pressione qualquer tecla para continuar...)");
                Console.ReadKey();
                Console.Clear();
            }

            void MostrarPessoa(Pessoa pessoa)
            {
                Console.WriteLine($"{pessoa.Codigo} - {pessoa.Nome}");
            }
        }
    }
}
