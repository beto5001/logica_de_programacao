using System.Collections;

DiasDaSemana diasDaSemana = new();

List<Produto> carrinho =
[
    new Produto() { Nome = "Leite", Preco = 7.89 },
    new Produto() { Nome = "Manteiga", Preco = 3.45 },
    //"Domingo"
];

PercorrendoComEnumerator();

void PercorrendoDiasDaSemana()
{
    foreach (string dia in diasDaSemana)
    {
        Console.WriteLine(dia);
    }
}

void PercorrendoComEnumerator()
{
    IEnumerator<string> enumerator = diasDaSemana.GetEnumerator();
    while (enumerator.MoveNext())
    {
        string dia = enumerator.Current;
        Console.WriteLine(dia);
    }
}

void AcessandoPorIndice()
{
    //diasDaSemana[0] -- acesso por índice com início em 0
    //carrinho[0] -- acesso por índice com início em 0
}

void PercorrendoComForeach()
{
    foreach (Produto produto in carrinho)
    {
        Console.WriteLine($"Produto: {produto.Nome}");
    }
}

void PercorrendoComFor()
{
    for (int i = 0; i < carrinho.Count; i++)
    {
        Console.WriteLine($"Produto: {carrinho[i].Nome}");
    }
}

class Produto
{
    public string Nome { get; set; }
    public double Preco { get; set; }
}


class DiasDaSemana : IEnumerable<string>
{
    public IEnumerator<string> GetEnumerator()
    {
        yield return "Domingo";
        yield return "Segunda";
        yield return "Terça";
        yield return "Quarta";
        yield return "Quinta";
        yield return "Sexta";
        yield return "Sábado";
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}

class DiasDaSemanaEnumerator : IEnumerator<string>
{
    private int posicao = -1;
    private string[] dias = { "Domingo", "Segunda", "Terça", "Quarta", "Quinta", "Sexta", "Sábado" };

    public string Current => dias[posicao];

    object IEnumerator.Current => Current;

    public void Dispose()
    {
    }

    public bool MoveNext()
    {
        posicao++;
        return posicao < dias.Length;
    }

    public void Reset()
    {
        posicao = -1;
    }
}