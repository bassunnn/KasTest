using ThreatGuard.Domain.Models;

namespace ThreatGuard.Domain.Interfaces;

public interface IReputationClient
{
    Task<ReputationResult> CheckAsync(
        IndicatorType indicatorType,
        string normalizedValue,
        CancellationToken ct = default);
}