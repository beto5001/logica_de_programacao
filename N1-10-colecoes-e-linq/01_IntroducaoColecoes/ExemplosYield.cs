// Para executar um exemplo, adicione uma destas chamadas no Program.cs:
// ExemplosYield.ExecutarPausaEContinuacao();
// ExemplosYield.ProcurarNoArquivo(@"caminho\para\contas.txt", "Gustavo");

static class ExemplosYield
{
    public static void ExecutarPausaEContinuacao()
    {
        foreach (var numero in GerarNumeros())
        {
            Console.WriteLine($"Recebi: {numero}");
        }
    }

    private static IEnumerable<int> GerarNumeros()
    {
        Console.WriteLine("Começou");
        yield return 1;

        Console.WriteLine("Continuou");
        yield return 2;

        Console.WriteLine("Terminou");
    }

    public static void ProcurarNoArquivo(string caminho, string nome)
    {
        foreach (var linha in LerLinhas(caminho))
        {
            if (linha.Contains(nome))
            {
                Console.WriteLine(linha);
                break;
            }
        }
    }

    private static IEnumerable<string> LerLinhas(string caminho)
    {
        using var leitor = new StreamReader(caminho);

        string? linha;
        while ((linha = leitor.ReadLine()) != null)
        {
            yield return linha;
        }
    }
}
