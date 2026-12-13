namespace ThreatGuard.Domain.Models;

public sealed record ScanRecord
{
    public Guid Id { get; init; }
    public IndicatorType IndicatorType { get; init; }
    public required string IndicatorValue { get; init; }
    public int RiskScore { get; init; }
    public ThreatVerdict Verdict { get; init; }
    public DateTimeOffset ScannedAtUtc { get; init; }
}