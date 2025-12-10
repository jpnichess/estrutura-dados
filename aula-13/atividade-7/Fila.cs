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

    public void Tamanho()
    {
        No atual = _primeiroNo;

        int contador = 0;

        while (atual != null)
        {
            atual = atual.ProximoNo;
            contador++;
        }

        Console.WriteLine("A Fila contém " + contador + " elementos.");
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

