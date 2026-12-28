using System.Globalization;
using System.Text.Json.Serialization;
using Core.Entities;
using Core.Interfaces;

namespace Infrastructure.Clients;

/// <summary>Client for http://api.open-notify.org/iss-now.json</summary>
public class OpenNotifyClient(HttpClient httpClient) : IssApiClient(httpClient, "Open Notify"), IIssLocationClient
{
    public Task<IssPosition> GetCurrentAsync(CancellationToken cancellationToken) =>
        ReadAsync<IssNowResponse>("iss-now.json", ToPosition, cancellationToken);

    private IssPosition ToPosition(IssNowResponse response) =>
        response is { Message: "success", Position: { } position }
            ? IssPosition.Create(
                ParseCoordinate(position.Latitude),
                ParseCoordinate(position.Longitude),
                FromUnixTime(response.Timestamp))
            : throw InvalidData();

    // The API sends coordinates as text with a dot ("41.8240"). InvariantCulture is needed:
    // on a computer set to Spanish, "41.8240" would be read as 418240.
    private double ParseCoordinate(string? value) =>
        double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var coordinate)
            ? coordinate
            : throw InvalidData();

    private sealed record IssNowResponse(
        [property: JsonPropertyName("message")] string? Message,
        [property: JsonPropertyName("timestamp")] long Timestamp,
        [property: JsonPropertyName("iss_position")] IssNowPosition? Position);

    private sealed record IssNowPosition(
        [property: JsonPropertyName("latitude")] string? Latitude,
        [property: JsonPropertyName("longitude")] string? Longitude);
}
