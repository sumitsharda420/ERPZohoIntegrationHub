using ERPZohoIntegrationHub.DTOs;
using ERPZohoIntegrationHub.Models;
using ERPZohoIntegrationHub.Repositories;

namespace ERPZohoIntegrationHub.Services;

public class CustomerService : ICustomerService
{
    private readonly ICustomerRepository _customerRepository;
    private readonly IAuditLogService _auditLogService;

    public CustomerService(ICustomerRepository customerRepository, IAuditLogService auditLogService)
    {
        _customerRepository = customerRepository;
        _auditLogService = auditLogService;
    }

    public async Task<CustomerDto> CreateAsync(CreateCustomerDto dto, CancellationToken cancellationToken = default)
    {
        if (await _customerRepository.GetByCodeAsync(dto.CustomerCode, cancellationToken) is not null)
        {
            throw new InvalidOperationException($"Customer code '{dto.CustomerCode}' already exists.");
        }

        var customer = new ErpCustomer
        {
            Id = Guid.NewGuid(),
            CustomerCode = dto.CustomerCode,
            CompanyName = dto.CompanyName,
            ContactFirstName = dto.ContactFirstName,
            ContactLastName = dto.ContactLastName,
            Email = dto.Email,
            Phone = dto.Phone,
            AddressLine1 = dto.AddressLine1,
            City = dto.City,
            State = dto.State,
            PostalCode = dto.PostalCode,
            Country = dto.Country,
            IsActive = dto.IsActive,
            CreatedAt = DateTime.UtcNow
        };

        await _customerRepository.AddAsync(customer, cancellationToken);
        await _auditLogService.LogAsync(
            "ERP.Customer.Create",
            nameof(ErpCustomer),
            customer.Id.ToString(),
            System.Text.Json.JsonSerializer.Serialize(dto),
            System.Text.Json.JsonSerializer.Serialize(customer),
            AuditLogStatus.Success,
            cancellationToken: cancellationToken);

        return MapToDto(customer);
    }

    public async Task<CustomerDto?> UpdateAsync(Guid id, UpdateCustomerDto dto, CancellationToken cancellationToken = default)
    {
        var customer = await _customerRepository.GetByIdAsync(id, cancellationToken);
        if (customer is null)
        {
            return null;
        }

        customer.CompanyName = dto.CompanyName;
        customer.ContactFirstName = dto.ContactFirstName;
        customer.ContactLastName = dto.ContactLastName;
        customer.Email = dto.Email;
        customer.Phone = dto.Phone;
        customer.AddressLine1 = dto.AddressLine1;
        customer.City = dto.City;
        customer.State = dto.State;
        customer.PostalCode = dto.PostalCode;
        customer.Country = dto.Country;
        customer.IsActive = dto.IsActive;

        await _customerRepository.UpdateAsync(customer, cancellationToken);
        await _auditLogService.LogAsync(
            "ERP.Customer.Update",
            nameof(ErpCustomer),
            customer.Id.ToString(),
            System.Text.Json.JsonSerializer.Serialize(dto),
            System.Text.Json.JsonSerializer.Serialize(customer),
            AuditLogStatus.Success,
            cancellationToken: cancellationToken);

        return MapToDto(customer);
    }

    public async Task<CustomerDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var customer = await _customerRepository.GetByIdAsync(id, cancellationToken);
        return customer is null ? null : MapToDto(customer);
    }

    public async Task<IReadOnlyList<CustomerDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var customers = await _customerRepository.GetAllAsync(cancellationToken);
        return customers.Select(MapToDto).ToList();
    }

    private static CustomerDto MapToDto(ErpCustomer customer) => new()
    {
        Id = customer.Id,
        CustomerCode = customer.CustomerCode,
        CompanyName = customer.CompanyName,
        ContactFirstName = customer.ContactFirstName,
        ContactLastName = customer.ContactLastName,
        Email = customer.Email,
        Phone = customer.Phone,
        AddressLine1 = customer.AddressLine1,
        City = customer.City,
        State = customer.State,
        PostalCode = customer.PostalCode,
        Country = customer.Country,
        IsActive = customer.IsActive,
        ZohoAccountId = customer.ZohoAccountId,
        ZohoContactId = customer.ZohoContactId,
        CreatedAt = customer.CreatedAt,
        UpdatedAt = customer.UpdatedAt
    };
}
