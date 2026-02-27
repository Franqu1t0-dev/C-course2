partial class Program
{
    static void ShowNumericTypes()
    {
        int inetegerNumber=int.MaxValue;
        double decimalNumber=2.32313d;//mas memoria
        float floatNumber=2.71f;//menos memoria
        long longNumber=923_310_211L;//nmeros enteros muy grandes
        decimal monetaryNumber=3131.23M;
        Console.WriteLine($"Numero entero: {inetegerNumber}, Numeron decimal: {decimalNumber}, Numero decimal más chico: {floatNumber}");
        Console.WriteLine($"Numero entero muy grande: {longNumber}, Numeron preciso: {monetaryNumber}");
    }
}