partial class Program
{
    static void DaysOfLife()
    {
        DateTime birthDate= new DateTime(1972,3,2);
        TimeSpan difference= DateTime.Now - birthDate;
        Console.WriteLine($"Has vivido {difference.Days} días.");
    }
}