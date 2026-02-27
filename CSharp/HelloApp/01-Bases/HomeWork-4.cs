// 🏆 Ejercicio:
// Pedir al usuario su fecha de nacimiento y calcular cuántos días faltan para su próximo cumpleaños.
// Consideraciones:
// - La fecha de nacimiento ingresada debe ser interpretada correctamente, 
//   asegurando que las comparaciones de fechas no sean afectadas por las horas.
// - Investigar acerca de `CultureInfo.InvariantCulture` para que no afecte la configuración regional del sistema.
// - Se debe manejar el caso en que el cumpleaños ya haya pasado en el año actual, 
//   sumando un año para calcular la fecha del próximo (opcional).

using System.Data;

partial class Program
{
  static void DaysUntilNextBirthday()
  {
    Console.WriteLine("Introduce tu fecha de nacimiento en formato (dd/mm/aaaa):");
    String userDate=Console.ReadLine();
    DateTime userDateC=DateTime.ParseExact(userDate,"dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
    DateTime actualDate=DateTime.Today;
    string actualDateString = actualDate.ToString("dd/MM/yyyy");
    int actualYear=actualDate.Year;
    int userDay=userDateC.Day;
    int userMonth=userDateC.Month;

    DateTime userBirhdayActualYear=new DateTime(actualYear,userMonth,userDay);
    if (actualDate.CompareTo(userBirhdayActualYear)> 0){//el cumpleaños ya paso
        DateTime userNextBirhday=userBirhdayActualYear.AddYears(1);
        TimeSpan difference= userNextBirhday - actualDate;
        int daysRemaining= difference.Days;
        Console.WriteLine($"Days until your next birthday: {daysRemaining}");
    }
    else if (actualDate.CompareTo(userBirhdayActualYear) == 0)//cumple el mismo dia
    {
        Console.WriteLine($"Happy birthday, days until your next birhday: 365");
    }
    else //el cumpleaños no paso
    {
        TimeSpan difference= userBirhdayActualYear - actualDate; 
        int daysRemaining= difference.Days;
        Console.WriteLine($"Days until your next birhday: {daysRemaining}");
    }
  }
}