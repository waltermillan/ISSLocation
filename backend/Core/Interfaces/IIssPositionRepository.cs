using Core.Entities;

namespace Core.Interfaces;

public interface IIssPositionRepository
{
    void Add(IssPosition position);
    Task<bool> ExistsAsync(DateTime recordedAt, CancellationToken cancellationToken);
    Task<IssPosition?> GetLatestAsync(CancellationToken cancellationToken);
    Task<IReadOnlyList<IssPosition>> GetSinceAsync(DateTime since, CancellationToken cancellationToken);
    Task<int> DeleteOlderThanAsync(DateTime limit, CancellationToken cancellationToken);
}
