-- ERP Zoho Integration Hub - Schema Reference
-- This script documents the expected schema created by EF Core migrations.

/*
Tables:
  - Customers          ERP customer master data with Zoho Account/Contact IDs
  - Products           ERP product catalog with Zoho Product ID
  - Invoices           ERP invoices with sync status tracking
  - InvoiceLines       Invoice line items
  - SyncRecords        Cross-entity sync status and retry tracking
  - AuditLogs          Request/response audit trail for integrations

Key indexes:
  - Customers.CustomerCode (unique)
  - Products.ProductCode (unique)
  - Invoices.InvoiceNumber (unique)
  - SyncRecords (EntityType, ErpEntityId)
*/

SELECT TABLE_NAME
FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_TYPE = 'BASE TABLE'
ORDER BY TABLE_NAME;
