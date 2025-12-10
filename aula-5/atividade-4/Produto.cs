public class Produto
{
    private string _nome;
    private double _preco;

    public string Nome { get; set; }
    public double Preco { get; set; }

    public Produto(string nome, double preco)
    {
        _nome = nome;
        _preco = preco;
    }

    public void ExibirInfo()
    {
        Console.WriteLine($"Produto: {Nome} - Preço: {Preco}");
    }
}
