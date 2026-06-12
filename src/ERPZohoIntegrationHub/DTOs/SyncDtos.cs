using ERPZohoIntegrationHub.Models;

namespace ERPZohoIntegrationHub.DTOs;

public class SyncDashboardDto
{
    public int TotalSyncedRecords { get; set; }
    public int FailedSyncs { get; set; }
    public int PendingSyncs { get; set; }
    public DateTime? LastSyncTime { get; set; }
    public IReadOnlyList<SyncRecordSummaryDto> RecentFailures { get; set; } = Array.Empty<SyncRecordSummaryDto>();
}

public class SyncRecordSummaryDto
{
    public Guid Id { get; set; }
    public SyncEntityType EntityType { get; set; }
    public Guid ErpEntityId { get; set; }
    public SyncStatus Status { get; set; }
    public string? ErrorMessage { get; set; }
    public DateTime? LastAttemptAt { get; set; }
}

public class SyncResultDto
{
    public bool Success { get; set; }
    public string? ZohoEntityId { get; set; }
    public string? Message { get; set; }
}

public class AuditLogDto
{
    public Guid Id { get; set; }
    public string Operation { get; set; } = string.Empty;
    public string? EntityType { get; set; }
    public string? EntityId { get; set; }
    public AuditLogStatus Status { get; set; }
    public string? ErrorMessage { get; set; }
    public string? CorrelationId { get; set; }
    public DateTime CreatedAt { get; set; }
}
