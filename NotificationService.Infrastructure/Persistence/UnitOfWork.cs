using WebStore.SharedKernel;

namespace NotificationService.Infrastructure.Persistence;

public sealed class UnitOfWork : IUnitOfWork
{
    private readonly NotificationDbContext _db;

    public UnitOfWork(NotificationDbContext db) => _db = db;

    public Task<int> SaveChangesAsync(CancellationToken ct = default)
        => _db.SaveChangesAsync(ct);
}