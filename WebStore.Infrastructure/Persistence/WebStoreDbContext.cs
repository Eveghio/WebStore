using Microsoft.EntityFrameworkCore;
using WebStore.Application.DTOs;

namespace WebStore.Infrastructure.Persistence
{
    public class WebStoreDbContext: DbContext
    {
        public WebStoreDbContext(DbContextOptions<WebStoreDbContext> options): base(options)
        { 
        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Cart> Carts { get; set; }
        public DbSet<CartItem> CartItems { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<User> users { get; set; }
        public DbSet<Admin> admins { get; set; }
        public DbSet<Customer> Customers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(WebStoreDbContext).Assembly);
            // Configure relationships and constraints here if needed
        }

    }
}
