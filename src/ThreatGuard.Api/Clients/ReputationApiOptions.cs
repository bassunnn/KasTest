namespace ThreatGuard.Api.Clients;

public sealed class ReputationApiOptions
{
    public const string SectionName = "ReputationApi";

    public string BaseUrl { get; set; } = "http://localhost:9090";

    public double TimeoutSeconds { get; set; } = 5.0;
}
