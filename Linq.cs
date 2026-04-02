/*🎯 Desafio 2 — LINQ (Fácil/Médio)
Dada a lista de produtos abaixo, use LINQ para retornar o nome dos produtos com estoque maior que 0, ordenados pelo preço de forma decrescente.
csharpvar produtos = new List<Produto>
{
    new Produto { Nome = "Caneta", Preco = 2.50m, Estoque = 10 },
    new Produto { Nome = "Borracha", Preco = 1.20m, Estoque = 0 },
    new Produto { Nome = "Caderno", Preco = 15.00m, Estoque = 5 },
    new Produto { Nome = "Régua", Preco = 3.00m, Estoque = 0 },
    new Produto { Nome = "Mochila", Preco = 89.00m, Estoque = 2 },
};

    Saída esperada:
    ["Mochila", "Caderno", "Caneta"] */
    
public class Linq
{
    public static List<string> ReturnNameProduts()
    {
        var produtos = new List<Produto>
        {
            new Produto { Nome = "Caneta", Preco = 2.50m, Estoque = 10 },
            new Produto { Nome = "Borracha", Preco = 1.20m, Estoque = 0 },
            new Produto { Nome = "Caderno", Preco = 15.00m, Estoque = 5 },
            new Produto { Nome = "Régua", Preco = 3.00m, Estoque = 0 },
            new Produto { Nome = "Mochila", Preco = 89.00m, Estoque = 2 },
        };

        return produtos.Where(x => x.Estoque > 0).OrderByDescending(x => x.Preco).Select(x => x.Nome).ToList();
    } 
}

public class Produto
{
    public string Nome {get; set;}
    public decimal Preco {get; set;}
    public int Estoque {get; set;}
}
