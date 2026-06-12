namespace ERPZohoIntegrationHub.Configuration;

public class SyncSettings
{
    public const string SectionName = "Sync";

    public int IntervalMinutes { get; set; } = 5;
    public int MaxRetryCount { get; set; } = 3;
    public bool EnableCustomerSync { get; set; } = true;
    public bool EnableProductSync { get; set; } = true;
    public bool EnableInvoiceSync { get; set; } = true;
}
