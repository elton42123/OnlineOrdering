using System;

class Program
{
    static void Main(string[] args)
    {
        // First order (USA customer)
        Address address1 = new Address("123 Main St", "Springfield", "IL", "USA");
        Customer customer1 = new Customer("John Doe", address1);
        Order order1 = new Order(customer1);
        order1.AddProduct(new Product("Laptop", "P1001", 899.99, 1));
        order1.AddProduct(new Product("Mouse", "P2002", 19.99, 2));

        // Second order (International customer)
        Address address2 = new Address("45 Queen St", "Toronto", "ON", "Canada");
        Customer customer2 = new Customer("Jane Smith", address2);
        Order order2 = new Order(customer2);
        order2.AddProduct(new Product("Desk Lamp", "P3003", 34.50, 1));
        order2.AddProduct(new Product("Notebook", "P4004", 2.75, 5));
        order2.AddProduct(new Product("Pen Set", "P5005", 5.25, 3));

        // Display order 1
        Console.WriteLine(order1.GetPackingLabel());
        Console.WriteLine(order1.GetShippingLabel());
        Console.WriteLine($"Total Cost: ${order1.GetTotalCost():0.00}\n");

        // Display order 2
        Console.WriteLine(order2.GetPackingLabel());
        Console.WriteLine(order2.GetShippingLabel());
        Console.WriteLine($"Total Cost: ${order2.GetTotalCost():0.00}");
    }
}
