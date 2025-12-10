using atividade;
public class Program
{
    public static void Main(string[] args)
    {
        Pilha pilha = new Pilha();

        pilha.Empilhar(10);
        pilha.Empilhar(20);
        pilha.Empilhar(30);
        
        pilha.Mostrar();
        
        Console.WriteLine($"Valor removido: {pilha.Desempilhar()}");

        pilha.Mostrar();
    }
}