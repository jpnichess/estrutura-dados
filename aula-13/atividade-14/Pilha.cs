namespace atividade;

public class Pilha
{
    private No? _topo;

    public void Empilhar(int valor)
    {
        No novo = new No(valor);
        novo.ProximoNo = _topo;
        _topo = novo;
    }

    public bool VerificarBalanceada(string operacao)
    {
        _topo = null;

        foreach (char caractere in operacao)
        {
            if (caractere == '(')
            {
                Empilhar(caractere);
            }
            else if (caractere == ')')
            {
                if (_topo == null)
                    return false; 

                _topo = _topo.ProximoNo;
            }
        }

        return _topo == null;
    }

    public void Mostrar()
    {
        No? atual = _topo;
        while (atual != null)
        {
            Console.Write($"{atual.Valor} ");
            atual = atual.ProximoNo;
        }
        Console.WriteLine();
    }
}
