/*🎯 Desafio 1 — C# Fundamentos (Fácil)
Escreva um método em C# que receba uma lista de inteiros e retorne apenas os números pares, ordenados de forma crescente.
csharp// Exemplo de entrada:
List<int> numeros = new List<int> { 5, 2, 8, 1, 4, 7, 6 };
Saída esperada:
[2, 4, 6, 8]*/ 

public class Fundamentos
{
    public static List<int> ReturnNumList()
    {
        List<int> numeros = new List<int> { 5, 2, 8, 1, 4, 7, 6 };
        List<int> numerosPares = new List<int>();

        foreach (int numero in numeros)
        {
            if (numero % 2 == 0)
            {
                numerosPares.Add(numero);

                // Ordenação simples (Bubble interno)
                for (int i = 0; i < numerosPares.Count - 1; i++)
                {
                    for (int j = i + 1; j < numerosPares.Count; j++)
                    {
                        if (numerosPares[i] > numerosPares[j])
                        {
                            (numerosPares[i], numerosPares[j]) = (numerosPares[j], numerosPares[i]);
                        }
                    }
                }
            }
        }

        return numerosPares;
    }
}