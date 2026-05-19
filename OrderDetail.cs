public class OrderDetail
{
    public Flower Flower { get; set; }
    public int Quantity { get; set; }

    public double GetTotal()
    {
        return Flower.Price * Quantity;
    }
}