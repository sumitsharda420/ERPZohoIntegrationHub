using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using ERPZohoIntegrationHub.Configuration;
using ERPZohoIntegrationHub.Models;
using Microsoft.Extensions.Options;

namespace ERPZohoIntegrationHub.Services;

public class ZohoCrmService : IZohoCrmService
{
    private readonly HttpClient _httpClient;
    private readonly ZohoSettings _settings;
    private readonly IAuditLogService _auditLogService;
    private readonly ILogger<ZohoCrmService> _logger;
    private string? _accessToken;
    private DateTime _tokenExpiresAt = DateTime.MinValue;

    public ZohoCrmService(
        HttpClient httpClient,
        IOptions<ZohoSettings> settings,
        IAuditLogService auditLogService,
        ILogger<ZohoCrmService> logger)
    {
        _httpClient = httpClient;
        _settings = settings.Value;
        _auditLogService = auditLogService;
        _logger = logger;
    }

    public async Task<string> UpsertAccountAsync(ErpCustomer customer, CancellationToken cancellationToken = default)
    {
        var payload = new Dictionary<string, object?>
        {
            ["Account_Name"] = customer.CompanyName,
            ["Phone"] = customer.Phone,
            ["Billing_Street"] = customer.AddressLine1,
            ["Billing_City"] = customer.City,
            ["Billing_State"] = customer.State,
            ["Billing_Code"] = customer.PostalCode,
            ["Billing_Country"] = customer.Country,
            ["ERP_Customer_Code"] = customer.CustomerCode
        };

        return await UpsertRecordAsync(
            "Accounts",
            customer.ZohoAccountId,
            payload,
            customer.Id.ToString(),
            "Zoho.Account.Upsert",
            cancellationToken);
    }

    public async Task<string> UpsertContactAsync(ErpCustomer customer, string zohoAccountId, CancellationToken cancellationToken = default)
    {
        var payload = new Dictionary<string, object?>
        {
            ["First_Name"] = customer.ContactFirstName ?? customer.CompanyName,
            ["Last_Name"] = customer.ContactLastName ?? "Contact",
            ["Email"] = customer.Email,
            ["Phone"] = customer.Phone,
            ["Account_Name"] = new { id = zohoAccountId },
            ["ERP_Customer_Code"] = customer.CustomerCode
        };

        return await UpsertRecordAsync(
            "Contacts",
            customer.ZohoContactId,
            payload,
            customer.Id.ToString(),
            "Zoho.Contact.Upsert",
            cancellationToken);
    }

    public async Task<string> UpsertProductAsync(ErpProduct product, CancellationToken cancellationToken = default)
    {
        var payload = new Dictionary<string, object?>
        {
            ["Product_Name"] = product.Name,
            ["Product_Code"] = product.ProductCode,
            ["Description"] = product.Description,
            ["Unit_Price"] = product.UnitPrice
        };

        return await UpsertRecordAsync(
            "Products",
            product.ZohoProductId,
            payload,
            product.Id.ToString(),
            "Zoho.Product.Upsert",
            cancellationToken);
    }

    public async Task<string> UpsertInvoiceAsync(ErpInvoice invoice, CancellationToken cancellationToken = default)
    {
        var payload = new Dictionary<string, object?>
        {
            ["Subject"] = $"ERP Invoice {invoice.InvoiceNumber}",
            ["Invoice_Number"] = invoice.InvoiceNumber,
            ["Invoice_Date"] = invoice.InvoiceDate.ToString("yyyy-MM-dd"),
            ["Due_Date"] = invoice.DueDate?.ToString("yyyy-MM-dd"),
            ["Grand_Total"] = invoice.TotalAmount,
            ["Status"] = invoice.Status
        };

        if (!string.IsNullOrEmpty(invoice.Customer.ZohoAccountId))
        {
            payload["Account_Name"] = new { id = invoice.Customer.ZohoAccountId };
        }

        return await UpsertRecordAsync(
            "Invoices",
            invoice.ZohoInvoiceId,
            payload,
            invoice.Id.ToString(),
            "Zoho.Invoice.Upsert",
            cancellationToken);
    }

