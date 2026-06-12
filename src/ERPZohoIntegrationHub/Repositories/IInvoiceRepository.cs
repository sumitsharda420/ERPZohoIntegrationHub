using ERPZohoIntegrationHub.Models;

namespace ERPZohoIntegrationHub.Repositories;

public interface IInvoiceRepository
{
    Task<ErpInvoice?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ErpInvoice>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ErpInvoice>> GetPendingSyncAsync(CancellationToken cancellationToken = default);
    Task AddAsync(ErpInvoice invoice, CancellationToken cancellationToken = default);
    Task UpdateAsync(ErpInvoice invoice, CancellationToken cancellationToken = default);
}
