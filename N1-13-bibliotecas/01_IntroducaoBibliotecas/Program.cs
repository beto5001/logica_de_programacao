using Newtonsoft.Json;

string nome = "Alberto";
string[] musicasFavoritas = ["Jorge da Capadócia", "Aquarela", "Trem das Onze"] ;
string json = JsonConvert.SerializeObject(musicasFavoritas, Formatting.Indented);


string nomeDoArquivo = $"musicas-favoritas-{nome}.json";

File.WriteAllText(nomeDoArquivo, json);
Console.WriteLine($"O arquivo Json foi criado com sucesso! {Path.GetFullPath(nomeDoArquivo)}");
Console.WriteLine(json);
