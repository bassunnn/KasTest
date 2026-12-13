using ThreatGuard.Domain.Models;

namespace ThreatGuard.Domain.Exceptions;

public sealed class InvalidIndicatorException : Exception
{
    public IndicatorType IndicatorType { get; }
    public string? RawValue { get; }

    public InvalidIndicatorException(
        IndicatorType indicatorType,
        string? rawValue,
        string message)
        : base(message)
    {
        IndicatorType = indicatorType;
        RawValue = rawValue;
    }
}