using System.Globalization;
using System.Net;
using Core.Exceptions;
using Infrastructure.Clients;

namespace Tests;

public class OpenNotifyClientTests
{
    private const string ValidJson =
        """{"message":"success","timestamp":1765556396,"iss_position":{"longitude":"-138.6803","latitude":"41.8240"}}""";

    [Theory]
    [InlineData("en-US")]
    [InlineData("es-ES")]
    public async Task Reads_the_position_in_any_culture(string culture)
    {
        var previous = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = new CultureInfo(culture);
        try
        {
            var client = new OpenNotifyClient(FakeHttpHandler.ClientReturning(ValidJson));

            var position = await client.GetCurrentAsync(CancellationToken.None);

            Assert.Equal(41.8240, position.Latitude);
            Assert.Equal(-138.6803, position.Longitude);
            Assert.Equal(new DateTime(2025, 12, 12, 16, 19, 56, DateTimeKind.Utc), position.RecordedAt);
        }
        finally
        {
            CultureInfo.CurrentCulture = previous;
        }
    }

    [Theory]
    [InlineData("""{"message":"failure"}""")]
    [InlineData("""{"message":"success","timestamp":1765556396}""")]
    [InlineData("""{"message":"success","timestamp":1765556396,"iss_position":{"longitude":"abc","latitude":"1"}}""")]
    [InlineData("""{"message":"success","timestamp":1765556396,"iss_position":{"longitude":"1","latitude":"95"}}""")]
    [InlineData("<html>Error</html>")]
    public async Task Invalid_answers_become_a_client_exception(string body)
    {
        var client = new OpenNotifyClient(FakeHttpHandler.ClientReturning(body));

        await Assert.ThrowsAsync<IssClientException>(() => client.GetCurrentAsync(CancellationToken.None));
    }

    [Fact]
    public async Task Http_errors_become_a_client_exception()
    {
        var client = new OpenNotifyClient(FakeHttpHandler.ClientReturning("", HttpStatusCode.ServiceUnavailable));

        await Assert.ThrowsAsync<IssClientException>(() => client.GetCurrentAsync(CancellationToken.None));
    }

    [Fact]
    public async Task Timeouts_become_a_client_exception()
    {
        var client = new OpenNotifyClient(FakeHttpHandler.ClientThat(() => throw new TaskCanceledException()));

        await Assert.ThrowsAsync<IssClientException>(() => client.GetCurrentAsync(CancellationToken.None));
    }
}
