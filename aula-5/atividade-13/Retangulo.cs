public class Retangulo
{
    private double _largura;
    private double _altura;

    public string Largura { get; set; }
    public double Altura { get; set; }

    public Retangulo(double largura, double altura)
    {
        _largura = largura;
        _altura = altura;
    }

    public double CalcularArea()
    {
        double resultado = _largura * _altura;
        return resultado;
    }

    public double CalcularPerimetro()
    {
        double resultado = (_largura * 2) + (_altura * 2);
        return resultado;
    }
}
