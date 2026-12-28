using Core.Entities;
using Core.Exceptions;
using Infrastructure.Clients;
using Microsoft.Extensions.Logging.Abstractions;

namespace Tests;

public class FallbackIssClientTests
{
    private static readonly DateTime Now = new(2026, 1, 10, 12, 0, 0, DateTimeKind.Utc);

    private static IssPosition Recent(double latitude) => IssPosition.Create(latitude, 0, Now);
    private static IssPosition Old() => IssPosition.Create(0, 0, Now.AddHours(-11));
    private static IssPosition Fail() => throw new IssClientException("down");

    private static Task<IssPosition> Read(Func<IssPosition> main, Func<IssPosition> backup) =>
        new FallbackIssClient(new FakeIssClient(main), new FakeIssClient(backup),
            new FixedTime(Now), NullLogger<FallbackIssClient>.Instance).GetCurrentAsync(CancellationToken.None);

    [Fact]
    public async Task Uses_the_main_api_when_it_works()
    {
        var position = await Read(() => Recent(1), () => Recent(2));

        Assert.Equal(1.0, position.Latitude);
    }

    [Fact]
    public async Task Uses_the_backup_when_the_main_api_fails()
    {
        var position = await Read(Fail, () => Recent(2));

        Assert.Equal(2.0, position.Latitude);
    }

    [Fact]
    public async Task Uses_the_backup_when_the_main_position_is_old()
    {
        var position = await Read(Old, () => Recent(2));

        Assert.Equal(2.0, position.Latitude);
    }

    [Fact]
    public async Task Fails_when_neither_api_has_a_recent_position()
    {
        await Assert.ThrowsAsync<IssClientException>(() => Read(Fail, Old));
    }
}
