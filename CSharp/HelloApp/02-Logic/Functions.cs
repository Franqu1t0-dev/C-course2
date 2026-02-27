using System.Dynamic;

partial class Program
{
    static double CalculateArea(double width, double height)
    {
        return width*height;
    }

    static string SignOfTheNumber(int number){
        if(number>0) return "Positivo";
        else if(number<0) return "Negativo";
        else return "Es 0";
    }
    static void Fucntions()
    {
        var area=CalculateArea(4.5,2.5);
        WriteLine($"El área mide: {area}");
        var signo=SignOfTheNumber(2);
        WriteLine($"El número es: {signo}");
    }
}