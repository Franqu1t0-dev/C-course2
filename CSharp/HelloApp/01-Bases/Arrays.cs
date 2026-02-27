partial class Program
{
    static void Arrays()
    {
        int[] numbers= new int[5];//vector
        numbers[0]=2;
        //otra forma 
        int [] numbersArray= [10,15,20,25,30];
        //indices 
        Console.WriteLine($"First element: {numbers[0]}");
        Console.WriteLine($"Fifth element: {numbersArray[4]}");
        //Size of array 
        Console.WriteLine($"The array has {numbers.Length} elements");
        //Desde el final del arrgelo ^
        Console.WriteLine($"Last element: {numbersArray[^1]}");
        //Rangos para obtener subarreglos ..
        int [] firstThree = numbersArray[..3];//primeros 3
        foreach(var number in firstThree)
        {
            Console.WriteLine(number);
        };
        int [] fromIndexTwo = numbersArray[2..];
        foreach(var number in fromIndexTwo)
        {
            Console.WriteLine(number);
        };
    }
}