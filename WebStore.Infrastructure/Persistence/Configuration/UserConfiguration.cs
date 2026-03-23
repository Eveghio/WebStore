using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WebStore.Application.DTOs;

namespace WebStore.Infrastructure.Persistence.Configuration
{
    public  class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable("Users");

            builder.HasKey(u => u.Id);

            builder.Property(u => u.Username)
                   .IsRequired()
                   .HasMaxLength(50);

            builder.Property(u => u.Email)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.HasIndex(u => u.Email)
                   .IsUnique();


            builder.Property(u => u.PasswordHash)
                   .IsRequired()
                   .HasMaxLength(200);

            builder.ComplexProperty(u => u.Activity);

            builder.HasDiscriminator<string>("UserType")
                   .HasValue<Admin>("Admin")
                   .HasValue<Customer>("Customer");

            builder.HasQueryFilter(u => u.Activity.IsActive);
        }
    }
}
