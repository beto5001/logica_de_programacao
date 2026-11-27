using System.Collections;

ArrayList diasDaSemana = ["Domingo", "Segunda", "Terça", "Quarta", "Quinta", "Sexta", "Sábado"];

List<Produto> carrinho =
[
    new Produto() { Nome = "Leite", Preco = 7.89 },
    new Produto() { Nome = "Manteiga", Preco = 3.45 },
    //"Domingo"
];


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