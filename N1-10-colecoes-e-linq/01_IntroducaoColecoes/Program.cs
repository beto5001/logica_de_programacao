using System.Collections;


//A diferença entre Arrays e Listas em C#, incluindo suas capacidades de redimensionamento.
//O uso de Generics para garantir segurança de tipo em coleções no C#.
//A utilização do foreach para simplificar a iteração sobre coleções.
//O uso do yield para criar iteradores de forma concisa e eficiente no C#.
//A implementação de classes iteráveis personalizadas com as interfaces IEnumerable<T> e IEnumerator<T>.
//A importância de métodos como MoveNext, Reset e Current para gerenciar iterações.
//Como encapsular lógica utilizando métodos para melhorar a organização do código.
//O impacto positivo do yield na performance e otimização de memória ao lidar com coleções grandes.

DiasDaSemana diasDaSemana = new();

List<Produto> carrinho =
[
    new Produto() { Nome = "Leite", Preco = 7.89 },
    new Produto() { Nome = "Manteiga", Preco = 3.45 },
    //"Domingo"
];



void PercorrendoDiasDaSemana()
{
    foreach (string dia in diasDaSemana)
    {
        Console.WriteLine(dia);
    }
}

IEnumerable<int> pares = NumerosParesComYield(10000);
int contador = 0;

foreach (int par in pares)
{
    contador++;
    Console.WriteLine($"Contando: {par}");

    if (contador > 200)
        break;
}


IEnumerable<int> NumerosParesComYield(int limite)
{
    int i = 0;
    while (true)
    {
        Console.WriteLine($"Processando elemento {i}...");
        yield return i * 2;
        
        if (i > 100)
        {
            Console.WriteLine("Saindo do Enumerator");
            yield break;
        }

        i++;
    }
}

IEnumerable<int> NumerosParesSemYield(int limite)
{
    List<int> lista = [];

    for (int i = 0; i < limite; i++)
    {
        Console.WriteLine($"Processando elemento {i}...");
        lista.Add(i * 2);
    }
    return lista;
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


