using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using ThreatGuard.Api.Clients;
using ThreatGuard.Api.Data;
using ThreatGuard.Api.Middleware;
using ThreatGuard.Domain.Interfaces;
using ThreatGuard.Domain.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<ReputationApiOptions>(
    builder.Configuration.GetSection(ReputationApiOptions.SectionName));

builder.Services.AddDbContext<ThreatGuardDbContext>(options =>
{
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
                           ?? "Data Source=threatguard.db";
    options.UseSqlite(connectionString);
});

builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton<IndicatorValidator>();
builder.Services.AddSingleton<ThreatScoringEngine>();
builder.Services.AddScoped<IScanRepository, EfScanRepository>();
builder.Services.AddScoped<ScanService>();

builder.Services.AddHttpClient<IReputationClient, HttpReputationClient>((sp, client) =>
{
    var options = sp.GetRequiredService<IOptions<ReputationApiOptions>>().Value;
    client.BaseAddress = new Uri(options.BaseUrl);
    client.Timeout = TimeSpan.FromSeconds(options.TimeoutSeconds);
});

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

builder.Services
    .AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

builder.Services.AddOpenApi();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ThreatGuardDbContext>();
    dbContext.Database.EnsureCreated();
}

app.UseExceptionHandler();
app.UseDefaultFiles();
app.UseStaticFiles();

app.MapOpenApi();

app.MapGet("/health", () => Results.Ok(new { status = "Healthy" }))
    .WithName("HealthCheck");

app.MapControllers();

app.Run();

public partial class Program;
