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

    public void MostrarLista()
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

    public void MostrarInverso()
    {
        No? atual = _ultimoNo;

        while (atual != null)
        {
            Console.Write($"{atual.Valor}");

            if (atual.Anterior != null)
                Console.Write(" | ");
            atual = atual.Anterior;
        }

        Console.WriteLine();
    }
}
