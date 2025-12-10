public class Pessoa
{
    private string _nome;
    private int _idade;

    public string Nome { get; set; }
    public int Idade { get; set; }

    public Pessoa(string nome, int idade)
    {
        _nome = nome;
        _idade = idade;
    }
}
