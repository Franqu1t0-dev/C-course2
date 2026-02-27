partial class Program
{
    static void TestingClass()
    {
        Vehicle Toyota= new Vehicle();
        Toyota.Brand="Toyota";
        Toyota.Model="Corolla";
        Toyota.Year= 2021;
        Toyota.ShowInfo();
        Vehicle Honda=new Vehicle{Brand="Honda",Model="Civic",Year=2021};
        Honda.ShowInfo();
        Vehicle Renault=new Vehicle("Renault","Duster",2024);
        Renault.ShowInfo();
    }
}

class Vehicle
{
    //propiedades
    public string? Brand{get;set;}
    public string? Model{get;set;}
    public int Year{get;set;}
    //método constructor
    public Vehicle(string brand,string model,int year)
    {
        Brand=brand;
        Model=model;
        Year=year;
    }
    public Vehicle(){}
    //métodos
    public void ShowInfo()
    {
        WriteLine($"Este vehíchulo es {Brand} {Model}, del año {Year}");
    }
}