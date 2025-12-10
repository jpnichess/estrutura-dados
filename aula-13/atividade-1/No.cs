namespace atividade;

public class No
{
    public int Valor { get; set; }
    public No Anterior { get; set; }
    public No ProximoNo { get; set; }
 
    public No(int valor)
    {
        Valor = valor;
        Anterior = null;
        ProximoNo = null;
    }
}