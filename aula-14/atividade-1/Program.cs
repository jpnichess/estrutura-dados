using atividade;

public class Program
{
    public static void Main(string[] args)
    {
        No noIsolado = new No(5);

        Console.WriteLine($"Raiz criada: {noIsolado.Valor}");
        Console.WriteLine(
            $"Referência menor: {(noIsolado.Esquerda == null ? "nulo" : "não nulo")}"
        );
        Console.WriteLine($"Referência maior: {(noIsolado.Direita == null ? "nulo" : "não nulo")}");
    }
}
