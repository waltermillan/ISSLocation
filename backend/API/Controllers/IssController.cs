using System.ComponentModel.DataAnnotations;
using API.Dtos;
using API.Workers;
using Core.Entities;
using Core.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace API.Controllers;

[ApiController]
[Route("api/iss")]
public class IssController(IUnitOfWork unitOfWork, TimeProvider timeProvider, IOptions<TrackingOptions> options)
    : ControllerBase
{
    /// <summary>Last known position of the ISS.</summary>
    [HttpGet("current")]
    [ProducesResponseType<PositionDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PositionDto>> GetCurrent(CancellationToken cancellationToken)
    {
        var position = await unitOfWork.Positions.GetLatestAsync(cancellationToken);
        return position is null ? NotFound() : ToDto(position);
    }

    /// <summary>Path followed during the last minutes. One orbit takes about 90 minutes.</summary>
    [HttpGet("track")]
    [ProducesResponseType<IEnumerable<PositionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IEnumerable<PositionDto>>> GetTrack(
        [FromQuery, Range(1, 1440)] int minutes = 90,
        CancellationToken cancellationToken = default)
    {
        var since = timeProvider.GetUtcNow().UtcDateTime.AddMinutes(-minutes);
        var positions = await unitOfWork.Positions.GetSinceAsync(since, cancellationToken);
        return Ok(positions.Select(ToDto));
    }

    /// <summary>Tells whether the data is live, and the last error if there was one.</summary>
    [HttpGet("status")]
    [ProducesResponseType<StatusDto>(StatusCodes.Status200OK)]
    public async Task<ActionResult<StatusDto>> GetStatus(CancellationToken cancellationToken)
    {
        var position = await unitOfWork.Positions.GetLatestAsync(cancellationToken);
        var error = await unitOfWork.SyncErrors.GetLatestAsync(cancellationToken);

        // Three missed readings in a row mean that we are no longer showing live data.
        var maxAge = TimeSpan.FromSeconds(options.Value.IntervalSeconds * 3);
        var isLive = position is not null && timeProvider.GetUtcNow().UtcDateTime - position.RecordedAt <= maxAge;

        return new StatusDto(isLive, position?.RecordedAt, error?.OccurredAt, error?.Message);
    }

    private static PositionDto ToDto(IssPosition position) =>
        new(position.Latitude, position.Longitude, position.RecordedAt);
}
