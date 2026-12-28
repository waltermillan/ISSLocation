namespace API.Dtos;

public record PositionDto(double Latitude, double Longitude, DateTime RecordedAt);

/// <param name="IsLive">False when the last stored position is too old to be the current one.</param>
public record StatusDto(bool IsLive, DateTime? LastPositionAt, DateTime? LastErrorAt, string? LastError);

public record MapConfigDto(string? GeoapifyApiKey);
