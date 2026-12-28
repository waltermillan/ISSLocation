using System.Net;
using Core.Exceptions;
using Infrastructure.Clients;

namespace Tests;

public class WhereTheIssAtClientTests
{
    [Fact]
    public async Task Reads_the_position()
    {
        var client = new WhereTheIssAtClient(FakeHttpHandler.ClientReturning(
            """{"name":"iss","id":25544,"latitude":51.04,"longitude":-50.74,"altitude":422.8,"timestamp":1765556396}"""));

        var position = await client.GetCurrentAsync(CancellationToken.None);

        Assert.Equal(51.04, position.Latitude);
        Assert.Equal(-50.74, position.Longitude);
        Assert.Equal(new DateTime(2025, 12, 12, 16, 19, 56, DateTimeKind.Utc), position.RecordedAt);
    }

    [Theory]
    [InlineData("{}")]
    [InlineData("null")]
    [InlineData("<html>Error</html>")]
    [InlineData("""{"latitude":95,"longitude":0,"timestamp":1765556396}""")]
    public async Task Invalid_answers_become_a_client_exception(string body)
    {
        var client = new WhereTheIssAtClient(FakeHttpHandler.ClientReturning(body));

        await Assert.ThrowsAsync<IssClientException>(() => client.GetCurrentAsync(CancellationToken.None));
    }

    [Fact]
    public async Task Http_errors_become_a_client_exception()
    {
        var client = new WhereTheIssAtClient(FakeHttpHandler.ClientReturning("", HttpStatusCode.ServiceUnavailable));

        await Assert.ThrowsAsync<IssClientException>(() => client.GetCurrentAsync(CancellationToken.None));
    }

    [Fact]
    public async Task Timeouts_become_a_client_exception()
    {
        var client = new WhereTheIssAtClient(FakeHttpHandler.ClientThat(() => throw new TaskCanceledException()));

        await Assert.ThrowsAsync<IssClientException>(() => client.GetCurrentAsync(CancellationToken.None));
    }
}
