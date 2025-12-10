namespace atividade;

public class Pilha
{
    private No? _topo;

    public void Empilhar(char valor)
    {
        No novo = new No(valor);
        novo.ProximoNo = _topo;
        _topo = novo;
    }

    public string ReverterString(string palavra)
    {
        foreach (char letra in palavra)
        {
            Empilhar(letra);
        }

        string invertida = "";

        while (_topo != null)
        {
            invertida += _topo.Valor;
            _topo = _topo.ProximoNo;
        }

        return invertida;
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
