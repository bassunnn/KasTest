using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using ThreatGuard.Domain.Exceptions;

namespace ThreatGuard.Api.Middleware;

public sealed class GlobalExceptionHandler : IExceptionHandler
{
    private readonly IProblemDetailsService _problemDetailsService;
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(
        IProblemDetailsService problemDetailsService,
        ILogger<GlobalExceptionHandler> logger)
    {
        _problemDetailsService = problemDetailsService;
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        ProblemDetails problemDetails;

        switch (exception)
        {
            case InvalidIndicatorException invalidEx:
                _logger.LogWarning(
                    "Validation failed for indicator type {IndicatorType}: {Message}",
                    invalidEx.IndicatorType,
                    invalidEx.Message);

                problemDetails = new ProblemDetails
                {
                    Status = StatusCodes.Status400BadRequest,
                    Title = "Invalid indicator",
                    Detail = invalidEx.Message,
                    Type = "https://threatguard.local/errors/invalid-indicator",
                    Instance = httpContext.Request.Path
                };
                problemDetails.Extensions["indicatorType"] = invalidEx.IndicatorType.ToString();
                problemDetails.Extensions["rawValue"] = invalidEx.RawValue;
                break;

            case ReputationServiceException repEx:
                _logger.LogWarning(repEx, "Upstream reputation provider failed (IsTimeout={IsTimeout})", repEx.IsTimeout);

                problemDetails = new ProblemDetails
                {
                    Status = repEx.IsTimeout
                        ? StatusCodes.Status504GatewayTimeout
                        : StatusCodes.Status502BadGateway,
                    Title = repEx.IsTimeout
                        ? "Reputation service timeout"
                        : "Reputation service unavailable",
                    Detail = repEx.Message,
                    Type = repEx.IsTimeout
                        ? "https://threatguard.local/errors/upstream-timeout"
                        : "https://threatguard.local/errors/upstream-unavailable",
                    Instance = httpContext.Request.Path
                };
                break;

            default:
                _logger.LogError(exception, "Unhandled exception while processing request");

                problemDetails = new ProblemDetails
                {
                    Status = StatusCodes.Status500InternalServerError,
                    Title = "Internal server error",
                    Detail = "An unexpected error occurred.",
                    Type = "https://threatguard.local/errors/internal-server-error",
                    Instance = httpContext.Request.Path
                };
                break;
        }

        httpContext.Response.StatusCode = problemDetails.Status ?? StatusCodes.Status500InternalServerError;

        await _problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = problemDetails,
            Exception = exception
        });

        return true;
    }
}
