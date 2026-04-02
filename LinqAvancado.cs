/*Desafio 2 — LINQ Avançado (Médio)
Dada a lista de pedidos abaixo, retorne o nome do cliente e o total gasto por ele, apenas para clientes que gastaram 
mais de R$100,00, ordenados pelo total de forma decrescente.

csharpvar pedidos = new List<Pedido>
{
    new Pedido { Cliente = "Ana", Valor = 80.00m },
    new Pedido { Cliente = "João", Valor = 60.00m },
    new Pedido { Cliente = "Ana", Valor = 50.00m },
    new Pedido { Cliente = "Maria", Valor = 200.00m },
    new Pedido { Cliente = "João", Valor = 90.00m },
    new Pedido { Cliente = "Maria", Valor = 30.00m },
};

 Saída esperada:
 Maria: R$230,00
 João: R$150,00
 Ana: R$130,00 */

using System.Diagnostics.Metrics;

public class LinqAvancado
{
    public static List<ClienteTotal>ReturnNameProduts()
    {
        var pedidos = new List<Pedido>
        {
            new Pedido { Cliente = "Ana", Valor = 80.00m },
            new Pedido { Cliente = "João", Valor = 60.00m },
            new Pedido { Cliente = "Ana", Valor = 50.00m },
            new Pedido { Cliente = "Maria", Valor = 200.00m },
            new Pedido { Cliente = "João", Valor = 90.00m },
            new Pedido { Cliente = "Maria", Valor = 30.00m },
        };

        return pedidos
                    .GroupBy(p => p.Cliente)
                    .Select(g => new ClienteTotal
                    {
                        Cliente = g.Key,
                        TotalGasto = g.Sum(p=> p.Valor)
                    })
                    .Where(x => x.TotalGasto > 100 )
                    .OrderByDescending(x => x.TotalGasto).ToList();
                
    } 
}

public class Pedido
{
    public string Cliente {get; set;}
    public decimal Valor {get; set;}
}

public class ClienteTotal
{
    public string Cliente { get; set; }
    public decimal TotalGasto { get; set; }
}
