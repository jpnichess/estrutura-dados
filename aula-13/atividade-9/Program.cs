using atividade;
public class Program
{
    public static void Main(string[] args)
    {
        Fila fila = new Fila();

        fila.Enfileirar(10, 1);
        fila.Enfileirar(20, 3);
        fila.Enfileirar(30, 2);

        Console.Write("Fila atual: ");
        fila.Mostrar(); 

        int removido = fila.Desenfileirar();
        Console.WriteLine($"Desenfileirado: {removido}");

        Console.Write("Após remoção: ");
        fila.Mostrar(); 
    }
}