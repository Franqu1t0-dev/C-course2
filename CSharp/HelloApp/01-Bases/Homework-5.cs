// 🏆 Ejercicio:
// - Mostrar el inventario actualizado después de cada compra. 
// - Crear un menu con las opciones de 1. Comprar producto y 2. Salir.

partial class Program
{
    static void InventoryManagerHW()
    {
        string[] products= ["Monitor", "Mouse", "KeyBoard"];
        int [] stock=[10,25,30];
        double[] prices=[250.50, 20.50, 45.00];
        Console.WriteLine($"Inventory of products:");
        Console.WriteLine($"-----------------------");
        for(int i=0; i<products.Length; i++)
        {
            Console.WriteLine($"Product: {products[i]}, stock: {stock[i]} and price {prices[i]:C}");
        }
        Console.WriteLine("\nEnter the product you want to buy: ");
        string? searcherProduct= Console.ReadLine();
        Console.WriteLine("\nEnter the amount you want to buy: ");
        int quantity= int.Parse(Console.ReadLine()!);
        for (int i=0; i<products.Length;i++)
        {
           if(products[i].Equals(searcherProduct, StringComparison.OrdinalIgnoreCase))
            {
                if(quantity <= stock[i])
                {
                    double total= quantity * prices[i];
                    stock[i]-= quantity;
                    Console.WriteLine($"Succesful buy, final price: {total:C}");
                    Console.WriteLine($"Actual Stock of the prdouct {products[i]}: {stock[i]}");
                }
                else
                {
                    Console.WriteLine($"There is no stock available");
                }
            }
        }
        for(int i=0; i<products.Length; i++)
        {
            Console.WriteLine($"\nWe have this stock available, Product: {products[i]}, stock: {stock[i]} and price {prices[i]}");
        }
        
        Console.WriteLine("\nEnter the option you want to choose: ");
        Console.WriteLine("\n1. Continue buying \n2. Quit");
        int selectedOption= int.Parse(Console.ReadLine()!);
        while (selectedOption == 1)
        {
            Console.WriteLine($"Inventory of products:");
            Console.WriteLine($"-----------------------");
            for(int i=0; i<products.Length; i++)
            {
                Console.WriteLine($"Product: {products[i]}, stock: {stock[i]} and price {prices[i]:C}");
            }
            Console.WriteLine("\nEnter the product you want to buy: ");
            searcherProduct= Console.ReadLine();
            Console.WriteLine("\nEnter the amount you want to buy: ");
            quantity= int.Parse(Console.ReadLine()!);
            for (int i=0; i<products.Length;i++)
            {
            if(products[i].Equals(searcherProduct, StringComparison.OrdinalIgnoreCase))
                {
                    if(quantity <= stock[i])
                    {
                        double total= quantity * prices[i];
                        stock[i]-= quantity;
                        Console.WriteLine($"Succesful buy, final price: {total:C}");
                        Console.WriteLine($"Actual Stock of the prdouct {products[i]}: {stock[i]}");
                    }
                    else
                    {
                        Console.WriteLine($"There is no stock available");
                    }
                }
            }
        }
        Console.WriteLine("Thanks for buying");
    }
}