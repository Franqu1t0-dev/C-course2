partial class Program
{
    static void Operators()
    {
        int number=15;

        bool isEven= number % 2 ==0;//es par

        bool isGreaterThanTen = number>10;

        if(isEven && isGreaterThanTen)
        {
            Console.WriteLine($"El numero {number} es par y mayor que 10");
        }
        else if(!isEven && isGreaterThanTen)
        {
            Console.WriteLine($"El numero {number} no es par, pero es mayor que 10");
        }
        else if(isEven && !isGreaterThanTen)
        {
            Console.WriteLine($"El numero {number} es par, pero no es mayor que 10");
        }
        else
        {
            Console.WriteLine($"El numero {number} es par, pero no es mayor que 10");
        }

        int age=21;
        string category=age > 18 ? "Adulto":"Menor";
        Console.WriteLine(category);
    }
}