partial class Program
{
    static void Conditional()
    {
        int age=19;
        if (age >= 18)
        {
            WriteLine("Es mayor de edad");
        } else
        {
            WriteLine("Es menor de edad");
        }
        //if ternario
        string message=age>=18?"Es mayor de edad":"Es menor de edad";
        WriteLine(message);
        //Multiples condiciones 
        int temperature=30;
        if (temperature >= 35)
        {
            WriteLine("Hace mucho calor");
        }
        else if (temperature >= 20)
        {
            WriteLine("Es agradable");
        }
        else
        {
            WriteLine("Hace frio");
        }

        //Swtich
        int day=3;
        switch (day)
        {
            case 1:
                WriteLine("Lunes");
                break;
            case 2:
                WriteLine("Martes");
                break;
            case 3:
                WriteLine("Miercoles");
                break;
            case 4:
                WriteLine("Jueves");
                break;
            default:
                WriteLine("No es un día válido");
                break;
        };
        //Switch con expresiones 

        string dayMessage= day switch
        {
            1=>"Lunes",
            2=>"Martes",
            3=>"Miercoles",
            4=>"Jueves",
            _=>"No es un día válido"
        };
        WriteLine(dayMessage);
    }
}