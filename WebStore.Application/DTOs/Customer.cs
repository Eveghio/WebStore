namespace WebStore.Application.DTOs;

public sealed class Customer : User
{
    public string ShippingAddress { get; set; } = null!;
}
