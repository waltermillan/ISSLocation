using Core.Entities;
using Core.Exceptions;
using Core.Services;

namespace Tests;

public class IssTrackingServiceTests
{
    private static readonly DateTime Now = new(2026, 1, 10, 12, 0, 0, DateTimeKind.Utc);
    private readonly FakeUnitOfWork _unitOfWork = new();

    private IssTrackingService ServiceReading(Func<IssPosition> read) =>
        new(new FakeIssClient(read), _unitOfWork, new FixedTime(Now));

    [Fact]
    public async Task Saves_a_new_position()
    {
        var result = await ServiceReading(() => IssPosition.Create(10, 20, Now)).SyncAsync(CancellationToken.None);

        Assert.Equal(SyncResult.Saved, result);
        Assert.Single(_unitOfWork.StoredPositions);
        Assert.Equal(1, _unitOfWork.Saves);
    }

    [Fact]
    public async Task Does_not_save_the_same_moment_twice()
    {
        var service = ServiceReading(() => IssPosition.Create(10, 20, Now));
        await service.SyncAsync(CancellationToken.None);

        var result = await service.SyncAsync(CancellationToken.None);

        Assert.Equal(SyncResult.AlreadyStored, result);
        Assert.Single(_unitOfWork.StoredPositions);
    }

    [Fact]
    public async Task Stores_the_error_when_the_api_fails()
    {
        var result = await ServiceReading(() => throw new IssClientException("down")).SyncAsync(CancellationToken.None);

        Assert.Equal(SyncResult.Failed, result);
        Assert.Empty(_unitOfWork.StoredPositions);
        Assert.Equal("down", Assert.Single(_unitOfWork.StoredErrors).Message);
        Assert.Equal(1, _unitOfWork.Saves);
    }

    [Fact]
    public async Task Rejects_an_old_position()
    {
        var result = await ServiceReading(() => IssPosition.Create(10, 20, Now.AddHours(-11))).SyncAsync(CancellationToken.None);

        Assert.Equal(SyncResult.Failed, result);
        Assert.Empty(_unitOfWork.StoredPositions);
        Assert.Single(_unitOfWork.StoredErrors);
    }

    [Fact]
    public async Task Clean_up_removes_only_old_rows()
    {
        _unitOfWork.Add(IssPosition.Create(0, 0, Now.AddDays(-8)));
        _unitOfWork.Add(IssPosition.Create(0, 0, Now.AddDays(-6)));
        _unitOfWork.Add(SyncError.Create("old", Now.AddDays(-8)));

        var removed = await ServiceReading(() => throw new InvalidOperationException()).CleanUpAsync(7, CancellationToken.None);

        Assert.Equal(2, removed);
        Assert.Equal(Now.AddDays(-6), Assert.Single(_unitOfWork.StoredPositions).RecordedAt);
    }
}
