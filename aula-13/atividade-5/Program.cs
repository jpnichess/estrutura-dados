using atividade;
public class Program
{
    public static void Main(string[] args)
    {
        Lista lista = new Lista();

        lista.InserirFim(10);
        lista.InserirFim(20);
        lista.InserirFim(30);

        Console.WriteLine($"{lista.ObterQuantidade()}");

        Console.WriteLine($"{lista.ObterPosicao(20)}");
    }
}