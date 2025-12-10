namespace atividade;

public class Fila
{
    private No _primeiroNo;
    private No _ultimoNo;

    public void Enfileirar(int valor)
    {
        No novo = new No(valor);

        if (_primeiroNo == null)
        {
            _primeiroNo = novo;
            return;
        }

        No atual = _primeiroNo;

        while (atual.ProximoNo != null)
        {
            atual = atual.ProximoNo;
        }

        atual.ProximoNo = novo;
    }
    
    public int Desenfileirar()
{
    if (_primeiroNo == null)
    {
        Console.WriteLine("Fila vazia.");
        return -1; 
    }

    int valorRemovido = _primeiroNo.Valor;
    _primeiroNo = _primeiroNo.ProximoNo;

        if (_primeiroNo == null)
        {
            _ultimoNo = null;
        }

    return valorRemovido;
}


    public void Mostrar()
    {
        No? atual = _primeiroNo;

        while (atual != null)
        {
            Console.Write($"{atual.Valor}");
            if (atual.ProximoNo != null)
                Console.Write(" | ");
            atual = atual.ProximoNo;
        }

        Console.WriteLine();
    }
}

