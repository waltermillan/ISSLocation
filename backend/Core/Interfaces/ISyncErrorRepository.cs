using Core.Entities;

namespace Core.Interfaces;

public interface ISyncErrorRepository
{
    void Add(SyncError error);
    Task<SyncError?> GetLatestAsync(CancellationToken cancellationToken);
    Task<int> DeleteOlderThanAsync(DateTime limit, CancellationToken cancellationToken);
}
