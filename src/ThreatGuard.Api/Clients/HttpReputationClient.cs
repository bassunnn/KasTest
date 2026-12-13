using System.Net.Http.Json;
using System.Text.Json;
using ThreatGuard.Domain.Exceptions;
using ThreatGuard.Domain.Interfaces;
using ThreatGuard.Domain.Models;

namespace ThreatGuard.Api.Clients;

public sealed class HttpReputationClient : IReputationClient
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    private readonly HttpClient _httpClient;

    public HttpReputationClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<ReputationResult> CheckAsync(
        IndicatorType indicatorType,
        string normalizedValue,
        CancellationToken ct = default)
    {
        var requestUri = $"/api/reputation?type={Uri.EscapeDataString(indicatorType.ToString())}&value={Uri.EscapeDataString(normalizedValue)}";

        try
        {
            using var response = await _httpClient.GetAsync(requestUri, ct);

            if (!response.IsSuccessStatusCode)
            {
                throw new ReputationServiceException(
                    $"Upstream reputation service returned HTTP {(int)response.StatusCode}.",
                    isTimeout: false);
            }

            var result = await response.Content.ReadFromJsonAsync<ReputationResult>(JsonOptions, ct);
            if (result is null)
            {
                throw new ReputationServiceException(
                    "Upstream reputation service returned an empty payload.",
                    isTimeout: false);
            }

            return result;
        }
        catch (OperationCanceledException ex) when (!ct.IsCancellationRequested)
        {
            throw new ReputationServiceException(
                "Upstream reputation service timed out.",
                isTimeout: true,
                innerException: ex);
        }
        catch (HttpRequestException ex)
        {
            throw new ReputationServiceException(
                "Failed to connect to upstream reputation service.",
                isTimeout: false,
                innerException: ex);
        }
        catch (JsonException ex)
        {
            throw new ReputationServiceException(
                "Upstream reputation service returned malformed JSON.",
                isTimeout: false,
                innerException: ex);
        }
    }
}
