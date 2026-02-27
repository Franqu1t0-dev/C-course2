// 🏆 Ejercicio:
// Crear un programa que calcule el salario mensual de un trabajador
// - Pedir al usuario su nombre, horas trabajadas y tarifa por hora
// - Calcular el sueldo y mostrarlo en pantalla

partial class Program
{
    static void SalaryReport()
    {
        Console.WriteLine("Calculadora de salario: ");
        Console.WriteLine("Ingrese su nombre: ");
        string? workerName=Console.ReadLine();
        Console.WriteLine("Ingrese la cantidad de horas que trabajo: ");
        double hoursWorked=double.Parse(Console.ReadLine());
        Console.WriteLine("Ingrese el monto de salario por hora");
        double salaryPerHour=double.Parse(Console.ReadLine()!);
        double finalSalary= hoursWorked * salaryPerHour;
        Console.WriteLine($"El salario de :{workerName} es {finalSalary}");
    }
}