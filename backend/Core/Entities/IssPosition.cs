namespace Core.Entities;

/// <summary>Where the ISS was at a given moment.</summary>
public class IssPosition
{
    private IssPosition() { }

    public long Id { get; private set; }
    public double Latitude { get; private set; }
    public double Longitude { get; private set; }
    public DateTime RecordedAt { get; private set; }

    public static IssPosition Create(double latitude, double longitude, DateTime recordedAtUtc)
    {
        if (latitude is not (>= -90 and <= 90))
            throw new ArgumentOutOfRangeException(nameof(latitude), latitude, "Latitude must be between -90 and 90.");

        if (longitude is not (>= -180 and <= 180))
            throw new ArgumentOutOfRangeException(nameof(longitude), longitude, "Longitude must be between -180 and 180.");

        if (recordedAtUtc.Kind != DateTimeKind.Utc)
            throw new ArgumentException("The date must be in UTC.", nameof(recordedAtUtc));

        return new IssPosition { Latitude = latitude, Longitude = longitude, RecordedAt = recordedAtUtc };
    }
}
