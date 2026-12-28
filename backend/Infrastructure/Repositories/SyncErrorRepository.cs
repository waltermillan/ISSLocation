using Core.Entities;
using Core.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class SyncErrorRepository(IssDbContext context) : ISyncErrorRepository
{
    public void Add(SyncError error) => context.SyncErrors.Add(error);

    public Task<SyncError?> GetLatestAsync(CancellationToken cancellationToken) =>
        context.SyncErrors.AsNoTracking()
            .OrderByDescending(e => e.OccurredAt)
            .FirstOrDefaultAsync(cancellationToken);

    public Task<int> DeleteOlderThanAsync(DateTime limit, CancellationToken cancellationToken) =>
        context.SyncErrors.Where(e => e.OccurredAt < limit).ExecuteDeleteAsync(cancellationToken);
}
