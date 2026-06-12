using ERPZohoIntegrationHub.Models;

namespace ERPZohoIntegrationHub.Repositories;

public interface IProductRepository
{
    Task<ErpProduct?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ErpProduct>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ErpProduct>> GetPendingZohoSyncAsync(CancellationToken cancellationToken = default);
    Task AddAsync(ErpProduct product, CancellationToken cancellationToken = default);
    Task UpdateAsync(ErpProduct product, CancellationToken cancellationToken = default);
}
