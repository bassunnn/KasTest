using ThreatGuard.Domain.Interfaces;
using ThreatGuard.Domain.Models;

namespace ThreatGuard.Domain.Services;

public sealed class ScanService
{
    private readonly IndicatorValidator _validator;
    private readonly ThreatScoringEngine _scoringEngine;
    private readonly IReputationClient _reputationClient;
    private readonly IScanRepository _repository;
    private readonly TimeProvider _timeProvider;

    public ScanService(
        IndicatorValidator validator,
        ThreatScoringEngine scoringEngine,
        IReputationClient reputationClient,
        IScanRepository repository,
        TimeProvider? timeProvider = null)
    {
        _validator = validator ?? throw new ArgumentNullException(nameof(validator));
        _scoringEngine = scoringEngine ?? throw new ArgumentNullException(nameof(scoringEngine));
        _reputationClient = reputationClient ?? throw new ArgumentNullException(nameof(reputationClient));
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        _timeProvider = timeProvider ?? TimeProvider.System;
    }

    public async Task<ScanRecord> ScanAsync(
        IndicatorType type,
        string? rawValue,
        CancellationToken ct = default)
    {
        var normalizedValue = _validator.ValidateAndNormalize(type, rawValue);
        var reputation = await _reputationClient.CheckAsync(type, normalizedValue, ct);
        var (riskScore, verdict) = _scoringEngine.Evaluate(reputation);

        var record = new ScanRecord
        {
            Id = Guid.NewGuid(),
            IndicatorType = type,
            IndicatorValue = normalizedValue,
            RiskScore = riskScore,
            Verdict = verdict,
            ScannedAtUtc = _timeProvider.GetUtcNow()
        };

        await _repository.AddAsync(record, ct);
        return record;
    }

    public Task<ScanRecord?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        _repository.GetByIdAsync(id, ct);

    public Task<IReadOnlyList<ScanRecord>> GetAllAsync(
        ThreatVerdict? verdict = null,
        CancellationToken ct = default) =>
        _repository.GetAllAsync(verdict, ct);
}