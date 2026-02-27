partial class Program
{
    static void InventoryManager()
    {
        string[] products= ["Monitor", "Mouse", "Teclado"];
        int [] stock=[10,25,30];
        double[] prices=[250.50, 20.50, 45.00];
        Console.WriteLine($"Inventory of products:");
        Console.WriteLine($"-----------------------");
        for(int i=0; i<products.Length; i++)
        {
            Console.WriteLine($"Product: {products[i]}, stock: {stock[i]} and price {prices[i]}");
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
                    Console.WriteLine($"Succesful buy, final price: {total}");
                }
                else
                {
                    Console.WriteLine($"There is no stock available");
                }
            }
        }
    }
}