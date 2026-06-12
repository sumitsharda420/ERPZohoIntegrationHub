using ERPZohoIntegrationHub.Models;
using Microsoft.EntityFrameworkCore;

namespace ERPZohoIntegrationHub.Data;

public static class DbInitializer
{
    public static async Task InitializeAsync(ApplicationDbContext context, ILogger logger)
    {
        await context.Database.MigrateAsync();

        if (await context.Customers.AnyAsync())
        {
            logger.LogInformation("Database already seeded. Skipping seed data.");
            return;
        }

        logger.LogInformation("Seeding sample ERP data...");

        var customers = new List<ErpCustomer>
        {
            new()
            {
                Id = Guid.Parse("11111111-1111-1111-1111-111111111101"),
                CustomerCode = "CUST-001",
                CompanyName = "Acme Corporation",
                ContactFirstName = "John",
                ContactLastName = "Doe",
                Email = "john.doe@acme.com",
                Phone = "+1-555-0101",
                AddressLine1 = "100 Main Street",
                City = "New York",
                State = "NY",
                PostalCode = "10001",
                Country = "USA"
            },
            new()
            {
                Id = Guid.Parse("11111111-1111-1111-1111-111111111102"),
                CustomerCode = "CUST-002",
                CompanyName = "Globex Industries",
                ContactFirstName = "Jane",
                ContactLastName = "Smith",
                Email = "jane.smith@globex.com",
                Phone = "+1-555-0102",
                AddressLine1 = "200 Industrial Blvd",
                City = "Chicago",
                State = "IL",
                PostalCode = "60601",
                Country = "USA"
            },
            new()
            {
                Id = Guid.Parse("11111111-1111-1111-1111-111111111103"),
                CustomerCode = "CUST-003",
                CompanyName = "Initech Solutions",
                ContactFirstName = "Peter",
                ContactLastName = "Gibbons",
                Email = "peter@initech.com",
                Phone = "+1-555-0103",
                AddressLine1 = "300 Tech Park",
                City = "Austin",
                State = "TX",
                PostalCode = "73301",
                Country = "USA"
            }
        };

        var products = new List<ErpProduct>
        {
            new()
            {
                Id = Guid.Parse("22222222-2222-2222-2222-222222222201"),
                ProductCode = "PROD-001",
                Name = "Enterprise License",
                Description = "Annual enterprise software license",
                UnitPrice = 9999.00m
            },
            new()
            {
                Id = Guid.Parse("22222222-2222-2222-2222-222222222202"),
                ProductCode = "PROD-002",
                Name = "Professional License",
                Description = "Annual professional software license",
                UnitPrice = 4999.00m
            },
            new()
            {
                Id = Guid.Parse("22222222-2222-2222-2222-222222222203"),
                ProductCode = "PROD-003",
                Name = "Support Package",
                Description = "Premium support and maintenance",
                UnitPrice = 1499.00m
            }
        };

        var invoice1 = new ErpInvoice
        {
            Id = Guid.Parse("33333333-3333-3333-3333-333333333301"),
            InvoiceNumber = "INV-2024-001",
            CustomerId = customers[0].Id,
            InvoiceDate = DateTime.UtcNow.AddDays(-30),
            DueDate = DateTime.UtcNow.AddDays(-15),
            Status = "Posted",
            SyncStatus = SyncStatus.Pending
        };

        var invoice2 = new ErpInvoice
        {
            Id = Guid.Parse("33333333-3333-3333-3333-333333333302"),
            InvoiceNumber = "INV-2024-002",
            CustomerId = customers[1].Id,
            InvoiceDate = DateTime.UtcNow.AddDays(-14),
            DueDate = DateTime.UtcNow.AddDays(14),
            Status = "Posted",
            SyncStatus = SyncStatus.Pending
        };

        var lines = new List<ErpInvoiceLine>
        {
            new()
            {
                Id = Guid.NewGuid(),
                InvoiceId = invoice1.Id,
                ProductId = products[0].Id,
                Quantity = 1,
                UnitPrice = products[0].UnitPrice,
                LineTotal = products[0].UnitPrice
            },
            new()
            {
                Id = Guid.NewGuid(),
                InvoiceId = invoice1.Id,
                ProductId = products[2].Id,
                Quantity = 2,
                UnitPrice = products[2].UnitPrice,
                LineTotal = products[2].UnitPrice * 2
            },
            new()
            {
                Id = Guid.NewGuid(),
                InvoiceId = invoice2.Id,
                ProductId = products[1].Id,
                Quantity = 3,
                UnitPrice = products[1].UnitPrice,
                LineTotal = products[1].UnitPrice * 3
            }
        };

        invoice1.SubTotal = lines.Where(l => l.InvoiceId == invoice1.Id).Sum(l => l.LineTotal);
        invoice1.TaxAmount = Math.Round(invoice1.SubTotal * 0.08m, 2);
        invoice1.TotalAmount = invoice1.SubTotal + invoice1.TaxAmount;

        invoice2.SubTotal = lines.Where(l => l.InvoiceId == invoice2.Id).Sum(l => l.LineTotal);
        invoice2.TaxAmount = Math.Round(invoice2.SubTotal * 0.08m, 2);
        invoice2.TotalAmount = invoice2.SubTotal + invoice2.TaxAmount;

        await context.Customers.AddRangeAsync(customers);
        await context.Products.AddRangeAsync(products);
        await context.Invoices.AddRangeAsync(invoice1, invoice2);
        await context.InvoiceLines.AddRangeAsync(lines);

        await context.SaveChangesAsync();
        logger.LogInformation("Sample ERP data seeded successfully.");
    }
}
