partial class Program
{
    static void Conversions()
    {
        int number=42;
        double decimalnumber= number;
        WriteLine(decimalnumber);

        double explicitDecimalNumber=42.5;
        int integerNumber= (int)explicitDecimalNumber;
        WriteLine(integerNumber);

        // Convert or Parse
        string text="123";
        int parsedNumber=int.Parse(text);
        WriteLine(parsedNumber);

        //Convert
        double anotherDecimalNumber=50.8;
        int convertedNumber=Convert.ToInt32(anotherDecimalNumber);
        WriteLine(convertedNumber);//redondea el número
        int castedNumber=(int)anotherDecimalNumber;
        WriteLine(castedNumber);//no redondea, elimina la parte decimal


    }
    
}