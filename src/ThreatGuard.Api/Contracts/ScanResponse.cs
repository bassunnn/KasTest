using ThreatGuard.Domain.Models;

namespace ThreatGuard.Api.Contracts;

public sealed record ScanResponse(
    Guid Id,
    IndicatorType IndicatorType,
    string IndicatorValue,
    int RiskScore,
    ThreatVerdict Verdict,
    DateTimeOffset ScannedAtUtc)
{
    public static ScanResponse FromRecord(ScanRecord record) => new(
        record.Id,
        record.IndicatorType,
        record.IndicatorValue,
        record.RiskScore,
        record.Verdict,
        record.ScannedAtUtc);
}
