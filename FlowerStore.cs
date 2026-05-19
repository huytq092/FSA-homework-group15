using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

public class FlowerStore
{
    public List<Flower> Flowers = new List<Flower>();
    public List<Customer> Customers = new List<Customer>();
    public List<Order> Orders = new List<Order>();

    public void ShowFlowers()
    {
        Console.WriteLine("\n=== Flower List ===");
        foreach (var f in Flowers)
        {
            f.Display();
        }
    }

    public void AddFlower()
    {
        Console.Write("Enter ID: ");
        int id = int.Parse(Console.ReadLine());

        Console.Write("Enter Name: ");
        string name = Console.ReadLine();

        Console.Write("Enter Price: ");
        double price = double.Parse(Console.ReadLine());

        Console.Write("Enter Quantity: ");
        int quantity = int.Parse(Console.ReadLine());

        Flowers.Add(new Flower(id, name, price, quantity));
        Console.WriteLine("Added successfully!");
    }

    public void RemoveFlower()
    {
        Console.Write("Enter Flower ID to remove: ");
        int id = int.Parse(Console.ReadLine());

        var f = Flowers.Find(x => x.Id == id);

        if (f != null)
        {
            Flowers.Remove(f);
            Console.WriteLine("Removed successfully!");
        }
        else
        {
            Console.WriteLine("Flower not found!");
        }
    }

    public void UpdateFlower()
    {
        Console.Write("Enter Flower ID to update: ");
        int id = int.Parse(Console.ReadLine());

        var f = Flowers.Find(x => x.Id == id);

        if (f != null)
        {
            Console.Write("New Name: ");
            f.Name = Console.ReadLine();

            Console.Write("New Price: ");
            f.Price = double.Parse(Console.ReadLine());

            Console.Write("New Quantity: ");
            f.Quantity = int.Parse(Console.ReadLine());

            Console.WriteLine("Updated successfully!");
        }
        else
        {
            Console.WriteLine("Flower not found!");
        }
    }

    public Flower FindFlowerById(int id)
    {
        return Flowers.Find(f => f.Id == id);
    }

    public void CreateOrder()
    {
        Console.Write("Enter Customer Name: ");
        string name = Console.ReadLine();
        DateTime orderDate = ReadOrderDateFromConsole("Enter order date (dd/MM/yyyy): ");

        Customer cus = new Customer(Customers.Count + 1, name);
        Customers.Add(cus);

        Order order = new Order(Orders.Count + 1, cus, orderDate);

        while (true)
        {
            Console.WriteLine("\n===== SELECT FLOWERS =====");
            ShowFlowers();

            Console.Write("Enter flower ID to buy (0 to finish): ");
            int id = int.Parse(Console.ReadLine());

            if (id == 0)
            {
                break;
            }

            Flower f = FindFlowerById(id);

            if (f == null)
            {
                Console.WriteLine("Flower not found!");
                continue;
            }

            Console.Write("Enter quantity: ");
            int qty = int.Parse(Console.ReadLine());

            if (qty > f.Quantity)
            {
                Console.WriteLine("Not enough stock!");
                continue;
            }

            order.AddDetail(new OrderDetail
            {
                Flower = f,
                Quantity = qty
            });

            f.Quantity -= qty;

            Console.WriteLine("Added to order!");
        }

        Orders.Add(order);

        Console.WriteLine("\n===== INVOICE =====");
        Console.WriteLine($"Customer: {cus.Name}");
        Console.WriteLine($"Order date: {order.OrderDate:dd/MM/yyyy}");

        double total = 0;

        foreach (var d in order.Details)
        {
            double money = d.Flower.Price * d.Quantity;
            total += money;

            Console.WriteLine($"Flower: {d.Flower.Name} | Qty: {d.Quantity} | Price: {d.Flower.Price} | Subtotal: {money}");
        }

        Console.WriteLine("--------------------------");
        Console.WriteLine($"TOTAL: {total}");
    }

    public void ShowOrders()
    {
        if (Orders.Count == 0)
        {
            Console.WriteLine("No orders yet!");
            return;
        }

        Console.WriteLine("\n=== Order List ===");
        foreach (var order in Orders)
        {
            order.Display();
            Console.WriteLine("--------------------------");
        }
    }

    public void ShowBestSellingFlower()
    {
        if (Orders.Count == 0)
        {
            Console.WriteLine("No orders yet!");
            return;
        }

        var best = Orders
            .SelectMany(o => o.Details)
            .GroupBy(d => d.Flower.Id)
            .Select(g => new
            {
                Flower = g.First().Flower,
                TotalQuantity = g.Sum(x => x.Quantity)
            })
            .OrderByDescending(x => x.TotalQuantity)
            .FirstOrDefault();

        if (best == null)
        {
            Console.WriteLine("No order details to calculate.");
            return;
        }

        Console.WriteLine($"Best-selling flower: {best.Flower.Name} | Total sold: {best.TotalQuantity}");
    }

    public void ShowHighestRevenueFlower()
    {
        if (Orders.Count == 0)
        {
            Console.WriteLine("No orders yet!");
            return;
        }

        var best = Orders
            .SelectMany(o => o.Details)
            .GroupBy(d => d.Flower.Id)
            .Select(g => new
            {
                Flower = g.First().Flower,
                Revenue = g.Sum(x => x.GetTotal())
            })
            .OrderByDescending(x => x.Revenue)
            .FirstOrDefault();

        if (best == null)
        {
            Console.WriteLine("No order details to calculate.");
            return;
        }

        Console.WriteLine($"Highest revenue flower: {best.Flower.Name} | Revenue: {best.Revenue}");
    }

    public void UpdateOrderDate()
    {
        if (Orders.Count == 0)
        {
            Console.WriteLine("No orders yet!");
            return;
        }

        Console.Write("Enter Order ID to update date: ");
        int orderId = int.Parse(Console.ReadLine());

        var order = Orders.Find(o => o.Id == orderId);
        if (order == null)
        {
            Console.WriteLine("Order not found!");
            return;
        }

        DateTime newDate = ReadOrderDateFromConsole("Enter new order date (dd/MM/yyyy): ");
        order.OrderDate = newDate;

        Console.WriteLine($"Updated order {order.Id} date to {order.OrderDate:dd/MM/yyyy}.");
    }

    private DateTime ReadOrderDateFromConsole(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine();

            if (DateTime.TryParseExact(
                    input,
                    new[] { "dd/MM/yyyy", "d/M/yyyy", "yyyy-MM-dd" },
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out var date))
            {
                return date;
            }

            Console.WriteLine("Invalid date format. Use dd/MM/yyyy or yyyy-MM-dd.");
        }
    }
}
