namespace Core.Entities;

/// <summary>A failed attempt to read the ISS position.</summary>
public class SyncError
{
    public const int MaxMessageLength = 500;

    private SyncError() { }

    public long Id { get; private set; }
    public DateTime OccurredAt { get; private set; }
    public string Message { get; private set; } = string.Empty;

    public static SyncError Create(string message, DateTime occurredAtUtc) => new()
    {
        Message = message.Length <= MaxMessageLength ? message : message[..MaxMessageLength],
        OccurredAt = occurredAtUtc
    };
}
