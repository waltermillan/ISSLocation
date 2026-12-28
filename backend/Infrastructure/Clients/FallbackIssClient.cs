using Core.Entities;
using Core.Exceptions;
using Core.Interfaces;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Clients;

/// <summary>Uses the main API and, if it fails or sends an old position, the backup one.</summary>
public class FallbackIssClient(
    IIssLocationClient main,
    IIssLocationClient backup,
    TimeProvider timeProvider,
    ILogger<FallbackIssClient> logger) : IIssLocationClient
{
    // An API can keep answering "success" with a position from hours ago.
    private static readonly TimeSpan MaxAge = TimeSpan.FromMinutes(2);

    public async Task<IssPosition> GetCurrentAsync(CancellationToken cancellationToken)
    {
        try
        {
            return await ReadRecentAsync(main, cancellationToken);
        }
        catch (IssClientException mainError)
        {
            logger.LogWarning("Using the backup API. Reason: {Reason}", mainError.Message);
            try
            {
                return await ReadRecentAsync(backup, cancellationToken);
            }
            catch (IssClientException backupError)
            {
                throw new IssClientException($"{mainError.Message} {backupError.Message}", backupError);
            }
        }
    }

    private async Task<IssPosition> ReadRecentAsync(IIssLocationClient client, CancellationToken cancellationToken)
    {
        var position = await client.GetCurrentAsync(cancellationToken);

        return timeProvider.GetUtcNow().UtcDateTime - position.RecordedAt <= MaxAge
            ? position
            : throw new IssClientException($"{client.GetType().Name} returned an old position ({position.RecordedAt:u}).");
    }
}
