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

    public void RemoverValor(int valor)
{
    No? atual = _primeiroNo;

    if (atual == null)
        {
            Console.WriteLine("Lista vazia.");      
        return;

        }

    while (atual != null && atual.Valor != valor)
    {
        atual = atual.ProximoNo;
    }

    if (atual == null)
        return;

    if (atual == _primeiroNo)
    {
        _primeiroNo = atual.ProximoNo;
        if (_primeiroNo != null)
            _primeiroNo.Anterior = null;
        else
            _ultimoNo = null; 
        return;
    }

    if (atual == _ultimoNo)
    {
        _ultimoNo = atual.Anterior;
        _ultimoNo.ProximoNo = null;
        return;
    }

    atual.Anterior!.ProximoNo = atual.ProximoNo;
    atual.ProximoNo!.Anterior = atual.Anterior;
}

}
