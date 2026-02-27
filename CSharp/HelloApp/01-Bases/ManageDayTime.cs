using System.Data;

partial class Program
{
    static void ShowTime()
    {
        DateTime now=DateTime.Now;
        DateTime today=DateTime.Today;
        DateTime nowWeekAgo= now.AddDays(-7);
        DateTime customDate= new DateTime(2010,04,03);//FOTMATO AAAA/MM/DD
        DayOfWeek weekDay=now.DayOfWeek;
        Console.WriteLine($"Fecha y hora actual: {now}");
        Console.WriteLine($"Fecha actual: {today}");
        Console.WriteLine($"Fecha hace una semana: {nowWeekAgo.ToString("dd/MM/yyyy")}");
        Console.WriteLine($"Fecha customizada: {customDate}");
        Console.WriteLine($"Dia actual: {weekDay}");

    }
}