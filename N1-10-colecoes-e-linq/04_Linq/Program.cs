/*
    Seja um arquivo com músicas em formato CSV (Comma Separated Values). 

    Implemente as funções abaixo:
    //     [ ] Leia-o como uma coleção de músicas
    //     [ ] Filtre a coleção por artista (por ex. Coldplay, Metallica, AC/DC)
    //     [ ] Filtre a coleção por gênero (por ex. rock)
    //     [ ] Filtre a coleção por duração (por ex. maiores que 5 minutos)
    //     [ ] Ordene a coleção por artista
    //     [ ] Ordene a coleção por artista e em seguida por músicas com duração crescente
    //     [ ] Crie uma coleção de artistas e suas músicas
    //     [ ] Informe a duração média das músicas da coleção
    //     [ ] Informe a duração total das músicas da coleção
    //     [ ] Informe qual artista tem mais músicas na coleção
*/





/*
    Fluxo Padrão: Estágio 1 (Origem Dados) > Estágio 2 > ... > Estágio N

    LINQ - Categorias de operações para manipulação de coleções
    ============================================================

    Filtro (+)      | coleção c/ tam menor/igual atendendo condição | Where, Distinct
    Projeção (+)    | coleção transformada, do mesmo tipo ou não     | Select, SelectMany
    Ordenação (+)   | coleção ordenada pela expressão lambda        | OrderBy, ThenBy
    Agregação (*)   | valor único a partir de operação de acúmulo   | Sum, Min, Max
    Agrupamento (+) | coleção de grupos onde a chave é o argumento  | GroupBy
    Elementos (*)   | elemento único T a partir do argumento        | First, Last, MinBy
    Existência (*)  | booleano a partir da operação e argumento     | All, Any, Contains
    Conversão (*)   | coleção em outra estrutura                    | ToList, ToArray

    + operações avalidas sob demanda (yield)
    * operações avalidas imediatamente
*/


FileStream arquivo = new("musicas.csv", FileMode.Open, FileAccess.Read);
using StreamReader stream = new(arquivo);

IEnumerable<Musica> musicas = ObterMusicas(stream);
ExibirMusicas(musicas);

Console.WriteLine();

OperacoesDeVerificacaoDeExistencia(stream);




void OperacoesDeVerificacaoDeExistencia(StreamReader stream)
{
    List<Musica> musicas = ObterMusicas(stream).ToList();

    IEnumerable<IGrouping<string, Musica>> artistas = musicas
        .GroupBy(m => m.Artista)
        .Where(g => g.Any(m => m.Duracao >= 540));

    foreach (var artista in artistas)
    {
        Console.WriteLine($"\t- {artista.Key}");
    }

    IEnumerable<IGrouping<string, Musica>> reggae = musicas
        .GroupBy(m => m.Artista)
        .Where(g => g.Any(m => m.Generos.Contains("Reggae")));

    foreach (var artista in reggae)
    {
        Console.WriteLine($"\t- {artista.Key}");
    }
}

void OperacoesDeObtencaoDeElementos(StreamReader stream)
{
    List<Musica> musicas = ObterMusicas(stream).ToList();

    Musica primeiraMusica = musicas.First();
    Console.WriteLine($"A primeira música é {primeiraMusica.Titulo}");

    var maiorDuracao = musicas.MaxBy(m => m.Duracao);
    if (maiorDuracao is not null)
    {
        Console.WriteLine($"A música com maior duração é {maiorDuracao.Titulo} com {maiorDuracao.Duracao} segundos.");
    }

    var artistaComMaiorQtdeMusicas = ObterMusicas(stream)
    .GroupBy(m => m.Artista)
    .Select(g => new { Artista = g.Key, Musicas = g, Total = g.Count() })
    .MaxBy(a => a.Total);

    if (artistaComMaiorQtdeMusicas is not null)
    {
        Console.WriteLine($"O artista com maior qtde de músicas é {artistaComMaiorQtdeMusicas.Artista} com {artistaComMaiorQtdeMusicas.Total} músicas!");
    }
}

void OperacoesDeAgrupamento(StreamReader stream)
{
    IEnumerable<IGrouping<string, Musica>> artistas = ObterMusicas(stream)
        .GroupBy(m => m.Artista);

    Console.WriteLine($"\nExibindo as músicas de cada artista:");
    foreach (IGrouping<string, Musica>? artista in artistas.Take(5))
    {
        Console.WriteLine($"Artista: {artista.Key} com {artista.Count()} músicas");
        foreach (Musica musica in artista)
        {
            Console.WriteLine($"\t - {musica.Titulo}");
        }
    }
}

void EstatisticasDeMusicas(StreamReader stream)
{
    List<Musica> musicas = ObterMusicas(stream).ToList();

    Console.WriteLine($"\nExistem {musicas.Count()} músicas na coleção.");
    Console.WriteLine($"\nExistem {musicas.Count(m => m.Duracao >= 600)} músicas com mais do que 10 minutos na coleção.");
    Console.WriteLine($"\nA música com menor duração da coleção leva {musicas.Min(m => m.Duracao)} segundos.");
    Console.WriteLine($"\nA música com maior duração da coleção leva {musicas.Max(m => m.Duracao)} segundos.");
    Console.WriteLine($"\nA duração média das músicas da coleção é {musicas.Average(m => m.Duracao)} segundos.");
    Console.WriteLine($"\nVocê vai levar {musicas.Sum(m => m.Duracao) / (3600 * 24)} dias para ouvir toda a coleção!");
}

void OperacoesDeProjecao2(StreamReader stream)
{
    IOrderedEnumerable<string> generos = ObterMusicas(stream)
        .SelectMany(m => m.Generos) // projeção
        .Distinct()
        .OrderBy(g => g);

    foreach (string genero in generos)
    {
        Console.WriteLine(genero);
    }
}

void OperacoesDeProjecao()
{
    IOrderedEnumerable<string> artistas = ObterMusicas(stream)
    .Select(m => m.Artista)
    .Distinct()
    .OrderBy(a => a);

    foreach (var artista in artistas)
    {
        Console.WriteLine(artista);
    }

}

void OperacoesDeFiltroEOrdenacao(StreamReader stream)
{
    var musicasDoColdplay =
        ObterMusicas(stream)
            .Where(musica => musica.Artista == "Coldplay") // 2. filtragem por artista
            .OrderBy(musica => musica.Titulo)
            .Skip(5 * 2)
            .Take(5);
    ExibirMusicas(musicasDoColdplay);
}

void ExibirMusicas(IEnumerable<Musica> musicas)
{
    int contador = 1;
    Console.WriteLine($"\nExibindo as músicas:");

    foreach (Musica musica in musicas)
    {
        Console.WriteLine($"{contador++}\t - {musica.Titulo}({musica.Artista}) - {musica.Duracao} seg");
        contador++;

        if (contador > 10)
            break;
    }
}

IEnumerable<Musica> ObterMusicas(StreamReader stream)
{
    string? linha = stream.ReadLine();
    while (linha is not null)
    {
        string[] partes = linha.Split(';');
        Musica musica = new()
        {
            Titulo = partes[0],
            Artista = partes[1],
            Duracao = Convert.ToInt32(partes[2]),
            Generos = partes[3].Split(',').Select(g => g.Trim())
        };

        yield return musica;

        linha = stream.ReadLine();
    }
    Console.WriteLine("Chegou ao fim do processamento");
}


class Musica
{
    public string Titulo { get; set; }
    public string Artista { get; set; }
    public int Duracao { get; set; }
    public IEnumerable<string> Generos { get; set; }
}