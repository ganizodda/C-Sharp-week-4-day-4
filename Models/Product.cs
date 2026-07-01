public class Product
{
    public string? Name {get;set;}
    public double Price {get;set;}
    public int Quantity {get;set;}
    public Product(string name, double price, int quatity)
    {
        this.Name = name;
        this.Price = price;
        this.Quantity = quatity;
    }
    public Product(){}
    public void PrintProduct()
    {
        System.Console.WriteLine($"Name: {Name}  --  Price: {Price} --  Quantity: {Quantity} ");
    }
}