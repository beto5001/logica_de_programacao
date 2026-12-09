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


//Como utilizar FileStream e StreamReader para ler arquivos e utilizar a cláusula using para gerenciar recursos.
//A criar métodos que retornam IEnumerable<T> utilizando yield return para processar dados sob demanda.
//A converter tipos em C#, usando Convert.ToInt32.
//A criar métodos de extensão e utilizar delegates em C# para aplicar filtros em coleções de forma modular.
//A usar expressões lambda para simplificar métodos em C#.
//A manipular coleções usando a biblioteca LINQ para realizar operações de filtragem e transformação.
//A encadear operações em coleções usando métodos de extensão para criar pipelines de dados.
//A construir filtros dinâmicos usando expressõe


FileStream arquivo = new("musicas.csv", FileMode.Open, FileAccess.Read);
using StreamReader stream = new(arquivo);


IEnumerable<Musica> musicas = ObterMusicas(stream);
ExibirMusicas(musicas);

IEnumerable<Musica> musicasDoColdplay = musicas.Where(musica => musica.Titulo.StartsWith('C'))
                                               .Where(m => m.Duracao < 350);
ExibirMusicas(musicasDoColdplay);



bool FiltrarPorArtista(Musica musica) => musica.Artista == "Coldplay";
bool FiltrarPorMetallica(Musica musica) => musica.Artista == "Metallica";
bool FiltrarMaisLongas(Musica m) => m.Duracao >= 400;

IEnumerable<Musica> FiltrarPorColdplay(IEnumerable<Musica> musicas)
{
    foreach (Musica musica in musicas)
    {
        if (musica.Artista == "Coldplay") yield return musica;
    }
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
            Duracao = Convert.ToInt32(partes[2])
        };        
        
        yield return musica;

        linha = stream.ReadLine();
    }
}

static class MusicasExtensions
{
    //public static IEnumerable<Musica> FiltrarPor(this IEnumerable<Musica> musicas, string artista)
    //{
    //    foreach (var musica in musicas)
    //    {
    //        if (musica.Artista == artista) 
    //            yield return musica;
    //    }
    //}

    //public static IEnumerable<Musica> FiltrarMaisLongasQue(this IEnumerable<Musica> musicas, int duracao)
    //{
    //    foreach (var musica in musicas)
    //    {
    //        if (musica.Duracao >= duracao) 
    //            yield return musica;
    //    }
    //}

    public static IEnumerable<Musica> FiltrarPor(this IEnumerable<Musica> musicas, Func<Musica, bool> condicao)
    {
        foreach (var musica in musicas)
        {
            if (condicao(musica)) yield return musica;
        }
    }

    public static IEnumerable<T> FiltrarPor<T>(this IEnumerable<T> colecao, Func<T, bool> condicao)
    {
        foreach (T elemento in colecao)
        {
            if (condicao(elemento)) 
                yield return elemento;
        }
    }
}

class Musica
{
    public string Titulo { get; set; }
    public string Artista { get; set; }
    public int Duracao { get; set; }
}