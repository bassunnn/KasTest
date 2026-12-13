using Microsoft.EntityFrameworkCore;
using ThreatGuard.Domain.Interfaces;
using ThreatGuard.Domain.Models;

namespace ThreatGuard.Api.Data;

public sealed class EfScanRepository : IScanRepository
{
    private readonly ThreatGuardDbContext _dbContext;

    public EfScanRepository(ThreatGuardDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AddAsync(ScanRecord record, CancellationToken ct = default)
    {
        _dbContext.Scans.Add(record);
        await _dbContext.SaveChangesAsync(ct);
    }

    public Task<ScanRecord?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        _dbContext.Scans
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, ct);

    public async Task<IReadOnlyList<ScanRecord>> GetAllAsync(
        ThreatVerdict? verdict = null,
        CancellationToken ct = default)
    {
        var query = _dbContext.Scans.AsNoTracking().AsQueryable();

        if (verdict.HasValue)
        {
            query = query.Where(x => x.Verdict == verdict.Value);
        }

        return await query
            .OrderByDescending(x => x.ScannedAtUtc)
            .ToListAsync(ct);
    }
}
