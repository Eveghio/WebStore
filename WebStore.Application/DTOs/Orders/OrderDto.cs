namespace WebStore.Application.DTOs.Orders;

public class OrderDto
{
    public int id { get; set; }
    public DateTime OrderDate { get; set; }
    public string Status { get; set; } = null!;
    public decimal GrandTotal { get; set; }
    public List<OrderItemDto> OrderItems { get; set; } = new();
}
