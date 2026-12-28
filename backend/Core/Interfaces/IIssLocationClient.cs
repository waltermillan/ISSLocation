using Core.Entities;

namespace Core.Interfaces;

public interface IIssLocationClient
{
    /// <exception cref="Exceptions.IssClientException">The external API failed.</exception>
    Task<IssPosition> GetCurrentAsync(CancellationToken cancellationToken);
}
