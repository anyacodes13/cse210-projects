using System;

public class Program
{
    public static void Main()
    {
        Address address1 = new Address(
            "123 Main Street",
            "Provo",
            "Utah",
            "USA");

        Customer customer1 = new Customer("Alex Johnson", address1);

        Order order1 = new Order(customer1);
        order1.AddProduct(new Product("Wireless Mouse", 1001, 19.99m, 2));
        order1.AddProduct(new Product("Keyboard", 1002, 49.99m, 1));

        Address address2 = new Address(
            "45 Queen Street",
            "Toronto",
            "Ontario",
            "Canada");

        Customer customer2 = new Customer("Jamie Smith", address2);

        Order order2 = new Order(customer2);
        order2.AddProduct(new Product("Laptop Stand", 2001, 35.50m, 1));
        order2.AddProduct(new Product("USB-C Cable", 2002, 12.75m, 3));
        order2.AddProduct(new Product("Desk Lamp", 2003, 28.00m, 1));

        DisplayOrder(order1, "Order 1");
        DisplayOrder(order2, "Order 2");

        
    }

    private static void DisplayOrder(Order order, string orderName)
    {
        Console.WriteLine($"===== {orderName} =====");
        Console.WriteLine("Packing Label:");
        Console.WriteLine(order.GetPackingLabel());

        Console.WriteLine("Shipping Label:");
        Console.WriteLine(order.GetShippingLabel());

        Console.WriteLine($"Total Price: {order.GetTotalPrice()}");
        Console.WriteLine();
    }
}
