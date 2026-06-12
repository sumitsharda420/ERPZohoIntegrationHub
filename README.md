# ERP Zoho Integration Hub

Enterprise integration platform built with **ASP.NET Core 8** that synchronizes ERP master data (customers, products, invoices) with **Zoho CRM API v7**.

## Features

- **ERP Customer Module** — Create, update, get, and list customers
- **Zoho CRM Integration** — Sync customers to Zoho Accounts and Contacts; store Zoho IDs
- **Product Sync** — ERP products to Zoho Products with scheduled background sync
- **Invoice Sync** — ERP invoices to Zoho Invoices with per-record sync status
- **Sync Dashboard API** — Total synced, failed, pending counts and last sync time
- **Background Sync Service** — Runs every 5 minutes (configurable)
- **Audit Logs** — Request, response, success, and failure tracking
- **Swagger UI** — Interactive API documentation
- **Seed Data** — Sample ERP customers, products, and invoices on first run

## Technology Stack

| Component | Technology |
|-----------|------------|
| Runtime | ASP.NET Core 8 |
| Database | SQL Server LocalDB |
| ORM | Entity Framework Core 8 |
| CRM API | Zoho CRM v7 |
| Logging | Serilog (Console + File) |
| API Docs | Swashbuckle (Swagger) |

## Project Structure

```
ERPZohoIntegrationHub/
├── ERPZohoIntegrationHub.sln
├── database/
│   ├── 01_CreateDatabase.sql
│   └── 02_SchemaReference.sql
├── README.md
└── src/
    └── ERPZohoIntegrationHub/
        ├── BackgroundJobs/     # Scheduled sync service
        ├── Configuration/    # Zoho and sync settings
        ├── Controllers/      # REST API endpoints
        ├── Data/             # DbContext, migrations, seed data
        ├── DTOs/             # Request/response models
        ├── Models/           # Domain entities
        ├── Repositories/     # Data access layer
        └── Services/         # Business logic and Zoho client
```

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- SQL Server LocalDB (included with Visual Studio) or SQL Server Express
- (Optional) Zoho CRM OAuth credentials for live API calls

## Quick Start

```bash
cd D:\MyProj\ERPZohoIntegrationHub

# Restore and build
dotnet restore
dotnet build

# Run the API
dotnet run --project src\ERPZohoIntegrationHub --launch-profile http
```

Open Swagger UI: [http://localhost:5080](http://localhost:5080)

On first startup the application will:

1. Apply EF Core migrations to LocalDB
2. Seed sample ERP data (3 customers, 3 products, 2 invoices)

## Configuration

Edit `src/ERPZohoIntegrationHub/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=ERPZohoIntegrationHub;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
  },
  "Zoho": {
    "UseMockApi": true,
    "ClientId": "your-client-id",
    "ClientSecret": "your-client-secret",
    "RefreshToken": "your-refresh-token"
  },
  "Sync": {
    "IntervalMinutes": 5
  }
}
```

Set `Zoho:UseMockApi` to `false` and provide OAuth credentials to call the live Zoho CRM API.

## API Endpoints

### Customers
| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | `/api/customers` | Create customer |
| PUT | `/api/customers/{id}` | Update customer |
| GET | `/api/customers/{id}` | Get customer |
| GET | `/api/customers` | List customers |

### Products
| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | `/api/products` | Create product |
| PUT | `/api/products/{id}` | Update product |
| GET | `/api/products/{id}` | Get product |
| GET | `/api/products` | List products |

### Invoices
| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | `/api/invoices` | Create invoice |
| GET | `/api/invoices/{id}` | Get invoice |
| GET | `/api/invoices` | List invoices |

### Zoho Sync (Manual)
| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | `/api/zoho/customers/{id}/sync` | Sync customer to Zoho |
| POST | `/api/zoho/products/{id}/sync` | Sync product to Zoho |
| POST | `/api/zoho/invoices/{id}/sync` | Sync invoice to Zoho |

### Sync Dashboard
| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/sync/dashboard` | Dashboard metrics |
| POST | `/api/sync/run` | Trigger sync cycle |
| GET | `/api/sync/audit-logs` | Recent audit logs |

## Database

Apply migrations manually if needed:

```bash
dotnet ef database update --project src\ERPZohoIntegrationHub
```

Or run `database/01_CreateDatabase.sql` in SQL Server Management Studio, then start the app to apply migrations.

## Logging

Serilog writes to:

- Console (structured output)
- `logs/erp-zoho-hub-YYYYMMDD.log` (rolling daily files)

## Development Notes

- Mock Zoho mode is enabled by default for local development without credentials.
- The background sync service processes pending customers, products, and invoices every 5 minutes.
- All Zoho API calls are audited with request/response payloads.

## License

Internal enterprise use.
