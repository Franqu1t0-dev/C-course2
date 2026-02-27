partial class Program
{
    static void DataStructures()
    {
        User pedro= new User{ Name="Pedro", Age=33};
        pedro.Greet();
        Point Coordenada= new Point{X=10, Y=20};
        Coordenada.Coordinates();
        Cellphone celular= new Cellphone("Motorola", 2000);
        System.Console.WriteLine(celular);
    }
}

class User
{
    public string? Name{get; set; }
    public int Age{get; set; }

    public void Greet()
    {
        Console.WriteLine($"Hola soy el usuario {Name} y tengo una edad de {Age} años");
    }
}

struct Point {

    public int X{get; set;}
    public int Y{get; set;}

    public void Coordinates()
    {
        Console.WriteLine($"Estas en ({X});({Y})");
    }
}

record Cellphone(string Model, int Year);