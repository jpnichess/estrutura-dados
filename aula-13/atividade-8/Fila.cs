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

    public Fila Clonar()
{
    Fila clonado = new Fila();

    if (_primeiroNo == null)
        return clonado;

    No atual = _primeiroNo;

    while (atual != null)
    {
        clonado.Enfileirar(atual.Valor);

        atual = atual.ProximoNo;
    }

    return clonado;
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

