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

        int altura = arvore.Altura();

        Console.Write($"A altura da árvore binária é de {altura} níveis");
    }
}
