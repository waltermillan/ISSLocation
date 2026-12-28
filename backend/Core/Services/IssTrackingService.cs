using Core.Entities;
using Core.Exceptions;
using Core.Interfaces;

namespace Core.Services;

/// <summary>Reads the current ISS position and stores it.</summary>
public class IssTrackingService(IIssLocationClient client, IUnitOfWork unitOfWork, TimeProvider timeProvider)
{
    // An API can keep answering "success" with a position from hours ago.
    private static readonly TimeSpan MaxAge = TimeSpan.FromMinutes(2);

    public async Task<SyncResult> SyncAsync(CancellationToken cancellationToken)
    {
        IssPosition position;
        try
        {
            position = await client.GetCurrentAsync(cancellationToken);

            if (UtcNow - position.RecordedAt > MaxAge)
                throw new IssClientException($"The ISS API returned an old position ({position.RecordedAt:u}).");
        }
        catch (IssClientException exception)
        {
            unitOfWork.SyncErrors.Add(SyncError.Create(exception.Message, UtcNow));
            await unitOfWork.SaveAsync(cancellationToken);
            return SyncResult.Failed;
        }

        if (await unitOfWork.Positions.ExistsAsync(position.RecordedAt, cancellationToken))
            return SyncResult.AlreadyStored;

        unitOfWork.Positions.Add(position);
        await unitOfWork.SaveAsync(cancellationToken);
        return SyncResult.Saved;
    }

    /// <summary>Removes old rows so that the tables do not grow forever.</summary>
    public async Task<int> CleanUpAsync(int retentionDays, CancellationToken cancellationToken)
    {
        var limit = UtcNow.AddDays(-retentionDays);
        return await unitOfWork.Positions.DeleteOlderThanAsync(limit, cancellationToken)
             + await unitOfWork.SyncErrors.DeleteOlderThanAsync(limit, cancellationToken);
    }

    private DateTime UtcNow => timeProvider.GetUtcNow().UtcDateTime;
}
