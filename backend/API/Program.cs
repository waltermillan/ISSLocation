using API.Workers;
using Core.Services;
using Infrastructure;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Serilog;
using Serilog.Events;

var builder = WebApplication.CreateBuilder(args);

// Console logging is on by default; Serilog adds one file per day.
var fileLogger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
    .MinimumLevel.Override("System", LogEventLevel.Warning)
    .WriteTo.File("logs/iss-location-.log", rollingInterval: RollingInterval.Day, retainedFileCountLimit: 7)
    .CreateLogger();
builder.Logging.AddSerilog(fileLogger, dispose: true);

builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddScoped<IssTrackingService>();
builder.Services.AddSingleton(TimeProvider.System);

builder.Services.AddOptions<TrackingOptions>()
    .BindConfiguration(TrackingOptions.Section)
    .ValidateDataAnnotations()
    .ValidateOnStart();
builder.Services.AddHostedService<IssTrackingWorker>();

builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Errors are returned as ProblemDetails, without internal details.
app.UseExceptionHandler();
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
    app.UseHttpsRedirection();
}

app.MapControllers();

// If the database is not ready, the API stops here with a clear error.
using (var scope = app.Services.CreateScope())
{
    await scope.ServiceProvider.GetRequiredService<IssDbContext>().Database.MigrateAsync();
}

app.Run();
