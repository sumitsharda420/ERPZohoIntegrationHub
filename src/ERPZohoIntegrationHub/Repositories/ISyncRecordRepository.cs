using ERPZohoIntegrationHub.Models;

namespace ERPZohoIntegrationHub.Repositories;

public interface ISyncRecordRepository
{
    Task<SyncRecord?> GetByEntityAsync(SyncEntityType entityType, Guid erpEntityId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<SyncRecord>> GetRecentFailuresAsync(int count, CancellationToken cancellationToken = default);
    Task<int> CountByStatusAsync(SyncStatus status, CancellationToken cancellationToken = default);
    Task<DateTime?> GetLastSyncTimeAsync(CancellationToken cancellationToken = default);
    Task UpsertAsync(SyncRecord record, CancellationToken cancellationToken = default);
}
