using API.Controllers;
using API.Dtos;
using API.Workers;
using Core.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace Tests;

public class IssControllerTests
{
    private static readonly DateTime Now = new(2026, 1, 10, 12, 0, 0, DateTimeKind.Utc);
    private readonly FakeUnitOfWork _unitOfWork = new();

    private IssController Controller =>
        new(_unitOfWork, new FixedTime(Now), Options.Create(new TrackingOptions { IntervalSeconds = 10 }));

    [Fact]
    public async Task Current_is_404_when_there_is_no_data()
    {
        var response = await Controller.GetCurrent(CancellationToken.None);

        Assert.IsType<NotFoundResult>(response.Result);
    }

    [Fact]
    public async Task Current_returns_the_latest_position()
    {
        _unitOfWork.Add(IssPosition.Create(1, 1, Now));
        _unitOfWork.Add(IssPosition.Create(2, 2, Now.AddMinutes(-1)));

        var response = await Controller.GetCurrent(CancellationToken.None);

        Assert.Equal(new PositionDto(1, 1, Now), response.Value);
    }

    [Theory]
    [InlineData(30, true)]
    [InlineData(31, false)]
    public async Task Status_is_live_only_with_recent_data(int secondsAgo, bool expected)
    {
        _unitOfWork.Add(IssPosition.Create(1, 1, Now.AddSeconds(-secondsAgo)));

        var response = await Controller.GetStatus(CancellationToken.None);

        Assert.Equal(expected, response.Value!.IsLive);
    }
}
