using System.Globalization;

partial class Program
{
    static void ConvertionToDateTime()
    {
        CultureInfo.CurrentCulture= CultureInfo.GetCultureInfo("es-Es");
        // CultureInfo.CurrentCulture= CultureInfo.GetCultureInfo("en-Us");
        int friends=int.Parse("101");
        double cost=150.23;
        DateTime birthday=DateTime.Parse("3 Marzo 2025");
        WriteLine($"Tengo {friends} para invitar a mi fiesta");
        WriteLine($"La celebracion de mi cumpleaños va a ser {birthday}");
        WriteLine($"Formato largo {birthday:D}");
        WriteLine($"El costo de la entrada va a ser: {cost:C}");
    }
    
}