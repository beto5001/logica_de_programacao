using System.Text.Json;
using System.Text.RegularExpressions;

using FileStream arquivo = new("musicas.csv", FileMode.Open, FileAccess.Read);
using StreamReader stream = new(arquivo);

using FileStream arquivoJson = GravandoEmUmArquivoJson(stream);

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

FileStream GravandoEmUmArquivoJson(StreamReader stream)
{
    string nomeArquivo = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "artistas.json");
    FileStream arquivoJson = new(nomeArquivo, FileMode.Create, FileAccess.Write);

    JsonSerializerOptions options = new()
    {
        WriteIndented = true
    };
    JsonSerializer.Serialize(arquivoJson, ObterMusicas(stream)
        .GroupBy(m => m.Artista)
        .Select(g => new { Artista = g.Key, Musicas = g.OrderBy(m => m.Lancamento), Total = g.Count() })
        .ToList(), options);

    Console.WriteLine("Serialização concluída!");
    return arquivoJson;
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