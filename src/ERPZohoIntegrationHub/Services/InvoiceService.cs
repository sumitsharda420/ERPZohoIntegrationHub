using ERPZohoIntegrationHub.DTOs;
using ERPZohoIntegrationHub.Models;
using ERPZohoIntegrationHub.Repositories;

namespace ERPZohoIntegrationHub.Services;

public class InvoiceService : IInvoiceService
{
    private readonly IInvoiceRepository _invoiceRepository;
    private readonly ICustomerRepository _customerRepository;
    private readonly IProductRepository _productRepository;
    private readonly IAuditLogService _auditLogService;

    public InvoiceService(
        IInvoiceRepository invoiceRepository,
        ICustomerRepository customerRepository,
        IProductRepository productRepository,
        IAuditLogService auditLogService)
    {
        _invoiceRepository = invoiceRepository;
        _customerRepository = customerRepository;
        _productRepository = productRepository;
        _auditLogService = auditLogService;
    }

    public async Task<InvoiceDto> CreateAsync(CreateInvoiceDto dto, CancellationToken cancellationToken = default)
    {
        var customer = await _customerRepository.GetByIdAsync(dto.CustomerId, cancellationToken)
            ?? throw new InvalidOperationException($"Customer '{dto.CustomerId}' was not found.");

        var invoice = new ErpInvoice
        {
            Id = Guid.NewGuid(),
            InvoiceNumber = dto.InvoiceNumber,
            CustomerId = dto.CustomerId,
            InvoiceDate = dto.InvoiceDate,
            DueDate = dto.DueDate,
            TaxAmount = dto.TaxAmount,
            Status = "Posted",
            SyncStatus = SyncStatus.Pending,
            CreatedAt = DateTime.UtcNow
        };

        decimal subTotal = 0;
        foreach (var lineDto in dto.Lines)
        {
            var product = await _productRepository.GetByIdAsync(lineDto.ProductId, cancellationToken)
                ?? throw new InvalidOperationException($"Product '{lineDto.ProductId}' was not found.");

            var lineTotal = product.UnitPrice * lineDto.Quantity;
            subTotal += lineTotal;

            invoice.Lines.Add(new ErpInvoiceLine
            {
                Id = Guid.NewGuid(),
                InvoiceId = invoice.Id,
                ProductId = product.Id,
                Quantity = lineDto.Quantity,
                UnitPrice = product.UnitPrice,
                LineTotal = lineTotal
            });
        }

        invoice.SubTotal = subTotal;
        invoice.TotalAmount = subTotal + dto.TaxAmount;

        await _invoiceRepository.AddAsync(invoice, cancellationToken);
        await _auditLogService.LogAsync(
            "ERP.Invoice.Create",
            nameof(ErpInvoice),
            invoice.Id.ToString(),
            System.Text.Json.JsonSerializer.Serialize(dto),
            System.Text.Json.JsonSerializer.Serialize(new { invoice.Id, invoice.InvoiceNumber }),
            AuditLogStatus.Success,
            cancellationToken: cancellationToken);

        var created = await _invoiceRepository.GetByIdAsync(invoice.Id, cancellationToken)
            ?? throw new InvalidOperationException("Failed to load created invoice.");
        return MapToDto(created);
    }

    public async Task<InvoiceDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var invoice = await _invoiceRepository.GetByIdAsync(id, cancellationToken);
        return invoice is null ? null : MapToDto(invoice);
    }

    public async Task<IReadOnlyList<InvoiceDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var invoices = await _invoiceRepository.GetAllAsync(cancellationToken);
        return invoices.Select(MapToDto).ToList();
    }

    private static InvoiceDto MapToDto(ErpInvoice invoice) => new()
    {
        Id = invoice.Id,
        InvoiceNumber = invoice.InvoiceNumber,
        CustomerId = invoice.CustomerId,
        CustomerName = invoice.Customer.CompanyName,
        InvoiceDate = invoice.InvoiceDate,
        DueDate = invoice.DueDate,
        SubTotal = invoice.SubTotal,
        TaxAmount = invoice.TaxAmount,
        TotalAmount = invoice.TotalAmount,
        Status = invoice.Status,
        ZohoInvoiceId = invoice.ZohoInvoiceId,
        SyncStatus = invoice.SyncStatus,
        LastSyncError = invoice.LastSyncError,
        LastSyncedAt = invoice.LastSyncedAt,
        Lines = invoice.Lines.Select(l => new InvoiceLineDto
        {
            ProductId = l.ProductId,
            ProductCode = l.Product.ProductCode,
            ProductName = l.Product.Name,
            Quantity = l.Quantity,
            UnitPrice = l.UnitPrice,
            LineTotal = l.LineTotal
        }).ToList()
    };
}
