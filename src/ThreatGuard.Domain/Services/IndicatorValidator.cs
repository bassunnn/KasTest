using System.Net;
using System.Net.Sockets;
using ThreatGuard.Domain.Exceptions;
using ThreatGuard.Domain.Models;

namespace ThreatGuard.Domain.Services;

public sealed class IndicatorValidator
{
    public string ValidateAndNormalize(IndicatorType type, string? rawValue)
    {
        if (string.IsNullOrWhiteSpace(rawValue))
        {
            throw new InvalidIndicatorException(type, rawValue, "Indicator value cannot be null or whitespace.");
        }

        var trimmed = rawValue.Trim();

        return type switch
        {
            IndicatorType.Url => ValidateUrl(trimmed, rawValue),
            IndicatorType.IpAddress => ValidateIpAddress(trimmed, rawValue),
            IndicatorType.Sha256 => ValidateSha256(trimmed, rawValue),
            _ => throw new InvalidIndicatorException(type, rawValue, $"Unsupported indicator type: {type}.")
        };
    }

    private static string ValidateUrl(string value, string rawValue)
    {
        if (!Uri.TryCreate(value, UriKind.Absolute, out var uri)
            || (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps)
            || string.IsNullOrWhiteSpace(uri.Host))
        {
            throw new InvalidIndicatorException(IndicatorType.Url, rawValue, "Indicator must be a valid HTTP or HTTPS URL.");
        }

        return uri.AbsoluteUri;
    }

    private static string ValidateIpAddress(string value, string rawValue)
    {
        if (!IPAddress.TryParse(value, out var ip))
        {
            throw new InvalidIndicatorException(IndicatorType.IpAddress, rawValue, "Indicator must be a valid IPv4 or IPv6 address.");
        }

        if (ip.AddressFamily == AddressFamily.InterNetwork && value.Count(c => c == '.') != 3)
        {
            throw new InvalidIndicatorException(IndicatorType.IpAddress, rawValue, "IPv4 address must be in dotted-quad format.");
        }

        return ip.ToString();
    }

    private static string ValidateSha256(string value, string rawValue)
    {
        if (value.Length != 64 || !value.All(char.IsAsciiHexDigit))
        {
            throw new InvalidIndicatorException(IndicatorType.Sha256, rawValue, "SHA-256 hash must contain exactly 64 hexadecimal characters.");
        }

        return value.ToLowerInvariant();
    }
}