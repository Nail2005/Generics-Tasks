using _21._11._2025OnlineShoppingTask;

public class Program
{
    public static void Main(string[] args)
    {
        Product product1 = new Product(1, "Laptop", 1500m);
        Product product2 = new Product(2, "Mouse", 50m);
        Product product3 = new Product(3, "Keyboard", 100m);

        ShoppingCard shoppingCard = new ShoppingCard();

        shoppingCard.AddProduct(product1);
        shoppingCard.AddProduct(product2);
        shoppingCard.AddProduct(product3);

        Console.WriteLine("Sebetdeki Mehsullar: ");
        Console.WriteLine(shoppingCard.DisplayItems());
        Console.WriteLine($"Umumi Qiymet: {shoppingCard.CalculateTotalPrice()}");


        Console.WriteLine("-------------------------------------------------------------------------");

        shoppingCard.RemoveProduct(2);
        Console.WriteLine("Sebetdeki Mehsullar: ");
        Console.WriteLine(shoppingCard.DisplayItems());
        Console.WriteLine($"Umumi Qiymet: {shoppingCard.CalculateTotalPrice()}");

    }
}