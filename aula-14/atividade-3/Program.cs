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

        var raiz = arvore.ObterRaiz()!;
        Console.WriteLine($"Raiz: {raiz.Valor}");
        Console.WriteLine($"  → Filho esquerdo: {raiz.Esquerda.Valor}");
        Console.WriteLine($"  → Filho direito: {raiz.Direita.Valor}");
        if (raiz.Esquerda != null)
        {
            Console.WriteLine(
                $"  Filho esquerdo de {raiz.Esquerda.Valor}: {raiz.Esquerda.Esquerda?.Valor}"
            );
            Console.WriteLine(
                $"  Filho direito de {raiz.Esquerda.Valor}: {(raiz.Esquerda.Direita != null ? raiz.Esquerda.Direita.Valor.ToString() : "nulo")}"
            );
        }
    }
}
