using Microsoft.AspNetCore.Mvc;
using ThreatGuard.Api.Contracts;
using ThreatGuard.Domain.Models;
using ThreatGuard.Domain.Services;

namespace ThreatGuard.Api.Controllers;

[ApiController]
[Route("api/scans")]
public sealed class ScansController : ControllerBase
{
    private readonly ScanService _scanService;

    public ScansController(ScanService scanService)
    {
        _scanService = scanService;
    }

    [HttpPost]
    [ProducesResponseType(typeof(ScanResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status502BadGateway)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status504GatewayTimeout)]
    public async Task<ActionResult<ScanResponse>> Create(
        [FromBody] CreateScanRequest request,
        CancellationToken ct)
    {
        var record = await _scanService.ScanAsync(request.IndicatorType, request.Value, ct);
        var response = ScanResponse.FromRecord(record);

        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<ScanResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ScanResponse>>> GetAll(
        [FromQuery] ThreatVerdict? verdict,
        CancellationToken ct)
    {
        var records = await _scanService.GetAllAsync(verdict, ct);
        var response = records.Select(ScanResponse.FromRecord).ToList();

        return Ok(response);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ScanResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ScanResponse>> GetById(Guid id, CancellationToken ct)
    {
        var record = await _scanService.GetByIdAsync(id, ct);
        if (record is null)
        {
            return Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "Scan not found",
                detail: $"Scan with id '{id}' was not found.",
                type: "https://threatguard.local/errors/scan-not-found");
        }

        return Ok(ScanResponse.FromRecord(record));
    }
}
