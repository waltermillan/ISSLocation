using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Core.Entities;
using Core.Exceptions;
using Core.Interfaces;

namespace Infrastructure.Clients;

/// <summary>Client for https://api.wheretheiss.at/v1/satellites/25544 (25544 is the ISS catalog number).</summary>
public class WhereTheIssAtClient(HttpClient httpClient) : IIssLocationClient
{
    public async Task<IssPosition> GetCurrentAsync(CancellationToken cancellationToken)
    {
        try
        {
            var response = await httpClient.GetFromJsonAsync<SatelliteResponse>("satellites/25544", cancellationToken);

            if (response is not { Latitude: { } latitude, Longitude: { } longitude, Timestamp: { } timestamp })
                throw new IssClientException("The ISS API did not return a position.");

            return IssPosition.Create(latitude, longitude, DateTimeOffset.FromUnixTimeSeconds(timestamp).UtcDateTime);
        }
        catch (HttpRequestException exception)
        {
            throw new IssClientException("The ISS API is not available.", exception);
        }
        catch (OperationCanceledException exception) when (!cancellationToken.IsCancellationRequested)
        {
            throw new IssClientException("The ISS API took too long to respond.", exception);
        }
        catch (Exception exception) when (exception is JsonException or NotSupportedException or ArgumentOutOfRangeException)
        {
            throw new IssClientException("The ISS API returned invalid data.", exception);
        }
    }

    private sealed record SatelliteResponse(
        [property: JsonPropertyName("latitude")] double? Latitude,
        [property: JsonPropertyName("longitude")] double? Longitude,
        [property: JsonPropertyName("timestamp")] long? Timestamp);
}
