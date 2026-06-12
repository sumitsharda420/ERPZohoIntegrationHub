namespace ERPZohoIntegrationHub.Models;

public class SyncRecord
{
    public Guid Id { get; set; }
    public SyncEntityType EntityType { get; set; }
    public Guid ErpEntityId { get; set; }
    public string? ZohoEntityId { get; set; }
    public SyncStatus Status { get; set; } = SyncStatus.Pending;
    public string? ErrorMessage { get; set; }
    public int RetryCount { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? LastAttemptAt { get; set; }
    public DateTime? CompletedAt { get; set; }
}
