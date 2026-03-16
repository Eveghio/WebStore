namespace WebStore.Application.DTOs.Carts;

public class CartItemDto
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = null!;
    public decimal BaseUnitPrice { get; set; }
    public decimal FinalUnitPrice { get; set; }
    public int Quantity { get; set; }
    public decimal SubtotalPrice => FinalUnitPrice * Quantity;
}
