namespace ThreatGuard.Domain.Models;

public sealed record ReputationResult(
    int PositiveDetections,
    int TotalEngines,
    bool IsKnownMalicious = false,
    bool IsAllowlisted = false);