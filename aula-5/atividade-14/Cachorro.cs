public class Cachorro
{
    private string _nome;
    private string _raca;

    public string Nome { get; set; }
    public string Raca { get; set; }

    public Cachorro(string nome, string raca)
    {
        _nome = nome;
        _raca = raca;
    }

    public void Latir()
    {
        Console.WriteLine($"Au Au! Eu sou {_nome} ({_raca}).");
    }
}
