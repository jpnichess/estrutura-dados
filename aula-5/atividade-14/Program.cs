using System;

namespace atividade14
{
    class Program
    {
        public static void Main(string[] args)
        {
            Cachorro c1 = new Cachorro("Toby", "SRD");
            Cachorro c2 = new Cachorro("Luna", "Labrador");

            c1.Latir();
            c2.Latir();
        }
    }
}
