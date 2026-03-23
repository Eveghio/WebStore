namespace WebStore.Application.DTOs;

public abstract class User
{
    public int Id { get; set; }

    public string Username { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public ActivityInfo Activity { get; set; } = null!;

}
