namespace atividade;


public class Lista
{
    private No? _primeiroNo;
    private No? _ultimoNo;

    public void InserirFim(int valor)
    {
        No novo = new No(valor);

        if (_primeiroNo == null)
        {
            _primeiroNo = novo;
            _ultimoNo = novo;
            return;
        }

        _ultimoNo!.ProximoNo = novo;
        novo.Anterior = _ultimoNo;
        _ultimoNo = novo;
    }

    public void InserirInicio(int valor)
{
    No novo = new No(valor);

    if (_primeiroNo == null)
    {
        _primeiroNo = novo;
        _ultimoNo = novo;
        return;
    }

    novo.ProximoNo = _primeiroNo; 
    _primeiroNo.Anterior = novo;  
    _primeiroNo = novo;           
}

    public void MostrarLista()
    {
        No? atual = _primeiroNo;

        while (atual != null)
        {
            Console.Write($" {atual.Valor} ");
            if (atual.ProximoNo != null)
                Console.Write("|");
            atual = atual.ProximoNo;
        }

        Console.WriteLine();
    }

    public int ObterQuantidade()
    {
        No atual = _primeiroNo;

        int contador = 0;

        while (atual != null)
        {
            atual = atual.ProximoNo;
            contador++;
        }

        return contador;
    }

    public int ObterPosicao(int valor)
    {
        int pos = 0;
        No atual = _primeiroNo;

        while (atual != null)
        {
            if (atual.Valor == valor)
            {
                return pos + 1;
            }
            else
            {
                atual = atual.ProximoNo;
                pos++;
            }
        }

        return -1;
    }

}
