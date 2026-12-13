using ThreatGuard.Domain.Services;
using ThreatGuard.Domain.Models;
using Shouldly;
using ThreatGuard.Domain.Exceptions;

namespace ThreatGuard.UnitTests.Services;

public class IndicatorValidatorTests
{
    private readonly IndicatorValidator _sut = new();

    [Theory]
    [InlineData("https://example.com", "https://example.com/")]
    [InlineData("HTTP://Example.Com/Path?a=1", "http://example.com/Path?a=1")]
    public void ValidateAndNormalize_ValidUrl_ReturnsNormalixedAbsoluteUrl(string rawUrl, string expected)
    {
        //Act
        var result = _sut.ValidateAndNormalize(IndicatorType.Url, rawUrl);

        //Assert
        result.ShouldBe(expected);
    }

    [Theory]
    [InlineData(" ")]
    [InlineData("///dddd")]
    public void ValidateAndNormalize_InvalidUrl_ThrowsInvalidIndicatorException(string? rawUrl)
    {
        var ex = Should.Throw<InvalidIndicatorException>(
            () => _sut.ValidateAndNormalize(IndicatorType.Url, rawUrl));
        
        ex.IndicatorType.ShouldBe(IndicatorType.Url);
        ex.RawValue.ShouldBe(rawUrl);
    }

    [Theory]
    [InlineData("192.168.1.1", "192.168.1.1")]
    [InlineData("::1", "::1")]
    public void ValidateAndNormalize_ValidAddress_ReturnsNormalixedAbsoluteAddress(string excepted, string? rawAddress)
    {
        var result = _sut.ValidateAndNormalize(IndicatorType.IpAddress, rawAddress);

        result.ShouldBe(excepted);
    }
}