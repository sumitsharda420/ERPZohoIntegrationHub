using ERPZohoIntegrationHub.Configuration;
using ERPZohoIntegrationHub.DTOs;
using ERPZohoIntegrationHub.Models;
using ERPZohoIntegrationHub.Repositories;
using Microsoft.Extensions.Options;

namespace ERPZohoIntegrationHub.Services;

public class SyncService : ISyncService
{
    private readonly ICustomerRepository _customerRepository;
    private readonly IProductRepository _productRepository;
    private readonly IInvoiceRepository _invoiceRepository;
    private readonly ISyncRecordRepository _syncRecordRepository;
    private readonly IZohoCrmService _zohoCrmService;
    private readonly IAuditLogService _auditLogService;
    private readonly SyncSettings _syncSettings;
    private readonly ILogger<SyncService> _logger;

    public SyncService(
        ICustomerRepository customerRepository,
        IProductRepository productRepository,
        IInvoiceRepository invoiceRepository,
        ISyncRecordRepository syncRecordRepository,
        IZohoCrmService zohoCrmService,
        IAuditLogService auditLogService,
        IOptions<SyncSettings> syncSettings,
        ILogger<SyncService> logger)
    {
        _customerRepository = customerRepository;
        _productRepository = productRepository;
        _invoiceRepository = invoiceRepository;
        _syncRecordRepository = syncRecordRepository;
        _zohoCrmService = zohoCrmService;
        _auditLogService = auditLogService;
        _syncSettings = syncSettings.Value;
        _logger = logger;
    }

