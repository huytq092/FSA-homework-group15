using System;

class Program
{
    static void Main(string[] args)
    {
        FlowerStore store = new FlowerStore();

        // sample data
        store.Flowers.Add(new Flower(1, "Rose", 10, 100));
        store.Flowers.Add(new Flower(2, "Tulip", 15, 50));
        store.Flowers.Add(new Flower(3, "Lily", 20, 30));

        while (true)
        {
            Console.WriteLine("\n===== MENU =====");
            Console.WriteLine("1. Show Flowers");
            Console.WriteLine("2. Add Flower");
            Console.WriteLine("3. Remove Flower");
            Console.WriteLine("4. Update Flower");
            Console.WriteLine("5. Create Order");
            Console.WriteLine("6. Show Orders");
            Console.WriteLine("7. Show Best-selling Flower");
            Console.WriteLine("8. Show Highest Revenue Flower");
            Console.WriteLine("9. Update Order Date");
            Console.WriteLine("10. Exit");

            Console.Write("Choose: ");
            int choice = int.Parse(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    store.ShowFlowers();
                    break;

                case 2:
                    store.AddFlower();
                    break;

                case 3:
                    store.RemoveFlower();
                    break;

                case 4:
                    store.UpdateFlower();
                    break;

                case 5:
                    store.CreateOrder();
                    break;

                case 6:
                    store.ShowOrders();
                    break;

                case 7:
                    store.ShowBestSellingFlower();
                    break;

                case 8:
                    store.ShowHighestRevenueFlower();
                    break;

                case 9:
                    store.UpdateOrderDate();
                    break;

                case 10:
                    return;

                default:
                    Console.WriteLine("Invalid choice!");
                    break;
            }
        }
    }
}
