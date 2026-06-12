namespace ERPZohoIntegrationHub.Models;

public class ErpProduct
{
    public Guid Id { get; set; }
    public string ProductCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal UnitPrice { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public string? ZohoProductId { get; set; }

    public ICollection<ErpInvoiceLine> InvoiceLines { get; set; } = new List<ErpInvoiceLine>();
}
