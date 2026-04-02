/*Desafio 1 — Strings (Fácil)
Conte quantas vezes cada palavra aparece em uma frase e retorne um dicionário com o resultado.

Entrada:
string frase = "o gato comeu o rato e o rato fugiu";

Saída esperada:
{ "o": 3, "gato": 1, "comeu": 1, "rato": 2, "e": 1, "fugiu": 1 }*/


public class StringFacil
{
    public static Dictionary<string, int> ContarPalavras(string frase)
    {
        Dictionary<string, int> contador = new Dictionary<string, int>();

        string[] palavras = frase.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        foreach (string palavra in palavras)
        {
            if (contador.ContainsKey(palavra))
            {
                contador[palavra]++;
            }
            else
            {
                contador[palavra] = 1;
            }
        }

        return contador;
    }
}
    
