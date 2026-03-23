namespace WebStore.Application.DTOs;

public class Order
{
    public int id { get; set; }
    public Customer Customer { get; set; } = null!;
    public DateTime OrderDate { get; set; } = DateTime.UtcNow;
    public string Status { get; set; } = null!;
    public decimal TotalPrice { get; set; }
    public List<OrderItem> OrderItems { get; set; } = new();
}
