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

    public string ConverterDecimal(int numero)
    {
        if (numero == 0)
            return "0";

        while (numero > 0)
        {
            int resto = numero % 2;
            No novo = new No(resto);
            novo.ProximoNo = _topo;
            _topo = novo;
            numero = numero / 2;
        }

        string binario = "";
        No? atual = _topo;
        while (atual != null)
        {
            binario += atual.Valor;
            atual = atual.ProximoNo;
        }

        return binario;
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
