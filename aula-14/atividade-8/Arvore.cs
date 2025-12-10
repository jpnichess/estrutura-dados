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

    public int ContarFolhas()
    {
        return ContarFolhasRecursivo(_raiz);
    }

    private int ContarFolhasRecursivo(No? no)
    {
        if (no == null)
        {
            return 0;
        }

        if (no.Esquerda == null && no.Direita == null)
        {
            return 1;
        }
        return ContarFolhasRecursivo(no.Esquerda) + ContarFolhasRecursivo(no.Direita);
    }

    public No ObterRaiz()
    {
        return _raiz;
    }
}
