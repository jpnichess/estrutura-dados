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

    public void Inserir(int valor, int pos)
    {
        No novo = new No(valor);

        if (pos <= 0)
        {
            novo.ProximoNo = _primeiroNo;
            _primeiroNo = novo;
            return;
        }

        No atual = _primeiroNo;
        int contador = 0;

        while (atual.ProximoNo != null && contador < pos - 1)
        {
            atual = atual.ProximoNo;
            contador++;
        }

        if (atual == null)
        {
            novo = atual.ProximoNo;
            return;
        }

        novo.ProximoNo = atual.ProximoNo;
        atual.ProximoNo = novo;
    }
}
