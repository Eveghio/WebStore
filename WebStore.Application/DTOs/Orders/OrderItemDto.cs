namespace WebStore.Application.DTOs.Orders;

public class OrderItemDto
{
    public int OrderItemId { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } =null!;
    public int Quantity { get; set; }
    public decimal BaseUnitPrice { get; set; }
    public decimal FinalUnitPrice { get; set; }
    public decimal SubtotalPrice => FinalUnitPrice * Quantity;
}