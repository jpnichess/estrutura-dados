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
        arvore.Inserir(40);
        arvore.Inserir(20);
        arvore.Inserir(7);

        int folhas = arvore.ContarFolhas();

        Console.Write($"A árvore contém {folhas} folhas.");
    }
}
