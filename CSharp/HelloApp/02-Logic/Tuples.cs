partial class Program
{
    static void Tuples()
    {
        (int, string) myTuple=(11,"Hola");
        WriteLine($"Número: {myTuple.Item1}, Palabra: {myTuple.Item2} ");
        (int Number, string Word) myOtherTuple=(11,"Chau");
        WriteLine($"Número: {myOtherTuple.Number}, Palabra: {myOtherTuple.Word}");
        var operations=Operations(20,10);
        WriteLine($"Suma: {operations.Sum}, Resta: {operations.Substraction}");
        (int sum, int sub)=Operations(20,10);
        WriteLine($"Suma: {sum}, Resta: {sub}");

    }

    static(int Sum, int Substraction) Operations(int a, int b)
    {
        return(a+b,a-b);
    }
}