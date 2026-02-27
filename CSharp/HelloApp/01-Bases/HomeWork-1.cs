partial class Program
{
    static void SalesReport()
    {
        string product="NoteBook";
        int quantitySold=3;
        double unitPrice=545.32;
        double totalSold= quantitySold * unitPrice;
        Console.WriteLine($"Producto: {product}");
        Console.WriteLine($"Cantidad vendida: {quantitySold}");
        Console.WriteLine($"Total Final:{totalSold:C}");
    }
}
