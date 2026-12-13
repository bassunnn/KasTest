using ThreatGuard.Domain.Models;

namespace ThreatGuard.Domain.Services;

public sealed class ThreatScoringEngine
{
    public (int RiskScore, ThreatVerdict Verdict) Evaluate(ReputationResult reputation)
    {
        ArgumentNullException.ThrowIfNull(reputation);
        ArgumentOutOfRangeException.ThrowIfNegative(reputation.PositiveDetections);
        ArgumentOutOfRangeException.ThrowIfNegative(reputation.TotalEngines);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(reputation.PositiveDetections, reputation.TotalEngines);

        if (reputation.IsAllowlisted)
        {
            return (0, ThreatVerdict.Clean);
        }

        var baseScore = reputation.TotalEngines == 0
            ? 0
            : (int)Math.Round(
                reputation.PositiveDetections * 100.0 / reputation.TotalEngines,
                MidpointRounding.AwayFromZero);

        var bonus = reputation.IsKnownMalicious ? 30 : 0;
        var riskScore = Math.Clamp(baseScore + bonus, 0, 100);

        var verdict = riskScore switch
        {
            <= 29 => ThreatVerdict.Clean,
            <= 69 => ThreatVerdict.Suspicious,
            _ => ThreatVerdict.Malicious
        };

        return (riskScore, verdict);
    }
}