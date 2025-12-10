using atividade;

public class Program
{
    public static void Main(string[] args)
    {
        Pilha pilha = new Pilha();

        string resultado = pilha.ReverterString("ABCDE");

        Console.WriteLine(resultado);
    }
}
