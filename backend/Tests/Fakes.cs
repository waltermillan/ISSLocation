using System.Net;
using System.Text;
using Core.Entities;
using Core.Interfaces;

namespace Tests;

public class FixedTime(DateTime utcNow) : TimeProvider
{
    public override DateTimeOffset GetUtcNow() => new(utcNow, TimeSpan.Zero);
}

public class FakeIssClient(Func<IssPosition> read) : IIssLocationClient
{
    public Task<IssPosition> GetCurrentAsync(CancellationToken cancellationToken) => Task.FromResult(read());
}

public class FakeHttpHandler(Func<HttpResponseMessage> respond) : HttpMessageHandler
{
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
        Task.FromResult(respond());

    public static HttpClient ClientReturning(string json, HttpStatusCode status = HttpStatusCode.OK) =>
        ClientThat(() => new HttpResponseMessage(status)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json")
        });

    public static HttpClient ClientThat(Func<HttpResponseMessage> respond) =>
        new(new FakeHttpHandler(respond)) { BaseAddress = new Uri("http://iss.test/") };
}

/// <summary>Keeps the data in lists instead of in PostgreSQL.</summary>
public class FakeUnitOfWork : IUnitOfWork, IIssPositionRepository, ISyncErrorRepository
{
    public List<IssPosition> StoredPositions { get; } = [];
    public List<SyncError> StoredErrors { get; } = [];
    public int Saves { get; private set; }

    public IIssPositionRepository Positions => this;
    public ISyncErrorRepository SyncErrors => this;
    public Task<int> SaveAsync(CancellationToken cancellationToken) => Task.FromResult(++Saves);

    public void Add(IssPosition position) => StoredPositions.Add(position);
    public void Add(SyncError error) => StoredErrors.Add(error);

    public Task<bool> ExistsAsync(DateTime recordedAt, CancellationToken cancellationToken) =>
        Task.FromResult(StoredPositions.Any(p => p.RecordedAt == recordedAt));

    public Task<IReadOnlyList<IssPosition>> GetSinceAsync(DateTime since, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<IssPosition>>(
            StoredPositions.Where(p => p.RecordedAt >= since).OrderBy(p => p.RecordedAt).ToList());

    Task<IssPosition?> IIssPositionRepository.GetLatestAsync(CancellationToken cancellationToken) =>
        Task.FromResult(StoredPositions.MaxBy(p => p.RecordedAt));

    Task<SyncError?> ISyncErrorRepository.GetLatestAsync(CancellationToken cancellationToken) =>
        Task.FromResult(StoredErrors.MaxBy(e => e.OccurredAt));

    Task<int> IIssPositionRepository.DeleteOlderThanAsync(DateTime limit, CancellationToken cancellationToken) =>
        Task.FromResult(StoredPositions.RemoveAll(p => p.RecordedAt < limit));

    Task<int> ISyncErrorRepository.DeleteOlderThanAsync(DateTime limit, CancellationToken cancellationToken) =>
        Task.FromResult(StoredErrors.RemoveAll(e => e.OccurredAt < limit));
}
