using ThreatGuard.Domain.Models;

namespace ThreatGuard.Domain.Interfaces;

public interface IScanRepository
{
    Task AddAsync(ScanRecord record, CancellationToken ct = default);
    Task<ScanRecord?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<ScanRecord>> GetAllAsync(ThreatVerdict? verdict = null, CancellationToken ct = default);
}