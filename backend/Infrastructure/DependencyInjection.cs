using Core.Interfaces;
using Infrastructure.Clients;
using Infrastructure.Data;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("IssDb");
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException("Missing 'ConnectionStrings:IssDb'. See the README to set it with user-secrets.");

        var issApiUrl = configuration["IssApi:BaseUrl"]
            ?? throw new InvalidOperationException("Missing 'IssApi:BaseUrl' in appsettings.json.");

        services.AddDbContext<IssDbContext>(options => options.UseNpgsql(connectionString));
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        services.AddHttpClient<IIssLocationClient, WhereTheIssAtClient>(client =>
        {
            client.BaseAddress = new Uri(issApiUrl);
            client.Timeout = TimeSpan.FromSeconds(8);
        });

        return services;
    }
}
