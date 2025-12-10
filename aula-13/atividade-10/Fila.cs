namespace atividade;

public class Fila
{
    private No? _primeiro;

    public void Enfileirar(int valor, int prioridade)
    {
        No novo = new No(valor, prioridade);

        if (_primeiro == null)
        {
            _primeiro = novo;
            return;
        }

        if (prioridade > _primeiro.Prioridade)
        {
            novo.Proximo = _primeiro;
            _primeiro = novo;
            return;
        }

        No atual = _primeiro;
        while (atual.Proximo != null && atual.Proximo.Prioridade >= prioridade)
        {
            atual = atual.Proximo;
        }

        novo.Proximo = atual.Proximo;
        atual.Proximo = novo;
    }

    public int Desenfileirar()
    {
        if (_primeiro == null)
        {
            Console.WriteLine("Fila vazia!");
            return -1;
        }

        int valorRemovido = _primeiro.Valor;
        _primeiro = _primeiro.Proximo; 
        return valorRemovido;
    }

    public void Mostrar()
    {
        No? atual = _primeiro;

        while (atual != null)
        {
            Console.Write($"({atual.Valor},{atual.Prioridade}) ");
            atual = atual.Proximo;
        }

        Console.WriteLine();
    }

    
    public void Esvaziar()
    {

    No? atual = _primeiro;

    while (atual != null)
    {
        No? proximo = atual.Proximo;
        atual.Proximo = null;
        atual = proximo;
    }
        _primeiro = null;
    }

    public bool EstaVazia()
    {
        if (_primeiro == null)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
}

