using atividade;
public class Program
{
    public static void Main(string[] args)
    {
        Fila fila1 = new Fila();

        fila1.Enfileirar(10);
        fila1.Enfileirar(20);
        fila1.Enfileirar(30);

        Fila fila2 = fila1.Clonar();

        fila1.Enfileirar(40);

        fila1.Mostrar();
        fila2.Mostrar();
    }
}