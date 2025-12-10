namespace atividade;

public class Arvore
{
    private No? _raiz;

    public void Inserir(int valor)
    {
        _raiz = InserirRecursivo(_raiz, valor);
    }

    private No InserirRecursivo(No? no, int valor)
    {
        if (no == null)
        {
            return new No(valor);
        }

        if (valor == no.Valor)
        {
            return no;
        }

        if (valor < no.Valor)
        {
            no.Esquerda = InserirRecursivo(no.Esquerda, valor);
        }
        else
        {
            no.Direita = InserirRecursivo(no.Direita, valor);
        }

        return no;
    }

    public void ImprimirEmOrdem()
    {
        ImprimirEmOrdemRecursivo(_raiz);
        Console.WriteLine();
    }

    private void ImprimirEmOrdemRecursivo(No? no)
    {
        if (no == null)
        {
            return;
        }

        ImprimirEmOrdemRecursivo(no.Esquerda);

        Console.Write(no.Valor + " | ");

        ImprimirEmOrdemRecursivo(no.Direita);
    }

    public void ImprimirPorLargura()
    {
        if (_raiz == null)
        {
            Console.WriteLine("Árvore vazia");
            return;
        }

        Queue<No> fila = new Queue<No>();
        fila.Enqueue(_raiz);

        while (fila.Count > 0)
        {
            No noAtual = fila.Dequeue();
            Console.Write(noAtual.Valor + " ");

            if (noAtual.Esquerda != null)
            {
                fila.Enqueue(noAtual.Esquerda);
            }

            if (noAtual.Direita != null)
            {
                fila.Enqueue(noAtual.Direita);
            }
        }

        Console.WriteLine();
    }

    public No ObterRaiz()
    {
        return _raiz;
    }
}
