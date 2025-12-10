public class Carro
{
    private string _marca;
    private string _modelo;
    private int _ano;

    public string Marca { get; set; }
    public string Modelo { get; set; }
    public int Ano { get; set; }

    public Carro(string marca, string modelo, int ano)
    {
        _marca = marca;
        _modelo = modelo;
        _ano = ano;
    }

    public void ExibirDetalhes()
    {
        Console.WriteLine($"Carro: {Marca} {Modelo} ({Ano})");
    }

    public void AtualizarAno(int novoAno)
    {
        if (novoAno >= 1886 && novoAno <= 2025)
        {
            Ano = novoAno;
        }
        else
        {
            Console.WriteLine("Ano inválido para o carro.");
        }
    }
}
