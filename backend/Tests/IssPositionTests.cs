using Core.Entities;

namespace Tests;

public class IssPositionTests
{
    private static readonly DateTime Now = new(2026, 1, 1, 12, 0, 0, DateTimeKind.Utc);

    [Theory]
    [InlineData(90, 180)]
    [InlineData(-90, -180)]
    public void Create_accepts_the_limits(double latitude, double longitude)
    {
        var position = IssPosition.Create(latitude, longitude, Now);

        Assert.Equal(latitude, position.Latitude);
        Assert.Equal(longitude, position.Longitude);
    }

    [Theory]
    [InlineData(90.1, 0)]
    [InlineData(-90.1, 0)]
    [InlineData(0, 180.1)]
    [InlineData(0, -180.1)]
    [InlineData(double.NaN, 0)]
    public void Create_rejects_impossible_coordinates(double latitude, double longitude)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => IssPosition.Create(latitude, longitude, Now));
    }

    [Fact]
    public void Create_rejects_dates_that_are_not_utc()
    {
        var local = DateTime.SpecifyKind(Now, DateTimeKind.Local);

        Assert.Throws<ArgumentException>(() => IssPosition.Create(0, 0, local));
    }
}
