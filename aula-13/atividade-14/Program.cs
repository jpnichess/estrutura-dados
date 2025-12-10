using atividade;

public class Program
{
    public static void Main(string[] args)
    {
        Pilha pilha = new Pilha();

        string operacao1 = "(A+B)(C-D)";
        string operacao2 = "(A+B(C-D)";

        Console.WriteLine(
            $"{operacao1}: {(pilha.VerificarBalanceada(operacao1) ? "Balanceada" : "Não balanceada")}"
        );

        Console.WriteLine(
            $"{operacao2}: {(pilha.VerificarBalanceada(operacao2) ? "Balanceada" : "Não balanceada")}"
        );
    }
}
