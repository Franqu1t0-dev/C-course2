partial class Program
{
    static void LoopsGame()
    {
        int counter=0;
        //how to insert emoji: ctrl+shif+p, search: emoji
        WriteLine("🎮Pulse cualquier tecla para aumentar el contador");
        WriteLine("🔴Pulsa escape para salir.\n");
        while(true){
            var key=ReadKey(true).Key;
            if(key==ConsoleKey.Escape){
                WriteLine($"Has pulsado {counter} las teclas antes de salir");
                WriteLine("🟢Programa terminado");
                break;
            }
            counter++;
        }
    }
    
}
