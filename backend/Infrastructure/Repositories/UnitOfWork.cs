using Core.Interfaces;
using Infrastructure.Data;

namespace Infrastructure.Repositories;

public class UnitOfWork(IssDbContext context) : IUnitOfWork
{
    public IIssPositionRepository Positions { get; } = new IssPositionRepository(context);
    public ISyncErrorRepository SyncErrors { get; } = new SyncErrorRepository(context);

    public Task<int> SaveAsync(CancellationToken cancellationToken) => context.SaveChangesAsync(cancellationToken);
}
