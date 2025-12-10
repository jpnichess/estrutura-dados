namespace aula10;

public class No
{
    public Pessoa Valor { get; set; }
    public No? ProximoNo { get; set; }

    public No(Pessoa valor)
    {
        Valor = valor;
        ProximoNo = null;
    }
}