using Core.Entities;
using Core.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class IssPositionRepository(IssDbContext context) : IIssPositionRepository
{
    public void Add(IssPosition position) => context.Positions.Add(position);

    public Task<bool> ExistsAsync(DateTime recordedAt, CancellationToken cancellationToken) =>
        context.Positions.AnyAsync(p => p.RecordedAt == recordedAt, cancellationToken);

    public Task<IssPosition?> GetLatestAsync(CancellationToken cancellationToken) =>
        context.Positions.AsNoTracking()
            .OrderByDescending(p => p.RecordedAt)
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<IReadOnlyList<IssPosition>> GetSinceAsync(DateTime since, CancellationToken cancellationToken) =>
        await context.Positions.AsNoTracking()
            .Where(p => p.RecordedAt >= since)
            .OrderBy(p => p.RecordedAt)
            .ToListAsync(cancellationToken);

    public Task<int> DeleteOlderThanAsync(DateTime limit, CancellationToken cancellationToken) =>
        context.Positions.Where(p => p.RecordedAt < limit).ExecuteDeleteAsync(cancellationToken);
}
