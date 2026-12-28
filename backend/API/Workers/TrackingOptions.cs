using System.ComponentModel.DataAnnotations;

namespace API.Workers;

public class TrackingOptions
{
    public const string Section = "Tracking";

    // The ISS API is free and shared, so do not ask too often.
    [Range(5, 3600)]
    public int IntervalSeconds { get; set; } = 10;

    [Range(1, 365)]
    public int RetentionDays { get; set; } = 7;
}
