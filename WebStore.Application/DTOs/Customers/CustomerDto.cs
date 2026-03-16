namespace WebStore.Application.DTOs.Customers;

public class CustomerDto
{
    public int Id { get; set; }
    public string CustomerName { get; set; } =null!;
    public string CustomerEmail { get; set; } =null !;
    public string CustomerPhone { get; set; } = null!;
    public string ShippingAddress { get; set; } = null!;
}
