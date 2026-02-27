partial class Program
{
    static void ShowStringType()
    {
        string name="Juan";
        string message="Hola "+ name;
        string interPolatedMessage=$"Hola {name}";
        Console.WriteLine(message);
        Console.WriteLine(interPolatedMessage);
        Console.WriteLine($"Tu nombre tiene {message.Length} palabras");
        Console.WriteLine($"Tu nombre en mayusculas es {message.ToUpper()}");
        Console.WriteLine($"Tu nombre en mayusculas es {message.ToLower()}");
        int number=13;
        Console.WriteLine(number.ToString());
        bool isString=true;
        Console.WriteLine(isString.ToString());
    }
}