using atividade;

public class No
{
    public int Valor { get; set; }
    public No ProximoNo { get; set; }

    public No(int valor)
    {
        Valor = valor;
    }
}
