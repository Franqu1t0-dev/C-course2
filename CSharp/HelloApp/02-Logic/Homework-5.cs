// 🏆 Ejercicio:
// Crear un método llamado `PrintFactorialTable` que reciba un número 
// y muestre el factorial de todos los números desde 1 hasta el número ingresado.
// Ejemplo: PrintFactorialTable(5);
// 1! = 1
// 2! = 2
// 3! = 6
// 4! = 24
// 5! = 120
partial class Program
{
  static void PrintFactorialTable(int number)
  {
    // Tu código aquí
    for(int i=0; i <= number; i++)
    {
        if (i == 0||i==1)
        {
            WriteLine($"{i}!=1");      
        }
        else
        {
            int j=i-1;//j es el numero anterior, el factorial es el numero multiplicado por todos los anteriores
            int product=1;
            while (j >1)//mientras que j sea >1 se procede
            {
                product=product*(j);
                j-=1;
            }
            WriteLine($"{i}!={i*(product)}");      
        }
                
    }
  }
}