using System.Net.Http.Json;
using System.Text.Json;
using Core.Entities;
using Core.Exceptions;

namespace Infrastructure.Clients;

/// <summary>Common part of the clients: any failure of the external API becomes an IssClientException.</summary>
public abstract class IssApiClient(HttpClient httpClient, string apiName)
{
    protected async Task<IssPosition> ReadAsync<TResponse>(
        string path, Func<TResponse, IssPosition> toPosition, CancellationToken cancellationToken)
    {
        try
        {
            var response = await httpClient.GetFromJsonAsync<TResponse>(path, cancellationToken);
            return response is null ? throw InvalidData() : toPosition(response);
        }
        catch (HttpRequestException exception)
        {
            throw new IssClientException($"{apiName} is not available.", exception);
        }
        catch (OperationCanceledException exception) when (!cancellationToken.IsCancellationRequested)
        {
            throw new IssClientException($"{apiName} took too long to respond.", exception);
        }
        catch (Exception exception) when (exception is JsonException or NotSupportedException or ArgumentOutOfRangeException)
        {
            throw InvalidData(exception);
        }
    }

    protected IssClientException InvalidData(Exception? exception = null) =>
        new($"{apiName} returned invalid data.", exception);

    protected static DateTime FromUnixTime(long seconds) => DateTimeOffset.FromUnixTimeSeconds(seconds).UtcDateTime;
}
