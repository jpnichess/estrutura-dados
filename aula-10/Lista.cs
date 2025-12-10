namespace aula10;

public class Lista
{
    private No? _primeiroNo;

    public Lista()
    {
        _primeiroNo = null;
    }

    public void AdicionarPessoa(Pessoa pessoa)
    {
        No novoNo = new No(pessoa);

        if (_primeiroNo == null)
        {
            _primeiroNo = novoNo;
        }
        else
        {
            No atual = _primeiroNo;
            while (atual.ProximoNo != null)
            {
                atual = atual.ProximoNo;
            }
            atual.ProximoNo = novoNo;
        }
    }

    public Pessoa? LocalizarPorNome(string nome)
    {
        No? atual = _primeiroNo;

        while (atual != null)
        {
            if (atual.Valor.Nome.Contains(nome, StringComparison.OrdinalIgnoreCase))
            {
                return atual.Valor;
            }
            atual = atual.ProximoNo;
        }

        return null;
    }

    public Pessoa? LocalizarPorCodigo(string codigo)
    {
        No? atual = _primeiroNo;

        while (atual != null)
        {
            if (atual.Valor.Codigo == codigo)
            {
                return atual.Valor;
            }
            atual = atual.ProximoNo;
        }

        return null;
    }

    public void RemoverPessoa(Pessoa pessoa)
    {
        if (_primeiroNo == null)
        {
            return;
        }

        if (_primeiroNo.Valor == pessoa)
        {
            _primeiroNo = _primeiroNo.ProximoNo;
            return;
        }

        No? atual = _primeiroNo;
        while (atual.ProximoNo != null)
        {
            if (atual.ProximoNo.Valor == pessoa)
            {
                atual.ProximoNo = atual.ProximoNo.ProximoNo;
                return;
            }
            atual = atual.ProximoNo;
        }
    }

    public int Quantidade()
    {
        int contador = 0;
        No? atual = _primeiroNo;

        while (atual != null)
        {
            contador++;
            atual = atual.ProximoNo;
        }

        return contador;
    }

    public void ListarTodas()
    {
        No? atual = _primeiroNo;
        Pessoa pessoa;
        while (atual != null)
        {
            pessoa = atual.Valor;

            Console.WriteLine($"{pessoa.Codigo} - {pessoa.Nome}");

            atual = atual.ProximoNo;
        }
    }
}