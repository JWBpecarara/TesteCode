
/*🎯 Desafio 4 — Algoritmo (Médio)
Verifique se uma string é um palíndromo, ignorando espaços e maiúsculas/minúsculas.

Exemplos:
"Arara"       → true
"Ana"         → true
"A man a plan a canal Panama" → true
"Hello"       → false */

public class AlgoritmoMedio
{
    public static bool VerifPalindrome(string phase)
    {
        if (!String.IsNullOrEmpty(phase))
        {
            phase = phase.Replace(" ", "");
            string newphase = new string(phase.Reverse().ToArray());
            return newphase.ToUpper() == phase.ToUpper();
        }
        return false;
    }
    
}