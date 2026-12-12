using var arquivo = new FileStream("musicas.csv", FileMode.Open, FileAccess.Read);
using var stream = new StreamReader(arquivo);


//Que strings são imutáveis em C# e modificações geram novas instâncias.
//A utilizar métodos como Replace, ToUpper, StartsWith e EndsWith para manipulação eficiente de strings.
//A importância do string pool e interning para reutilização de referências de strings literais.
//Como a imutabilidade de strings impacta a performance e garante segurança no processamento paralelo.
//A formatar strings e valores usando interpolação, PadLeft, PadRight e string.Format.
//A validar e converter strings com int.TryParse e string.IsNullOrWhiteSpace.
//A comparar strings considerando maiúsculas e minúsculas com StringComparison.OrdinalIgnoreCase.
//A encapsular funcionalidades em métodos dedicados para organização e clareza do código.


IEnumerable<Musica> musicas = ObterMusicas(stream).Take(20);
ExibirMusicasEmTabela(musicas);

//IEnumerable<Musica> musicas = ObterMusicas(stream)
//    .Where(m => m.Titulo.StartsWith('T'))
//    .Take(50);

//ExibirMusicas(musicas);

//string titulo = "Músicas do arquivo";
//foreach (char letra in titulo) 
//    Console.WriteLine(letra);



void Interning()
{
    string artista1 = "Coldplay"; //faz o interning
    string artista2 = "Coldplay"; //não faz o interning
    string artista3 = new string("Coldplay"); //não faz o interning por que é uma nova instância de string na heap
    Console.WriteLine(ReferenceEquals(artista1, artista3));
    Console.WriteLine(artista1 == artista2);
    Console.WriteLine(ReferenceEquals(artista1, artista2));
    var artista4 = "COLDPLAY";
    var artista5 = artista1.ToUpper();
    Console.WriteLine(ReferenceEquals(artista1, artista4));
}

void ComparandoStrings(StreamReader stream)
{
    IEnumerable<Musica> musicas = ObterMusicas(stream)
        .Where(musica => musica.Artista.Equals("COLDPLAY", StringComparison.OrdinalIgnoreCase))
        //.Where(m => m.Artista.ToUpper() == "COLDPLAY")
        .Take(20);

    // métodos que utilizam StringComparison
    "Coldplay".Equals("coldplay", StringComparison.OrdinalIgnoreCase);
    "Coldplay".StartsWith("cold", StringComparison.OrdinalIgnoreCase);
    "Coldplay".EndsWith("coldplay", StringComparison.OrdinalIgnoreCase);
    "Coldplay".IndexOf("coldplay", StringComparison.OrdinalIgnoreCase);
    "Coldplay".Contains("OLD", StringComparison.OrdinalIgnoreCase);
    "Coldplay".Replace("cold", "warm", StringComparison.OrdinalIgnoreCase);

    ExibirMusicasEmTabela(musicas);
}

void AlterandoOTitulo()
{
    Musica? musica = ObterMusicas(stream)
    .Where(m => m.Titulo.StartsWith('T'))
    .FirstOrDefault();

    if (musica is not null)
    {
        Console.WriteLine("Título da música: " + musica.Titulo); // concatenação tradicional
        Console.WriteLine($"Título da música: {musica.Titulo}"); // interpolação
        musica.Titulo = musica.Titulo.Replace("The ", ""); // imutabilidade
        musica.Titulo = musica.Titulo.ToUpper();
        Console.WriteLine($"Título da música: {musica.Titulo}"); // interpolação
    }
}

void ExibirMusicas(IEnumerable<Musica> musicas)
{
    string titulo = "\nMúsicas do arquivo:";
    Console.WriteLine(titulo);

    foreach (Musica musica in musicas)
    {
        string
            linha = $"\t- {musica.Titulo} ({musica.Artista}) - {musica.Duracao}s [{musica.Lancamento}]";
        Console.WriteLine(linha);
    }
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

        if (partes.Length == 5)
        {
            Musica musica = new()
            {
                Titulo = string.IsNullOrWhiteSpace(partes[0]) ? "Título não encontrado" : partes[0],
                Artista = string.IsNullOrWhiteSpace(partes[1]) ? "Artista não encontrado" : partes[1],
                Duracao = int.TryParse(partes[2], out int duracao) ? duracao : 350,
                Generos = partes[3].Split(',', StringSplitOptions.TrimEntries),
                Lancamento = DateTime.TryParse(partes[4], out DateTime data) ? data : DateTime.Today
            };
            yield return musica;
        }
        linha = stream.ReadLine();
    }
}

static void ValidandoSenha()
{
    string senha = "Teste$123";

    int totalCaracteres = senha.Length;
    int totalLetrasMaiusculas = senha.Count(c => char.IsUpper(c));
    int totalLetrasMinusculas = senha.Count(c => char.IsLower(c));
    int totalNumeros = senha.Count(c => char.IsDigit(c));
    int totalSimbolos = senha.Count(c => !char.IsLetterOrDigit(c));

    if (totalCaracteres < 8 ||
        totalLetrasMaiusculas == 0 ||
        totalLetrasMinusculas == 0 ||
        totalNumeros == 0 ||
        totalSimbolos == 0)
    {
        Console.WriteLine("A senha digitada é fraca!");
    }
    else
    {
        Console.WriteLine("A senha digitada é forte!");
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