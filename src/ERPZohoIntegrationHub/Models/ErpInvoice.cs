namespace ERPZohoIntegrationHub.Models;

public class ErpInvoice
{
    public Guid Id { get; set; }
    public string InvoiceNumber { get; set; } = string.Empty;
    public Guid CustomerId { get; set; }
    public DateTime InvoiceDate { get; set; }
    public DateTime? DueDate { get; set; }
    public decimal SubTotal { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = "Draft";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public string? ZohoInvoiceId { get; set; }
    public SyncStatus SyncStatus { get; set; } = SyncStatus.Pending;
    public string? LastSyncError { get; set; }
    public DateTime? LastSyncedAt { get; set; }

    public ErpCustomer Customer { get; set; } = null!;
    public ICollection<ErpInvoiceLine> Lines { get; set; } = new List<ErpInvoiceLine>();
}

public class ErpInvoiceLine
{
    public Guid Id { get; set; }
    public Guid InvoiceId { get; set; }
    public Guid ProductId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal LineTotal { get; set; }

    public ErpInvoice Invoice { get; set; } = null!;
    public ErpProduct Product { get; set; } = null!;
}
