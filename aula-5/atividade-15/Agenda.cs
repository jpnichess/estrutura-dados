public class Agenda
{
    private Pessoa _contato;
    public Pessoa Contato
    {
        get { return _contato; }
    }

    public Agenda(Pessoa contato)
    {
        _contato = contato;
    }

    public void MostrarContato()
    {
        Console.WriteLine($"Contato: {_contato.Nome}, {_contato.Idade} anos");
    }
}
