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

    public int Desempilhar()
    {
        if (_topo == null)
        {
            return -1;
        }

        int valor = _topo.Valor;
        _topo = _topo.ProximoNo;
        return valor;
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
