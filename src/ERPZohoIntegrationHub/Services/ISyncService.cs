using ERPZohoIntegrationHub.DTOs;

namespace ERPZohoIntegrationHub.Services;

public interface ISyncService
{
    Task<SyncResultDto> SyncCustomerToZohoAsync(Guid customerId, CancellationToken cancellationToken = default);
    Task<SyncResultDto> SyncProductToZohoAsync(Guid productId, CancellationToken cancellationToken = default);
    Task<SyncResultDto> SyncInvoiceToZohoAsync(Guid invoiceId, CancellationToken cancellationToken = default);
    Task RunScheduledSyncAsync(CancellationToken cancellationToken = default);
    Task<SyncDashboardDto> GetDashboardAsync(CancellationToken cancellationToken = default);
}
