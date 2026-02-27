partial class Program
{
    static void HandleNullables()
    {
        //No nulificable
        string firstName="Carlos";
        //nulificable
        string lastname=null;
        Console.WriteLine($"First name: {firstName}");
        if (lastname!=null)
        {
            Console.WriteLine($"Lastname name: {lastname}");
        }
        else
        {
            Console.WriteLine("Apellido no especificado");
        }
        //Operador coalescencia nula ??
        Console.WriteLine($"Lastname name: {lastname ?? "Apellido no especificado!"}");
        //Operador de acceso nulo seguro ?.
        string? text=null;
        Console.WriteLine(text?.Length);
    }
}
