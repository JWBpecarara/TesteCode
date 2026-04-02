/*🎯 Desafio 3 — POO (Médio)
Crie uma classe abstrata Conta com:

Propriedades: Titular (string), Saldo (decimal)
Método abstrato Sacar(decimal valor)
Método concreto Depositar(decimal valor) que adiciona ao saldo

Depois crie duas classes:

ContaCorrente: cobra taxa de R$2,50 a cada saque
ContaPoupanca: não cobra taxa, mas só permite saque se o saldo final for >= R$10,00 */


// Classe abstrata base
public abstract class Conta
{
    public string Titular { get; set; }
    public decimal Saldo { get; set; }

    public abstract void Sacar(decimal valor);

    public void Depositar(decimal valor)
    {
        if (valor <= 0)
            throw new ArgumentException("Valor de depósito deve ser positivo.");
        
        Saldo += valor;
        Console.WriteLine($"Depósito de R${valor:F2} realizado. Saldo atual: R${Saldo:F2}");
    }
}

// Conta Corrente — cobra R$2,50 por saque
public class ContaCorrente : Conta
{
    private const decimal TaxaSaque = 2.50m;

    public override void Sacar(decimal valor)
    {
        decimal totalDescontado = valor + TaxaSaque;

        if (totalDescontado > Saldo)
            throw new InvalidOperationException("Saldo insuficiente para saque + taxa.");

        Saldo -= totalDescontado;
        Console.WriteLine($"Saque de R${valor:F2} + taxa R${TaxaSaque:F2}. Saldo atual: R${Saldo:F2}");
    }
}

// Conta Poupança — saldo final não pode ficar abaixo de R$10,00
public class ContaPoupanca : Conta
{
    private const decimal SaldoMinimo = 10.00m;

    public override void Sacar(decimal valor)
    {
        if (Saldo - valor < SaldoMinimo)
            throw new InvalidOperationException($"Saldo após saque não pode ser menor que R${SaldoMinimo:F2}.");

        Saldo -= valor;
        Console.WriteLine($"Saque de R${valor:F2} realizado. Saldo atual: R${Saldo:F2}");
    }
}