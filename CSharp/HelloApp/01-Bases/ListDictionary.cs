partial class Program
{
    static void ListDictionary()
    {
        List<string> names=new  List<string>{"Ana","Carlos","Juan"};
        names.Add("Lucia");
        System.Console.WriteLine($"Total names: {names.Count}");
        foreach(var name in names)
        {
            System.Console.WriteLine(name);
        }
        names.Remove("Lucia");
        bool isPresent= names.Contains("Lucia");
        System.Console.WriteLine($"Names list does have Lucia in the list? {isPresent}");

        //dictionary
        Dictionary <int, string> students= new Dictionary<int, string>
        {
            {1,"Ana"},
            {2,"Felipe"},
            {3,"Elena"}
        };
        System.Console.WriteLine($"The student with id 1, is {students[1]}");
        foreach(var student in students){
                Console.WriteLine($"Id: {student.Key}, Name: {student.Value}");
        }

    }
}