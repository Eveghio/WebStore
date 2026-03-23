using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WebStore.Application.DTOs;

namespace WebStore.Infrastructure.Persistence.Configuration
{
    internal class CartConfiguration : IEntityTypeConfiguration<Cart>
    {
        public void Configure(EntityTypeBuilder<Cart> builder)
        {
            builder.HasKey(c => c.Id);

            builder.HasOne(c => c.Customer)
                   .WithOne()
                   .HasForeignKey<Cart>(c => c.CustomerId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.ComplexProperty(c => c.Activity);

            builder.HasQueryFilter(c => c.Activity.IsActive);
        }
    }
}
