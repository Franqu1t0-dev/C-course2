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
  static void DaysUntilNextBirthday2()
  {
    Console.WriteLine("Introduce tu fecha de nacimiento en formato (dd/mm/aaaa):");
    String userDateStirng=Console.ReadLine();
    DateTime userDate=DateTime.ParseExact(userDateStirng,"dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
    DateTime actualDate=DateTime.Now.Date;
    DateTime nextBirthDay= new DateTime(actualDate.Year, userDate.Month, userDate.Day);
    if (actualDate > nextBirthDay)
    {
        nextBirthDay=nextBirthDay.AddYears(1);
    }
    int daysRemaining=(nextBirthDay- actualDate).Days;
    Console.WriteLine($"Faltan {daysRemaining} para tu cumpleaños.");
    
  }
}