using ThreatGuard.Domain.Models;

namespace ThreatGuard.Api.Contracts;

public sealed record CreateScanRequest(
    IndicatorType IndicatorType,
    string? Value);
