namespace WebStore.Application.DTOs;

public class OrderItem
{
    public int Id { get; set; }
    public Order od { get; set; } = null!;
    public Product product { get; set; } = null!
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}