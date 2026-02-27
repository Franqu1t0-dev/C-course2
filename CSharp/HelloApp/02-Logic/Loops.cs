partial class Program
{
    static void Loops()
    {
        int counter=0;
        //itera solo si se cumple la condición
        while (counter <= 3)
        {
            WriteLine($"Iteración {counter}");
            counter++;
        }
        int number=0;
        //do while, itera una vez aunque no cumpla la condición
        do
        {
            WriteLine($"Número: {number}");
            number++;
        } while(number<3);

        //for y foreach

        for (int i=0; i<=5; i++)
        {
            WriteLine($"Iteración {i}");
        }

        //Personalized for
        for (int i=10; i>=0; i-=2)
        {
            WriteLine(i);
        }

        //foreach recorre vectores y listas
        //array
        string[] fruits=["Manzana","Pera", "Banana", "Naranja"];
        foreach(var fruit in fruits)
        {
            WriteLine(fruit);
        }
        //List
        List<String> names=["Pedro","Juan","Franco"];
        foreach(var name in names)
        {
            WriteLine(name);
        }

    }
}