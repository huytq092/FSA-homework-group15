using System;
using System.Collections.Generic;
using System.Linq;

public class Order
{
    public int Id { get; set; }
    public Customer Customer { get; set; }
    public DateTime OrderDate { get; set; }
    public List<OrderDetail> Details { get; set; }

    public Order(int id, Customer customer, DateTime orderDate)
    {
        Id = id;
        Customer = customer;
        OrderDate = orderDate;
        Details = new List<OrderDetail>();
    }

    public void AddDetail(OrderDetail detail)
    {
        Details.Add(detail);
    }
    public void RemoveDetail(int flowerId)
    {
        var detail = Details.Find(d => d.Flower.Id == flowerId);

        if (detail != null)
        {
            Details.Remove(detail);
            Console.WriteLine("Removed from order!");
        }
        else
        {
            Console.WriteLine("Item not found in order!");
        }
    }

    public double GetTotalAmount()
    {
        return Details.Sum(d => d.GetTotal());
    }

    public void Display()
    {
        Console.WriteLine($"Order ID: {Id}, Customer: {Customer.Name}, Date: {OrderDate:dd/MM/yyyy}");
        foreach (var d in Details)
        {
            Console.WriteLine($"  Flower: {d.Flower.Name}, Qty: {d.Quantity}, Total: {d.GetTotal()}");
        }
        Console.WriteLine($"Total Amount: {GetTotalAmount()}");
    }
}
