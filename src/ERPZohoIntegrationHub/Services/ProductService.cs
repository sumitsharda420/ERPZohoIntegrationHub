using ERPZohoIntegrationHub.DTOs;
using ERPZohoIntegrationHub.Models;
using ERPZohoIntegrationHub.Repositories;

namespace ERPZohoIntegrationHub.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;
    private readonly IAuditLogService _auditLogService;

    public ProductService(IProductRepository productRepository, IAuditLogService auditLogService)
    {
        _productRepository = productRepository;
        _auditLogService = auditLogService;
    }

    public async Task<ProductDto> CreateAsync(CreateProductDto dto, CancellationToken cancellationToken = default)
    {
        var product = new ErpProduct
        {
            Id = Guid.NewGuid(),
            ProductCode = dto.ProductCode,
            Name = dto.Name,
            Description = dto.Description,
            UnitPrice = dto.UnitPrice,
            IsActive = dto.IsActive,
            CreatedAt = DateTime.UtcNow
        };

        await _productRepository.AddAsync(product, cancellationToken);
        await _auditLogService.LogAsync(
            "ERP.Product.Create",
            nameof(ErpProduct),
            product.Id.ToString(),
            System.Text.Json.JsonSerializer.Serialize(dto),
            System.Text.Json.JsonSerializer.Serialize(product),
            AuditLogStatus.Success,
            cancellationToken: cancellationToken);

        return MapToDto(product);
    }

    public async Task<ProductDto?> UpdateAsync(Guid id, UpdateProductDto dto, CancellationToken cancellationToken = default)
    {
        var product = await _productRepository.GetByIdAsync(id, cancellationToken);
        if (product is null)
        {
            return null;
        }

        product.Name = dto.Name;
        product.Description = dto.Description;
        product.UnitPrice = dto.UnitPrice;
        product.IsActive = dto.IsActive;

        await _productRepository.UpdateAsync(product, cancellationToken);
        return MapToDto(product);
    }

    public async Task<ProductDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var product = await _productRepository.GetByIdAsync(id, cancellationToken);
        return product is null ? null : MapToDto(product);
    }

    public async Task<IReadOnlyList<ProductDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var products = await _productRepository.GetAllAsync(cancellationToken);
        return products.Select(MapToDto).ToList();
    }

    private static ProductDto MapToDto(ErpProduct product) => new()
    {
        Id = product.Id,
        ProductCode = product.ProductCode,
        Name = product.Name,
        Description = product.Description,
        UnitPrice = product.UnitPrice,
        IsActive = product.IsActive,
        ZohoProductId = product.ZohoProductId,
        CreatedAt = product.CreatedAt,
        UpdatedAt = product.UpdatedAt
    };
}
