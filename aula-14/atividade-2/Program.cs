using atividade;

public class Program
{
    public static void Main(string[] args)
    {
        Arvore arvore = new Arvore();

        arvore.Inserir(10);

        Console.WriteLine($"Raiz da árvore: {arvore.ObterRaiz().Valor}");
    }
}
