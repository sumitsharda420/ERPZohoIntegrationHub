using ERPZohoIntegrationHub.DTOs;
using ERPZohoIntegrationHub.Services;
using Microsoft.AspNetCore.Mvc;

namespace ERPZohoIntegrationHub.Controllers;

/// <summary>
/// Sync dashboard and audit log endpoints.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class SyncController : ControllerBase
{
    private readonly ISyncService _syncService;
    private readonly IAuditLogService _auditLogService;

    public SyncController(ISyncService syncService, IAuditLogService auditLogService)
    {
        _syncService = syncService;
        _auditLogService = auditLogService;
    }

    /// <summary>Returns sync dashboard metrics.</summary>
    [HttpGet("dashboard")]
    [ProducesResponseType(typeof(SyncDashboardDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<SyncDashboardDto>> GetDashboard(CancellationToken cancellationToken)
    {
        var dashboard = await _syncService.GetDashboardAsync(cancellationToken);
        return Ok(dashboard);
    }

    /// <summary>Triggers an immediate scheduled sync cycle.</summary>
    [HttpPost("run")]
    [ProducesResponseType(StatusCodes.Status202Accepted)]
    public async Task<IActionResult> RunSync(CancellationToken cancellationToken)
    {
        await _syncService.RunScheduledSyncAsync(cancellationToken);
        return Accepted(new { message = "Sync cycle completed." });
    }

    /// <summary>Returns recent audit log entries.</summary>
    [HttpGet("audit-logs")]
    [ProducesResponseType(typeof(IReadOnlyList<AuditLogDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<AuditLogDto>>> GetAuditLogs(
        [FromQuery] int count = 50,
        CancellationToken cancellationToken = default)
    {
        var logs = await _auditLogService.GetRecentAsync(count, cancellationToken);
        return Ok(logs);
    }
}
