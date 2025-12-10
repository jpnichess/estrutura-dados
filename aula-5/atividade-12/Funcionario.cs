public class Funcionario
{
    private string _nome;
    private double _salario;

    public string Nome
    {
        get { return _nome; }
    }

    public double Salario
    {
        get { return _salario; }
    }

    public Funcionario(string nome, double salario)
    {
        _nome = nome;
        _salario = salario;
    }

    public double AumentarSalario(double percentual)
    {
        double aux;
        aux = (_salario / 100) * percentual;

        _salario += aux;
        return _salario;
    }
}
