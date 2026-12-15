using _03_Consumindo_Bibliotecas;
using ReportGenerator;
using ScreenSound_04.Modelos;
using System.Text.Json;


using HttpClient client = new();

try
{
    string resposta = await client.GetStringAsync("https://guilhermeonrails.github.io/api-csharp-songs/songs.json");
    var musicas = JsonSerializer.Deserialize<List<Musica>>(resposta)!;

    List<Dictionary<string, string>> reportData = [];

    foreach (var musica in musicas)
    {
        Dictionary<string, string> record = new()
        {
                { "Nome", musica.Nome },
                { "Artista", musica.Artista },
                { "Genero", musica.Genero },
                { "Tonalidade", musica.Tonalidade }
        };

        reportData.Add(record);
    }

    CSVGenerator reportGenerator = new(reportData);
    string local = reportGenerator.GenerateCSV("musicas.csv");
}
catch (Exception ex)
{
    Console.WriteLine($"Temos um problema: {ex.Message}");
}