    public async Task<SyncResultDto> SyncCustomerToZohoAsync(Guid customerId, CancellationToken cancellationToken = default)
    {
        var customer = await _customerRepository.GetByIdAsync(customerId, cancellationToken);
        if (customer is null)
        {
            return new SyncResultDto { Success = false, Message = "Customer not found." };
        }

        try
        {
            if (string.IsNullOrEmpty(customer.ZohoAccountId))
            {
                customer.ZohoAccountId = await _zohoCrmService.UpsertAccountAsync(customer, cancellationToken);
                await UpsertSyncRecordAsync(SyncEntityType.CustomerAccount, customer.Id, customer.ZohoAccountId, SyncStatus.Completed, cancellationToken);
            }

            if (string.IsNullOrEmpty(customer.ZohoContactId))
            {
                customer.ZohoContactId = await _zohoCrmService.UpsertContactAsync(customer, customer.ZohoAccountId!, cancellationToken);
                await UpsertSyncRecordAsync(SyncEntityType.CustomerContact, customer.Id, customer.ZohoContactId, SyncStatus.Completed, cancellationToken);
            }

            await _customerRepository.UpdateAsync(customer, cancellationToken);

            return new SyncResultDto
            {
                Success = true,
                ZohoEntityId = customer.ZohoContactId,
                Message = "Customer synced to Zoho Account and Contact."
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to sync customer {CustomerId}", customerId);
            await UpsertSyncRecordAsync(SyncEntityType.CustomerAccount, customer.Id, null, SyncStatus.Failed, cancellationToken, ex.Message);
            return new SyncResultDto { Success = false, Message = ex.Message };
        }
    }

    public async Task<SyncResultDto> SyncProductToZohoAsync(Guid productId, CancellationToken cancellationToken = default)
    {
        var product = await _productRepository.GetByIdAsync(productId, cancellationToken);
        if (product is null)
        {
            return new SyncResultDto { Success = false, Message = "Product not found." };
        }

        try
        {
            product.ZohoProductId = await _zohoCrmService.UpsertProductAsync(product, cancellationToken);
            await _productRepository.UpdateAsync(product, cancellationToken);
            await UpsertSyncRecordAsync(SyncEntityType.Product, product.Id, product.ZohoProductId, SyncStatus.Completed, cancellationToken);

            return new SyncResultDto
            {
                Success = true,
                ZohoEntityId = product.ZohoProductId,
                Message = "Product synced to Zoho."
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to sync product {ProductId}", productId);
            await UpsertSyncRecordAsync(SyncEntityType.Product, product.Id, null, SyncStatus.Failed, cancellationToken, ex.Message);
            return new SyncResultDto { Success = false, Message = ex.Message };
        }
    }

    public async Task<SyncResultDto> SyncInvoiceToZohoAsync(Guid invoiceId, CancellationToken cancellationToken = default)
    {
        var invoice = await _invoiceRepository.GetByIdAsync(invoiceId, cancellationToken);
        if (invoice is null)
        {
            return new SyncResultDto { Success = false, Message = "Invoice not found." };
        }

        try
        {
            invoice.SyncStatus = SyncStatus.InProgress;
            await _invoiceRepository.UpdateAsync(invoice, cancellationToken);

            invoice.ZohoInvoiceId = await _zohoCrmService.UpsertInvoiceAsync(invoice, cancellationToken);
            invoice.SyncStatus = SyncStatus.Completed;
            invoice.LastSyncError = null;
            invoice.LastSyncedAt = DateTime.UtcNow;

            await _invoiceRepository.UpdateAsync(invoice, cancellationToken);
            await UpsertSyncRecordAsync(SyncEntityType.Invoice, invoice.Id, invoice.ZohoInvoiceId, SyncStatus.Completed, cancellationToken);

            return new SyncResultDto
            {
                Success = true,
                ZohoEntityId = invoice.ZohoInvoiceId,
                Message = "Invoice synced to Zoho."
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to sync invoice {InvoiceId}", invoiceId);
            invoice.SyncStatus = SyncStatus.Failed;
            invoice.LastSyncError = ex.Message;
            invoice.LastSyncedAt = DateTime.UtcNow;
            await _invoiceRepository.UpdateAsync(invoice, cancellationToken);
            await UpsertSyncRecordAsync(SyncEntityType.Invoice, invoice.Id, null, SyncStatus.Failed, cancellationToken, ex.Message);

            return new SyncResultDto { Success = false, Message = ex.Message };
        }
    }

    public async Task RunScheduledSyncAsync(CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Starting scheduled ERP to Zoho sync cycle.");

        if (_syncSettings.EnableCustomerSync)
        {
            var customers = await _customerRepository.GetPendingZohoSyncAsync(cancellationToken);
            foreach (var customer in customers)
            {
                await SyncCustomerToZohoAsync(customer.Id, cancellationToken);
            }
        }

        if (_syncSettings.EnableProductSync)
        {
            var products = await _productRepository.GetPendingZohoSyncAsync(cancellationToken);
            foreach (var product in products)
            {
                await SyncProductToZohoAsync(product.Id, cancellationToken);
            }
        }

        if (_syncSettings.EnableInvoiceSync)
        {
            var invoices = await _invoiceRepository.GetPendingSyncAsync(cancellationToken);
            foreach (var invoice in invoices)
            {
                if (invoice.SyncStatus != SyncStatus.Completed)
                {
                    await SyncInvoiceToZohoAsync(invoice.Id, cancellationToken);
                }
            }
        }

        await _auditLogService.LogAsync(
            "Sync.Scheduled.Run",
            "Sync",
            null,
            null,
            "Scheduled sync cycle completed.",
            AuditLogStatus.Success,
            cancellationToken: cancellationToken);

        _logger.LogInformation("Scheduled ERP to Zoho sync cycle completed.");
    }

    public async Task<SyncDashboardDto> GetDashboardAsync(CancellationToken cancellationToken = default)
    {
        var failures = await _syncRecordRepository.GetRecentFailuresAsync(10, cancellationToken);

        return new SyncDashboardDto
        {
            TotalSyncedRecords = await _syncRecordRepository.CountByStatusAsync(SyncStatus.Completed, cancellationToken),
            FailedSyncs = await _syncRecordRepository.CountByStatusAsync(SyncStatus.Failed, cancellationToken),
            PendingSyncs = await _syncRecordRepository.CountByStatusAsync(SyncStatus.Pending, cancellationToken),
            LastSyncTime = await _syncRecordRepository.GetLastSyncTimeAsync(cancellationToken),
            RecentFailures = failures.Select(f => new SyncRecordSummaryDto
            {
                Id = f.Id,
                EntityType = f.EntityType,
                ErpEntityId = f.ErpEntityId,
                Status = f.Status,
                ErrorMessage = f.ErrorMessage,
                LastAttemptAt = f.LastAttemptAt
            }).ToList()
        };
    }

    private async Task UpsertSyncRecordAsync(
        SyncEntityType entityType,
        Guid erpEntityId,
        string? zohoEntityId,
        SyncStatus status,
        CancellationToken cancellationToken,
        string? errorMessage = null)
    {
        var existing = await _syncRecordRepository.GetByEntityAsync(entityType, erpEntityId, cancellationToken);
        var record = new SyncRecord
        {
            Id = existing?.Id ?? Guid.NewGuid(),
            EntityType = entityType,
            ErpEntityId = erpEntityId,
            ZohoEntityId = zohoEntityId,
            Status = status,
            ErrorMessage = errorMessage,
            RetryCount = (existing?.RetryCount ?? 0) + (status == SyncStatus.Failed ? 1 : 0),
            LastAttemptAt = DateTime.UtcNow,
            CompletedAt = status == SyncStatus.Completed ? DateTime.UtcNow : null,
            CreatedAt = existing?.CreatedAt ?? DateTime.UtcNow
        };

        await _syncRecordRepository.UpsertAsync(record, cancellationToken);
    }
}
