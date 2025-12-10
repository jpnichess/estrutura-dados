using atividade;

public class Program
{
    public static void Main(string[] args)
    {
        Arvore arvore = new Arvore();

        arvore.Inserir(10);
        arvore.Inserir(5);
        arvore.Inserir(12);
        arvore.Inserir(3);

        int valorBusca1 = 12;
        int valorBusca2 = 7;

        Console.WriteLine(
            $"Valor {valorBusca1}: {(arvore.Contem(valorBusca1) ? "Contém" : "Não contém")}"
        );
        Console.WriteLine(
            $"Valor {valorBusca2}: {(arvore.Contem(valorBusca2) ? "Contém" : "Não contém")}"
        );
    }
}
