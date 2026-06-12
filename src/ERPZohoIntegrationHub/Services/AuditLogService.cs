using ERPZohoIntegrationHub.DTOs;
using ERPZohoIntegrationHub.Models;
using ERPZohoIntegrationHub.Repositories;

namespace ERPZohoIntegrationHub.Services;

public class AuditLogService : IAuditLogService
{
    private readonly IAuditLogRepository _auditLogRepository;

    public AuditLogService(IAuditLogRepository auditLogRepository)
    {
        _auditLogRepository = auditLogRepository;
    }

    public async Task LogAsync(
        string operation,
        string? entityType,
        string? entityId,
        string? requestPayload,
        string? responsePayload,
        AuditLogStatus status,
        string? errorMessage = null,
        string? correlationId = null,
        CancellationToken cancellationToken = default)
    {
        var auditLog = new AuditLog
        {
            Id = Guid.NewGuid(),
            Operation = operation,
            EntityType = entityType,
            EntityId = entityId,
            RequestPayload = Truncate(requestPayload, 8000),
            ResponsePayload = Truncate(responsePayload, 8000),
            Status = status,
            ErrorMessage = Truncate(errorMessage, 2000),
            CorrelationId = correlationId ?? Guid.NewGuid().ToString("N"),
            CreatedAt = DateTime.UtcNow
        };

        await _auditLogRepository.AddAsync(auditLog, cancellationToken);
    }

    public async Task<IReadOnlyList<AuditLogDto>> GetRecentAsync(int count = 50, CancellationToken cancellationToken = default)
    {
        var logs = await _auditLogRepository.GetRecentAsync(count, cancellationToken);
        return logs.Select(l => new AuditLogDto
        {
            Id = l.Id,
            Operation = l.Operation,
            EntityType = l.EntityType,
            EntityId = l.EntityId,
            Status = l.Status,
            ErrorMessage = l.ErrorMessage,
            CorrelationId = l.CorrelationId,
            CreatedAt = l.CreatedAt
        }).ToList();
    }

    private static string? Truncate(string? value, int maxLength)
    {
        if (string.IsNullOrEmpty(value) || value.Length <= maxLength)
        {
            return value;
        }

        return value[..maxLength];
    }
}
