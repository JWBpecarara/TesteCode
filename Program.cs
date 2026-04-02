
internal class Program
{
    static void Main()
    {
       var result =  Fundamentos.ReturnNumList();
       string texto = string.Join(", ", result);
        Console.Write(texto);
    }
}