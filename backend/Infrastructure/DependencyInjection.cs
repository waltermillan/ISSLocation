using Core.Interfaces;
using Infrastructure.Clients;
using Infrastructure.Data;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("IssDb");
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException("Missing 'ConnectionStrings:IssDb'. See the README to set it with user-secrets.");

        services.AddDbContext<IssDbContext>(options => options.UseNpgsql(connectionString));
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        AddIssApi<WhereTheIssAtClient>(services, configuration, "IssApi:WhereTheIssAtUrl");
        AddIssApi<OpenNotifyClient>(services, configuration, "IssApi:OpenNotifyUrl");

        services.AddScoped<IIssLocationClient>(provider => new FallbackIssClient(
            main: provider.GetRequiredService<WhereTheIssAtClient>(),
            backup: provider.GetRequiredService<OpenNotifyClient>(),
            provider.GetRequiredService<TimeProvider>(),
            provider.GetRequiredService<ILogger<FallbackIssClient>>()));

        return services;
    }

    private static void AddIssApi<TClient>(IServiceCollection services, IConfiguration configuration, string urlKey)
        where TClient : class
    {
        var url = configuration[urlKey]
            ?? throw new InvalidOperationException($"Missing '{urlKey}' in appsettings.json.");

        services.AddHttpClient<TClient>(client =>
        {
            client.BaseAddress = new Uri(url);
            client.Timeout = TimeSpan.FromSeconds(5);
        });
    }
}
