using System;

namespace atividade15
{
    class Program
    {
        public static void Main(string[] args)
        {
            Pessoa p = new Pessoa("Bianca", 22);
            Agenda a = new Agenda(p);
            a.MostrarContato();
        }
    }
}
