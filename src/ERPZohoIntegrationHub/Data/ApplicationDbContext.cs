using ERPZohoIntegrationHub.Models;
using Microsoft.EntityFrameworkCore;

namespace ERPZohoIntegrationHub.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<ErpCustomer> Customers => Set<ErpCustomer>();
    public DbSet<ErpProduct> Products => Set<ErpProduct>();
    public DbSet<ErpInvoice> Invoices => Set<ErpInvoice>();
    public DbSet<ErpInvoiceLine> InvoiceLines => Set<ErpInvoiceLine>();
    public DbSet<SyncRecord> SyncRecords => Set<SyncRecord>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<ErpCustomer>(entity =>
        {
            entity.HasIndex(e => e.CustomerCode).IsUnique();
            entity.Property(e => e.CustomerCode).HasMaxLength(50);
            entity.Property(e => e.CompanyName).HasMaxLength(200);
            entity.Property(e => e.Email).HasMaxLength(200);
            entity.Property(e => e.ZohoAccountId).HasMaxLength(50);
            entity.Property(e => e.ZohoContactId).HasMaxLength(50);
        });

        modelBuilder.Entity<ErpProduct>(entity =>
        {
            entity.HasIndex(e => e.ProductCode).IsUnique();
            entity.Property(e => e.ProductCode).HasMaxLength(50);
            entity.Property(e => e.Name).HasMaxLength(200);
            entity.Property(e => e.UnitPrice).HasPrecision(18, 2);
            entity.Property(e => e.ZohoProductId).HasMaxLength(50);
        });

        modelBuilder.Entity<ErpInvoice>(entity =>
        {
            entity.HasIndex(e => e.InvoiceNumber).IsUnique();
            entity.Property(e => e.InvoiceNumber).HasMaxLength(50);
            entity.Property(e => e.SubTotal).HasPrecision(18, 2);
            entity.Property(e => e.TaxAmount).HasPrecision(18, 2);
            entity.Property(e => e.TotalAmount).HasPrecision(18, 2);
            entity.Property(e => e.ZohoInvoiceId).HasMaxLength(50);

            entity.HasOne(e => e.Customer)
                .WithMany(c => c.Invoices)
                .HasForeignKey(e => e.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ErpInvoiceLine>(entity =>
        {
            entity.Property(e => e.UnitPrice).HasPrecision(18, 2);
            entity.Property(e => e.LineTotal).HasPrecision(18, 2);

            entity.HasOne(e => e.Invoice)
                .WithMany(i => i.Lines)
                .HasForeignKey(e => e.InvoiceId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Product)
                .WithMany(p => p.InvoiceLines)
                .HasForeignKey(e => e.ProductId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<SyncRecord>(entity =>
        {
            entity.HasIndex(e => new { e.EntityType, e.ErpEntityId });
            entity.Property(e => e.ZohoEntityId).HasMaxLength(50);
            entity.Property(e => e.ErrorMessage).HasMaxLength(2000);
        });

        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.Property(e => e.Operation).HasMaxLength(200);
            entity.Property(e => e.EntityType).HasMaxLength(100);
            entity.Property(e => e.EntityId).HasMaxLength(100);
            entity.Property(e => e.CorrelationId).HasMaxLength(100);
            entity.Property(e => e.ErrorMessage).HasMaxLength(2000);
        });
    }
}
