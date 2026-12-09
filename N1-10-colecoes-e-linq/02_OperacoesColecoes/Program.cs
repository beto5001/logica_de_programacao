/*
Seja um aplicativo de gerenciamento de músicas onde os usuários podem organizar suas faixas
favoritas em playlists personalizadas. Para cada playlist, é essencial que o usuário tenha
controle total sobre a sequência de reprodução das músicas, permitindo reordená-las
livremente a qualquer momento. Além disso, o aplicativo precisa oferecer a funcionalidade de
reprodução aleatória para uma playlist específica, proporcionando uma experiência de audição
dinâmica e variada, sem, contudo, alterar a ordem original que o usuário definiu. O desafio
é criar uma estrutura robusta que suporte a adição e remoção eficiente de músicas, a
reordenação flexível dentro das playlists e a seleção de faixas tanto em modo sequencial
quanto aleatório.


Funcoes que vamos implementar:
// [x] Criar as classes para musicas e playlist
// [x] Listar musicas da playlist
// [x] Adicionar musica à playlist
// [x] Obter uma musica especifica da playlist
// [x] Remover musica da playlist
// [x] Tocar uma musica aleatoria da playlist
// [x] Reordenar musicas segundo alguma logica especifica (ex. duracao)
// [x] Uma playlist nao pode ter musicas repetidas
// [X] Exibir as 3 musicas mais tocadas em todas as playlists (ranking)
// [x] Player de musica com:
// [x] - Fila de reproducao (para musicas avulsas e/ou playlists)
// [x] - Historico de reproducao
*/


//A criar e gerenciar coleções em C# utilizando ICollection<T>, List, HashSet, Queue e Stack.
//A implementar e sobrescrever métodos para manipular listas, incluindo busca, adição e remoção de elementos.
//A utilizar interfaces como IComparable e IComparer<T> para definir lógica de ordenação e comparação.
//A adotar estruturas de HashSet para evitar duplicação, implementando Equals e GetHashCode.
//A integrar dicionários para rastrear e contar aparições de itens, permitindo análise quantitativa.
//A implementar uma fila de reprodução utilizando Queue, aplicando conceitos de FIFO.
//A criar históricos de reprodução com Stack, aplicando conceitos de LIFO.
//A utilizar técnicas de interpolação de strings para criação de saídas dinâmicas e formatadas.


using System.Collections;

Musica musica1 = new() { Titulo = "Que Pais é Esse?", Artista = "Legião Urbana", Duracao = 350 };
Musica musica2 = new() { Titulo = "Tempo Perdido", Artista = "Legião Urbana", Duracao = 455 };
Musica musica3 = new() { Titulo = "Pro Dia Nascer Feliz", Artista = "Barão Vermelho", Duracao = 345 };
Musica musica4 = new() { Titulo = "Eduardo e Mônica", Artista = "Legião Urbana", Duracao = 530 };
Musica musica5 = new() { Titulo = "Geração Coca-Cola", Artista = "Legião Urbana", Duracao = 380 };


Playlist rockNacional = new() { Nome = "Rock Nacional" };
rockNacional.Add(musica2);
rockNacional.Add(musica1);
rockNacional.Add(musica3);
rockNacional.Add(musica4);
rockNacional.Add(musica5);
rockNacional.Add(musica5);
rockNacional.Add(new Musica { Titulo = "Eduardo e Mônica", Artista = "Legião Urbana", Duracao = 530 });
//ExibirPlaylist(rockNacional);

Playlist legiaoUrbana = new() { Nome = "Mais populares da Legião" };
legiaoUrbana.Add(musica1);
legiaoUrbana.Add(musica2);
legiaoUrbana.Add(musica4);
legiaoUrbana.Add(musica5);
//ExibirPlaylist(legiaoUrbana);

PlayerDeMusica player = new();
player.AdicionarNaFIla(musica1);
player.AdicionarNaFIla(rockNacional);

ExibirFila(player);

Musica? proxima = player.ProximaMusicaDaFila();
if (proxima is not null)
    Console.WriteLine($"Tocando a musica {proxima.Titulo}...");
else
    Console.WriteLine("Fila de reprodução vazia!");

ExibirFila(player);
ExibirHistorico(player);

Musica? anterior = player.MusicaAnterior();
if (anterior is not null)
    Console.WriteLine($"Tocando a musica {anterior.Titulo}...");
else
    Console.WriteLine("Fila de reprodução vazia!");

ExibirHistorico(player);


void ExibirHistorico(PlayerDeMusica player)
{
    Console.WriteLine($"\nExibindo o histórico:");
    foreach (var musica in player.Historico())
    {
        Console.WriteLine($"\t - {musica.Titulo}");
    }
}

void ExibirFila(PlayerDeMusica player)
{
    Console.WriteLine($"\nExibindo a fila de reprodução:");
    foreach (var musica in player.Fila())
    {
        Console.WriteLine($"{'\t'} - {musica.Titulo}");
    }
}

void ExibirMaisTocadas(Playlist playlist1, Playlist playlist2)
{
    // Inicializamos o dicionário para armazenar a contagem das músicas
    Dictionary<Musica, int> ranking = [];

    // Adicionamos as músicas da primeira playlist ao dicionário
    foreach (Musica musica in playlist1)
    {
        ranking.Add(musica, 1);
    }

    // Verificamos e atualizamos a contagem das músicas da segunda playlist
    foreach (Musica musica in playlist2)
    {
        if (ranking.TryGetValue(musica, out int contagem))
        {
            contagem++;
            ranking[musica] = contagem;
        }
        else
        {
            ranking[musica] = 1;
        }
    }

    // Convertendo o dicionário em uma lista para ordenação
    List<KeyValuePair<Musica, int>> top = [.. ranking];

    // Ordenamos a lista pela contagem
    top.Sort(new PorContagem());

    // Exibimos as top 3 músicas mais incluídas nas playlists
    Console.WriteLine("\nTop 3 músicas mais incluídas nas playlists:");
    int contador = 1;

    foreach (KeyValuePair<Musica, int> par in top)
    {
        Console.WriteLine($"\t - {par.Key.Titulo}");
        contador++;
        if (contador > 3) break;
    }
}


