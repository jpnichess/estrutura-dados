using atividade;

public class No
{
    public int Valor { get; set; }
    public int Prioridade { get; set; }
    public No? Proximo { get; set; }

    public No(int valor, int prioridade)
    {
        Valor = valor;
        Prioridade = prioridade;
        Proximo = null;
    }
}
