namespace WebStore.Application.DTOs.Carts;

public class CartDto
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public List<CartItemDto> Items { get; set; } = new();
    public decimal BaseTotalPrice => Items.Sum(x => x.SubtotalPrice);
    public decimal FinalTotalprice => Items.Sum(x => x.SubtotalPrice);
    public decimal TotalSavings => BaseTotalPrice - FinalTotalprice;
}
