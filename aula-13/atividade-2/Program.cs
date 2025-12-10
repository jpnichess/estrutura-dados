using atividade;
public class Program
{
    public static void Main(string[] args)
    {
        Lista lista = new Lista();

        lista.InserirFim(10);
        lista.InserirFim(20);
        lista.InserirFim(30);

        lista.InserirInicio(5);

        lista.MostrarLista();

    }
}