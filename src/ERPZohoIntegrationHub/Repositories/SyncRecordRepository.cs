using ERPZohoIntegrationHub.Data;
using ERPZohoIntegrationHub.Models;
using Microsoft.EntityFrameworkCore;

namespace ERPZohoIntegrationHub.Repositories;

public class SyncRecordRepository : ISyncRecordRepository
{
    private readonly ApplicationDbContext _context;

    public SyncRecordRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<SyncRecord?> GetByEntityAsync(SyncEntityType entityType, Guid erpEntityId, CancellationToken cancellationToken = default)
    {
        return await _context.SyncRecords
            .FirstOrDefaultAsync(r => r.EntityType == entityType && r.ErpEntityId == erpEntityId, cancellationToken);
    }

    public async Task<IReadOnlyList<SyncRecord>> GetRecentFailuresAsync(int count, CancellationToken cancellationToken = default)
    {
        return await _context.SyncRecords
            .AsNoTracking()
            .Where(r => r.Status == SyncStatus.Failed)
            .OrderByDescending(r => r.LastAttemptAt)
            .Take(count)
            .ToListAsync(cancellationToken);
    }

    public async Task<int> CountByStatusAsync(SyncStatus status, CancellationToken cancellationToken = default)
    {
        return await _context.SyncRecords.CountAsync(r => r.Status == status, cancellationToken);
    }

    public async Task<DateTime?> GetLastSyncTimeAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SyncRecords
            .Where(r => r.Status == SyncStatus.Completed && r.CompletedAt != null)
            .OrderByDescending(r => r.CompletedAt)
            .Select(r => r.CompletedAt)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task UpsertAsync(SyncRecord record, CancellationToken cancellationToken = default)
    {
        var existing = await _context.SyncRecords
            .FirstOrDefaultAsync(r => r.EntityType == record.EntityType && r.ErpEntityId == record.ErpEntityId, cancellationToken);

        if (existing is null)
        {
            await _context.SyncRecords.AddAsync(record, cancellationToken);
        }
        else
        {
            existing.ZohoEntityId = record.ZohoEntityId;
            existing.Status = record.Status;
            existing.ErrorMessage = record.ErrorMessage;
            existing.RetryCount = record.RetryCount;
            existing.LastAttemptAt = record.LastAttemptAt;
            existing.CompletedAt = record.CompletedAt;
            _context.SyncRecords.Update(existing);
        }

        await _context.SaveChangesAsync(cancellationToken);
    }
}
