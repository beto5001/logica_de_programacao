using System.Text.RegularExpressions;

using FileStream arquivo = new("musicas.csv", FileMode.Open, FileAccess.Read);
using StreamReader stream = new(arquivo);

/*
    - encontrando artistas com caracteres especiais
    - encontrando títulos com duas palavras
    - encontrando títulos que começam e terminam com a mesma palavra
    - encontrando títulos com letras repetidas
    - encontrando títulos com números romanos
*/

//IEnumerable<Musica> musicas = ObterMusicas(stream).Take(20);
//ExibirMusicasEmTabela(musicas);

TitulosComNumerosRomanos();

void TitulosComNumerosRomanos()
{
    Regex regex = new(@"\b[IVXLCDM]+\b");
    IEnumerable<Musica> musicas = ObterMusicas(stream)
        .Where(m => regex.IsMatch(m.Titulo))
        .Take(20);

    ExibirMusicasEmTabela(musicas);
}

void MusicasComLetrasRepetidas()
{
    Regex regex = new(@"(\w)\1{2,}");
    IEnumerable<Musica> musicas = ObterMusicas(stream)
        .Where(m => regex.IsMatch(m.Titulo))
        .Take(20);

    ExibirMusicasEmTabela(musicas);
}

void MusicasQueComecamETerminamComAMesmaPalavra()
{
    Regex regex = new(@"^(\w+).*\1$");
    IEnumerable<Musica> musicas = ObterMusicas(stream)
        .Where(m => regex.IsMatch(m.Titulo))
        .Take(20);

    ExibirMusicasEmTabela(musicas);
}

void MusicasComDuasPalavras()
{
    Regex regex = new(@"^\w+ \w+$");
    IEnumerable<Musica> musicas = ObterMusicas(stream)
        .Where(m => regex.IsMatch(m.Titulo))
        .Take(20);

    ExibirMusicasEmTabela(musicas);
}

void ArtistasComCaracteresEspeciais()
{
    Regex regex = new Regex(@"[^a-zA-Z0-9 ]");
    IOrderedEnumerable<string> artistas = ObterMusicas(stream)
        .Where(m => regex.IsMatch(m.Artista))
        .Select(m => m.Artista)
        .Distinct()
        .OrderBy(a => a);
    foreach (var artista in artistas) Console.WriteLine(artista);
}

void ExibirMusicasEmTabela(IEnumerable<Musica> musicas)
{
    string colunaTitulo = "Titulo".PadRight(40);
    string colunaArtista = "Artista".PadRight(30);
    string colunaDuracao = "Duração".PadRight(10);
    string colunaLancamento = "Lançada Em".PadRight(15);

    Console.WriteLine($"{colunaTitulo}{colunaArtista}{colunaDuracao}{colunaLancamento}");
    string borda = "".PadRight(100, '=');
    Console.WriteLine(borda);

    foreach (Musica musica in musicas)
    {
        string duracao = string.Format("{0,-10:F3}", musica.Duracao / 60.0); //formatacao usando o método string.Format, o F3 indica que o número será formatado com 3 casas decimais, e o -10 indica que o número será alinhado à esquerda em um campo de 10 caracteres.
        //{musica.Duracao / 60.0,-10:F3} - em interpolação, o F3 indica que o número será formatado com 3 casas decimais, e o -10 indica que o número será alinhado à esquerda em um campo de 10 caracteres.
        string linha = $"{musica.Titulo,-40}{musica.Artista,-30}{duracao}{musica.Lancamento,-15:dd/MM/yyyy}";
        Console.WriteLine(linha);
    }
}

IEnumerable<Musica> ObterMusicas(StreamReader stream)
{
    string? linha = stream.ReadLine();
    while (linha is not null)
    {
        string[] partes = linha.Split(';');

        int duracao = 350;
        Match match = Regex.Match(linha, @"(\d?\d):(\d\d)");
        if (match.Success)
        {
            int minutos = int.Parse(match.Groups[1].Value);
            int segundos = int.Parse(match.Groups[2].Value);
            duracao = (minutos * 60) + segundos;
        }

        if (partes.Length == 5)
        {
            Musica musica = new()
            {
                Titulo = string.IsNullOrWhiteSpace(partes[0]) ? "Título não encontrado" : partes[0],
                Artista = string.IsNullOrWhiteSpace(partes[1]) ? "Artista não encontrado" : partes[1],
                Duracao = duracao,
                Generos = partes[3].Split(',', StringSplitOptions.TrimEntries),
                Lancamento = DateTime.TryParse(partes[4], out DateTime data) ? data : DateTime.Today
            };
            yield return musica;
        }
        linha = stream.ReadLine();
    }
}

class Musica
{
    public string Titulo { get; set; }
    public string Artista { get; set; }
    public int Duracao { get; set; }
    public IEnumerable<string> Generos { get; set; }
    public DateTime Lancamento { get; set; }

    public override string ToString()
    {
        return $"{Titulo} ({Artista}) - {Duracao}s [{Lancamento}]";
    }
}