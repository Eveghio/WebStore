namespace WebStore.Application.DTOs;

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public ActivityInfo Activity { get; set; } = null!;
}
