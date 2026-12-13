using ThreatGuard.Domain.Interfaces;
using ThreatGuard.Domain.Services;
using ThreatGuard.Domain.Models;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using Microsoft.Extensions.Time.Testing;
using Shouldly;
using ThreatGuard.Domain.Exceptions;

namespace ThreatGuard.UnitTests.Services;

public class ScanServicesTests
{
    private readonly IReputationClient _reputationClient = Substitute.For<IReputationClient>();
    private readonly IScanRepository _repository = Substitute.For<IScanRepository>();
    private readonly FakeTimeProvider _timeProvider = new FakeTimeProvider(new DateTimeOffset(2026, 12, 12, 12, 0, 0,
    TimeSpan.Zero));

    private readonly ScanService _sut;

    public ScanServicesTests()
    {
        _sut = new ScanService(
        new IndicatorValidator(),
        new ThreatScoringEngine(),
        _reputationClient,
        _repository,
        _timeProvider);
    }

    [Fact]
    public async Task ScanAsync_ValidUrl_ChecksReputationSavesRecordsAndReturnsResult()
    {
        //Arrange
        using var cts = new CancellationTokenSource();
        var ct = cts.Token;

        _reputationClient.CheckAsync(IndicatorType.Url, "https://evil.test/", ct).Returns(new ReputationResult(8, 10, IsKnownMalicious: true));

        var record = await _sut.ScanAsync(IndicatorType.Url, "  HTTPS://Evil.Test  ", ct);

        record.Id.ShouldNotBe(Guid.Empty);
        record.IndicatorValue.ShouldBe("https://evil.test/");
        record.RiskScore.ShouldBe(100);
        record.Verdict.ShouldBe(ThreatVerdict.Malicious);
        record.ScannedAtUtc.ShouldBe(_timeProvider.GetUtcNow());

        await _repository.Received(1).AddAsync(record, ct);
    }
    
    [Fact]
    public async Task ScanAsync_InvalidIndicator_ThrowsAndDoesNotCallDependencies()
    {
        var ex = await Should.ThrowAsync<InvalidIndicatorException>(
            () => _sut.ScanAsync(IndicatorType.Url, "not-a-url"));

        await _reputationClient.DidNotReceiveWithAnyArgs().CheckAsync(default, default!, default);
        await _repository.DidNotReceiveWithAnyArgs().AddAsync(default!, default);
    }

    [Fact]
    public async Task ScanAsync_ReputationClientFails_PropagatesExceptionAndDoesNotSave()
    {
        _reputationClient.CheckAsync(Arg.Any<IndicatorType>(), Arg.Any<string>())
              .ThrowsAsync(new ReputationServiceException("Upstream 500"));
        
        await Should.ThrowAsync<ReputationServiceException>(
            () => _sut.ScanAsync(IndicatorType.IpAddress, "185.220.101.1"));
        
        await _repository.DidNotReceiveWithAnyArgs().AddAsync(default!, default);
    }
    
}