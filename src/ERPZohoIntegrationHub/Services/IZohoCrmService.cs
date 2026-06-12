using ERPZohoIntegrationHub.Models;

namespace ERPZohoIntegrationHub.Services;

public interface IZohoCrmService
{
    Task<string> UpsertAccountAsync(ErpCustomer customer, CancellationToken cancellationToken = default);
    Task<string> UpsertContactAsync(ErpCustomer customer, string zohoAccountId, CancellationToken cancellationToken = default);
    Task<string> UpsertProductAsync(ErpProduct product, CancellationToken cancellationToken = default);
    Task<string> UpsertInvoiceAsync(ErpInvoice invoice, CancellationToken cancellationToken = default);
}
