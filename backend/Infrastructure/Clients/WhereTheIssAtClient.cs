using System.Text.Json.Serialization;
using Core.Entities;
using Core.Interfaces;

namespace Infrastructure.Clients;

/// <summary>Client for https://api.wheretheiss.at/v1/satellites/25544 (25544 is the ISS catalog number).</summary>
public class WhereTheIssAtClient(HttpClient httpClient) : IssApiClient(httpClient, "Where the ISS at"), IIssLocationClient
{
    public Task<IssPosition> GetCurrentAsync(CancellationToken cancellationToken) =>
        ReadAsync<SatelliteResponse>("satellites/25544", ToPosition, cancellationToken);

    private IssPosition ToPosition(SatelliteResponse response) =>
        response is { Latitude: { } latitude, Longitude: { } longitude, Timestamp: { } timestamp }
            ? IssPosition.Create(latitude, longitude, FromUnixTime(timestamp))
            : throw InvalidData();

    private sealed record SatelliteResponse(
        [property: JsonPropertyName("latitude")] double? Latitude,
        [property: JsonPropertyName("longitude")] double? Longitude,
        [property: JsonPropertyName("timestamp")] long? Timestamp);
}
