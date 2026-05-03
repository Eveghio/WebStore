using Microsoft.EntityFrameworkCore;
using NotificationService.Domain.Entities;

namespace NotificationService.Infrastructure.Persistence;

public sealed class NotificationDbContext : DbContext
{
    public NotificationDbContext(DbContextOptions<NotificationDbContext> options)
        : base(options) { }

    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<NotificationLog> NotificationLogs => Set<NotificationLog>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        mb.Entity<Notification>(b =>
        {
            b.HasKey(x => x.Id);
            b.Property(x => x.Recipient).HasMaxLength(320).IsRequired();
            b.Property(x => x.Subject).HasMaxLength(500).IsRequired();
            b.Property(x => x.Body).HasMaxLength(4000).IsRequired();
            b.Property(x => x.Channel).HasConversion<string>();
            b.Property(x => x.Status).HasConversion<string>();
        });

        mb.Entity<NotificationLog>(b =>
        {
            b.HasKey(x => x.Id);
            b.Property(x => x.Message).HasMaxLength(1000);
        });
    }
}