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

    public int Altura()
    {
        return AlturaRecursivo(_raiz);
    }

    private int AlturaRecursivo(No? no)
    {
        if (no == null)
        {
            return 0;
        }

        int alturaEsquerda = AlturaRecursivo(no.Esquerda);
        int alturaDireita = AlturaRecursivo(no.Direita);

        return 1 + Math.Max(alturaEsquerda, alturaDireita);
    }

    public No ObterRaiz()
    {
        return _raiz;
    }
}
