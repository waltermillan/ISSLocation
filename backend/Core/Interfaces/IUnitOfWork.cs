namespace Core.Interfaces;

public interface IUnitOfWork
{
    IIssPositionRepository Positions { get; }
    ISyncErrorRepository SyncErrors { get; }
    Task<int> SaveAsync(CancellationToken cancellationToken);
}