void ExibirPlaylist(Playlist playlist)
{
    Console.WriteLine($"\n Tocando as musicas de {playlist.Nome}");

    foreach (var musica in playlist)
    {
        Console.WriteLine($"\t - {musica.Titulo} ({musica.Artista}) - {musica.Duracao} segundos");
    }
}

static void RemoverMusicaPeloTitulo(Playlist rockNacional, string titulo)
{
    Musica musicaEncontrada = rockNacional.ObterPeloTitulo(titulo);

    if (musicaEncontrada is not null)
    {
        Console.WriteLine("\nRemovendo música...");
        rockNacional.Remove(musicaEncontrada);
    }
    else
    {
        Console.WriteLine("\nMúsica não encontrada!");
    }
}
static void ExibirMusicaAleatoria(Playlist rockNacional)
{
    Musica musicaAleatoria = rockNacional.ObterAleatoria();
    if (musicaAleatoria is not null)
    {
        Console.WriteLine($"\nA música aleatória é {musicaAleatoria.Titulo}");
    }
    else
    {
        Console.WriteLine("Playlist vazia!");
    }
}

class PorContagem : IComparer<KeyValuePair<Musica, int>>
{
    public int Compare(KeyValuePair<Musica, int> x, KeyValuePair<Musica, int> y)
    {
        return y.Value.CompareTo(x.Value);
    }
}

class PorArtista : IComparer<Musica>
{
    public int Compare(Musica? x, Musica? y)
    {
        if (x is null || y is null) return 0;
        if (x is null) return 1;
        if (y is null) return -1;
        return x.Artista.CompareTo(y.Artista);
    }
}

class PorTitulo : IComparer<Musica>
{
    public int Compare(Musica? x, Musica? y)
    {
        if (x is null || y is null) return 0;
        if (x is null) return 1;
        if (y is null) return -1;
        return x.Titulo.CompareTo(y.Titulo);
    }
}

class Musica : IComparable
{
    public string Titulo { get; set; }
    public string Artista { get; set; }
    public int Duracao { get; set; }

    public int CompareTo(object? obj)
    {
        // iguais: 0; menor: -1; maior: 1
        if (obj is null) 
            return 1;

        Musica outraMusica = obj as Musica;
        // compara a duracao da musica atual com a outra musica
        return this.Duracao.CompareTo(outraMusica.Duracao); 
    }

    public override bool Equals(object? obj)
    {
        if (obj is null) 
            return false;

        if (obj is Musica outraMusica)
            return this.Titulo.Equals(outraMusica.Titulo) && this.Artista.Equals(outraMusica.Artista);

        return false;
    }

    public override int GetHashCode()
    {
        return this.Titulo.GetHashCode() ^ this.Artista.GetHashCode();
    }
}

class Playlist : ICollection<Musica>
{
    private HashSet<Musica> set = [];
    private List<Musica> lista = [];

    public int Count => lista.Count;
    public bool IsReadOnly => false;

    public string Nome { get; set; }

    public void Add(Musica musica)
    {
        if (set.Add(musica))
            lista.Add(musica);
    }

    public void Clear()
    {
        lista.Clear();
    }

    public bool Contains(Musica item)
    {
        return lista.Contains(item);
    }

    public void CopyTo(Musica[] array, int arrayIndex)
    {
        lista.CopyTo(array, arrayIndex);
    }

    public bool Remove(Musica item)
    {
        return lista.Remove(item);
    }

    public IEnumerator<Musica> GetEnumerator()
    {
        return lista.GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    public Musica? ObterPeloTitulo(string titulo)
    {
        foreach (var musica in lista)
        {
            if (musica.Titulo == titulo)
            {
                return musica;
            }
        }

        return null;
    }

    public Musica? ObterAleatoria()
    {
        if (lista.Count == 0) return null;

        Random random = new();
        int indiceAleatorio = random.Next(0, lista.Count - 1);
        return lista[indiceAleatorio];
    }

    public void OrdenarPorDuracao()
    {
        lista.Sort();
    }

    public void OrdenarPorArtista()
    {
        lista.Sort(new PorArtista());
    }
}

class PlayerDeMusica
{
    private Queue<Musica> fila = []; // FIFO - First In, First Out
    private Stack<Musica> pilha = new(); //LIFO - Last In, First Out

    public void AdicionarNaFIla(Musica musica)
    {
        fila.Enqueue(musica);
    }

    public void AdicionarNaFIla(Playlist playlist)
    {
        foreach (var musica in playlist)
            AdicionarNaFIla(musica);
    }

    public IEnumerable<Musica> Fila()
    {
        foreach (var musica in fila)
            yield return musica;
    }

    public Musica? ProximaMusicaDaFila()
    {
        if (fila.Count == 0) 
            return null;

        Musica musica = fila.Dequeue();
        pilha.Push(musica);

        return musica;
    }

    public Musica? MusicaAnterior()
    {
        if (pilha.Count == 0) 
            return null;

        return pilha.Pop();
    }

    public IEnumerable<Musica> Historico()
    {
        foreach (Musica musica in pilha)
            yield return musica;
    }
}