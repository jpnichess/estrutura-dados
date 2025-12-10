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

    public int ContarNos()
    {
        return ContarNosRecursivo(_raiz);
    }

    private int ContarNosRecursivo(No? no)
    {
        if (no == null)
        {
            return 0;
        }

        return 1 + ContarNosRecursivo(no.Esquerda) + ContarNosRecursivo(no.Direita);
    }


    public No ObterRaiz()
    {
        return _raiz;
    }
}
