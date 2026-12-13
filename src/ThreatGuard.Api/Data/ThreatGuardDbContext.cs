using System.Globalization;
using Microsoft.EntityFrameworkCore;
using ThreatGuard.Domain.Models;

namespace ThreatGuard.Api.Data;

public sealed class ThreatGuardDbContext : DbContext
{
    public ThreatGuardDbContext(DbContextOptions<ThreatGuardDbContext> options)
        : base(options)
    {
    }

    public DbSet<ScanRecord> Scans => Set<ScanRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ScanRecord>(entity =>
        {
            entity.ToTable("Scans");
            entity.HasKey(x => x.Id);

            entity.Property(x => x.IndicatorType)
                .HasConversion<string>()
                .HasMaxLength(32)
                .IsRequired();

            entity.Property(x => x.IndicatorValue)
                .HasMaxLength(2048)
                .IsRequired();

            entity.Property(x => x.RiskScore)
                .IsRequired();

            entity.Property(x => x.Verdict)
                .HasConversion<string>()
                .HasMaxLength(32)
                .IsRequired();

            // Fixed-width UTC ISO-8601 string enables native SQLite ORDER BY on DateTimeOffset.
            entity.Property(x => x.ScannedAtUtc)
                .HasConversion(
                    v => v.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ss.fffffffZ", CultureInfo.InvariantCulture),
                    v => DateTimeOffset.Parse(v, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal))
                .HasMaxLength(32)
                .IsRequired();
        });
    }
}
