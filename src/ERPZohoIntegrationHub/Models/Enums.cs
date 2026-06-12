namespace ERPZohoIntegrationHub.Models;

public enum SyncStatus
{
    Pending = 0,
    InProgress = 1,
    Completed = 2,
    Failed = 3
}

public enum SyncEntityType
{
    CustomerAccount = 1,
    CustomerContact = 2,
    Product = 3,
    Invoice = 4
}

public enum AuditLogStatus
{
    Success = 1,
    Failure = 2
}
