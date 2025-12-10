using atividade;

public class No
{
    public char Valor { get; set; }
    public No? ProximoNo { get; set; }

    public No(char valor)
    {
        Valor = valor;
    }
}
