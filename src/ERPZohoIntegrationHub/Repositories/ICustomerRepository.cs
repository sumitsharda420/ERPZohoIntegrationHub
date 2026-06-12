using ERPZohoIntegrationHub.Models;

namespace ERPZohoIntegrationHub.Repositories;

public interface ICustomerRepository
{
    Task<ErpCustomer?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<ErpCustomer?> GetByCodeAsync(string customerCode, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ErpCustomer>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ErpCustomer>> GetPendingZohoSyncAsync(CancellationToken cancellationToken = default);
    Task AddAsync(ErpCustomer customer, CancellationToken cancellationToken = default);
    Task UpdateAsync(ErpCustomer customer, CancellationToken cancellationToken = default);
}
