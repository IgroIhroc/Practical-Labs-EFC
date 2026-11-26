namespace Shopping.Models;

public sealed class Order
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public Customer Customer { get; set; } = null!;
    public int SupermarketId { get; set; }
    public Supermarket Supermarket { get; set; } = null!;
    public DateTime OrderDate { get; set; }
    public byte[] Version { get; set; } = null!;
    public ICollection<OrderDetails> Details { get; set; } = [];

    public decimal Total => Details.Sum(line => line.Total);
}
