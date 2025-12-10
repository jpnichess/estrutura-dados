public class Livro
{
    private string _titulo;
    private string _autor;

    public string Titulo { get; set; }
    public string Autor { get; set; }

    public Livro(string titulo, string autor)
    {
        _titulo = titulo;
        _autor = autor;
    }

    public void ExibirInfo()
    {
        Console.WriteLine($"\"{Titulo}\" de {Autor}");
    }
}
