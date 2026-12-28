using System.ComponentModel.DataAnnotations;

namespace API.Workers;

public class TrackingOptions
{
    public const string Section = "Tracking";

    // Open Notify asks clients not to poll more than once every 5 seconds.
    [Range(5, 3600)]
    public int IntervalSeconds { get; set; } = 10;

    [Range(1, 365)]
    public int RetentionDays { get; set; } = 7;
}
