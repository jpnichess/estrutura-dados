public class Aluno
{
    private string _nome;
    private double _nota;

    public string Nome { get; set; }
    public double Nota { get; set; }

    public Aluno(string nome, double idade)
    {
        _nome = nome;
        _nota = nota;
    }

    public bool Aprovado()
    {
        if (Nota >= 6)
        {
            return false;
        }
        else
        {
            return true;
        }
    }
}
