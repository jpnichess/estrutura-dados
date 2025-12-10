using atividade;
public class Program
{
    public static void Main(string[] args)
    {
        Fila fila = new Fila();

        fila.Enfileirar(10);
        fila.Enfileirar(20);
        fila.Enfileirar(30);

        fila.Mostrar();

        fila.Tamanho();

        fila.ObterPosicao(3);
    }
}