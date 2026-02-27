partial class Program
{
    static void Generics()
    {
        string[] names={"Juan","Mateo","Sofia"};
        int[] numbers={1,2,3};

        System.Console.WriteLine($"El tamaño del arreglo númerico es {GetArrayLenght(numbers)}");
        System.Console.WriteLine($"El tamaño del arreglo de nombres es {GetArrayLenght(names)}");

        Box<int> numberbox= new Box<int>{Content=50};
        Box<string> namebox= new Box<string>{Content="Franco"};
        numberbox.Show();
        namebox.Show();
    }

    //Métodos sin el uso de genericos 
    static int GetIntArrayLenght(int[] array)
    {
        return array.Length;
    }
    static int GetStringArrayLenght(string[] array)
    {
        return array.Length;
    }
    //Método genericos, es como una plantilla de photoshop
    static int GetArrayLenght<T>(T[] array)
    {
        return array.Length;
    }
}

class Box<T>
{
    public T? Content {get;set;}

    public void Show()
    {
        Console.WriteLine($"Contenido: {Content}");
    }
}