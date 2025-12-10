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

        Console.WriteLine("Antes da remoção:");
        arvore.ImprimirEmOrdem();
        Console.WriteLine(
            $"Removendo o valor 3: {(arvore.Remover(3) ? "Removido." : "Não encontrado.")}"
        );
        Console.WriteLine("Após a remoção:");
        arvore.ImprimirEmOrdem();
    }
}