    private async Task<string> UpsertRecordAsync(
        string module,
        string? existingZohoId,
        Dictionary<string, object?> payload,
        string entityId,
        string operation,
        CancellationToken cancellationToken)
    {
        var requestJson = JsonSerializer.Serialize(payload);

        if (_settings.UseMockApi)
        {
            var mockId = existingZohoId ?? $"ZOHO-{module.ToUpperInvariant()}-{Guid.NewGuid():N}"[..24];
            await _auditLogService.LogAsync(
                operation,
                module,
                entityId,
                requestJson,
                JsonSerializer.Serialize(new { id = mockId, mock = true }),
                AuditLogStatus.Success,
                cancellationToken: cancellationToken);

            _logger.LogInformation("Mock Zoho upsert for {Module} entity {EntityId} => {ZohoId}", module, entityId, mockId);
            return mockId;
        }

        await EnsureAccessTokenAsync(cancellationToken);

        var isUpdate = !string.IsNullOrWhiteSpace(existingZohoId);
        var url = isUpdate
            ? $"{_settings.ApiBaseUrl}/{module}/{existingZohoId}"
            : $"{_settings.ApiBaseUrl}/{module}";

        var body = JsonSerializer.Serialize(new { data = new[] { payload } });
        using var request = new HttpRequestMessage(isUpdate ? HttpMethod.Put : HttpMethod.Post, url)
        {
            Content = new StringContent(body, Encoding.UTF8, "application/json")
        };
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _accessToken);

        try
        {
            using var response = await _httpClient.SendAsync(request, cancellationToken);
            var responseJson = await response.Content.ReadAsStringAsync(cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                await _auditLogService.LogAsync(
                    operation,
                    module,
                    entityId,
                    requestJson,
                    responseJson,
                    AuditLogStatus.Failure,
                    $"Zoho API returned {(int)response.StatusCode}",
                    cancellationToken: cancellationToken);

                throw new InvalidOperationException($"Zoho API error ({(int)response.StatusCode}): {responseJson}");
            }

            var zohoId = ExtractRecordId(responseJson) ?? existingZohoId
                ?? throw new InvalidOperationException("Zoho API response did not contain a record id.");

            await _auditLogService.LogAsync(
                operation,
                module,
                entityId,
                requestJson,
                responseJson,
                AuditLogStatus.Success,
                cancellationToken: cancellationToken);

            return zohoId;
        }
        catch (Exception ex) when (ex is not InvalidOperationException)
        {
            await _auditLogService.LogAsync(
                operation,
                module,
                entityId,
                requestJson,
                null,
                AuditLogStatus.Failure,
                ex.Message,
                cancellationToken: cancellationToken);

            throw;
        }
    }

    private async Task EnsureAccessTokenAsync(CancellationToken cancellationToken)
    {
        if (!string.IsNullOrEmpty(_accessToken) && DateTime.UtcNow < _tokenExpiresAt)
        {
            return;
        }

        var content = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["refresh_token"] = _settings.RefreshToken,
            ["client_id"] = _settings.ClientId,
            ["client_secret"] = _settings.ClientSecret,
            ["grant_type"] = "refresh_token"
        });

        using var response = await _httpClient.PostAsync(_settings.AccountsUrl, content, cancellationToken);
        var responseJson = await response.Content.ReadAsStringAsync(cancellationToken);
        response.EnsureSuccessStatusCode();

        using var doc = JsonDocument.Parse(responseJson);
        _accessToken = doc.RootElement.GetProperty("access_token").GetString();
        var expiresIn = doc.RootElement.TryGetProperty("expires_in", out var expiresElement)
            ? expiresElement.GetInt32()
            : 3600;
        _tokenExpiresAt = DateTime.UtcNow.AddSeconds(expiresIn - 60);
    }

    private static string? ExtractRecordId(string responseJson)
    {
        using var doc = JsonDocument.Parse(responseJson);
        if (!doc.RootElement.TryGetProperty("data", out var data) || data.GetArrayLength() == 0)
        {
            return null;
        }

        var first = data[0];
        if (first.TryGetProperty("details", out var details) && details.TryGetProperty("id", out var idElement))
        {
            return idElement.GetString();
        }

        if (first.TryGetProperty("id", out var directId))
        {
            return directId.GetString();
        }

        return null;
    }
}
