partial class Program
{
    static void LoopsControlExamples()
    {
        for(int i=0; i < 10; i++)
        {
            if (i==5)
            {
                break;//stop executing for
            }
            WriteLine(i);
        }

        for(int i=0; i < 10; i++)
        {
            if (i == 5||i==7)
            {
                continue;//continue executing for
            }
            WriteLine(i);
        }
        for(int i=0; i < 10; i++)
        {
            if (i == 3)
            {
                return;//stop executing LoopsControlExamples
            }
            WriteLine(i);
        }
        //Bucle infinito
        // while (true)
        // {
        //     WriteLine("Esto siempre se ejecutará");
        // }

        //ctrl K ctrl c para comentar
        for (; ; )
        {
            WriteLine("Esto siempre se ejecutará");
            break;
        }

    }
}