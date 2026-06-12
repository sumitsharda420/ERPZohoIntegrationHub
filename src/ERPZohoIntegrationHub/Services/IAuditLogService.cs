using ERPZohoIntegrationHub.DTOs;
using ERPZohoIntegrationHub.Models;

namespace ERPZohoIntegrationHub.Services;

public interface IAuditLogService
{
    Task LogAsync(
        string operation,
        string? entityType,
        string? entityId,
        string? requestPayload,
        string? responsePayload,
        AuditLogStatus status,
        string? errorMessage = null,
        string? correlationId = null,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<AuditLogDto>> GetRecentAsync(int count = 50, CancellationToken cancellationToken = default);
}
