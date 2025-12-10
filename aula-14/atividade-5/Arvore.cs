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

    public bool Contem(int valor)
    {
        return ContemRecursivo(_raiz, valor);
    }

    private bool ContemRecursivo(No? no, int valor)
    {
        if (no == null)
        {
            return false;
        }

        if (valor == no.Valor)
        {
            return true;
        }

        if (valor < no.Valor)
        {
            return ContemRecursivo(no.Esquerda, valor);
        }
        else
        {
            return ContemRecursivo(no.Direita, valor);
        }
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

    public No ObterRaiz()
    {
        return _raiz;
    }
}
