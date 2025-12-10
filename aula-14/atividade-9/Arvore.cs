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

    public bool Remover(int valor)
    {
        if (!Contem(valor))
        {
            return false;
        }

        _raiz = RemoverRecursivo(_raiz, valor);
        return true;
    }

    private No? RemoverRecursivo(No? no, int valor)
    {
        if (no == null)
        {
            return null;
        }

        if (valor < no.Valor)
        {
            no.Esquerda = RemoverRecursivo(no.Esquerda, valor);
            return no;
        }

        if (valor > no.Valor)
        {
            no.Direita = RemoverRecursivo(no.Direita, valor);
            return no;
        }

        if (no.Esquerda == null && no.Direita == null)
        {
            return null;
        }

        if (no.Esquerda == null)
        {
            return no.Direita;
        }

        return no;
    }

    public No ObterRaiz()
    {
        return _raiz;
    }
}
