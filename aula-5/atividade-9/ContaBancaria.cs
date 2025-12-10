public class ContaBancaria
{
    private string _titular;
    private double _saldo;

    public string Titular
    {
        get { return _titular; }
    }

    public double Saldo
    {
        get { return _saldo; }
    }

    public ContaBancaria(string titular, double saldoInicial)
    {
        _titular = titular;
        _saldo = saldoInicial;
    }

    public void Depositar(double valor)
    {
        _saldo += valor;
    }

    public bool Sacar(double valor)
    {
        if (_saldo < valor)
        {
            return false;
        }
        else
        {
            _saldo -= valor;
            return true;
        }
    }

    public void ExibirSaldo()
    {
        Console.WriteLine($"Titular: {_titular} - Saldo: R${_saldo}");
    }
}
