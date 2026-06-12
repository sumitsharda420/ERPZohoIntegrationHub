using ERPZohoIntegrationHub.DTOs;
using ERPZohoIntegrationHub.Services;
using Microsoft.AspNetCore.Mvc;

namespace ERPZohoIntegrationHub.Controllers;

/// <summary>
/// Manual Zoho CRM synchronization endpoints.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class ZohoController : ControllerBase
{
    private readonly ISyncService _syncService;

    public ZohoController(ISyncService syncService)
    {
        _syncService = syncService;
    }

    /// <summary>Syncs an ERP customer to Zoho CRM Account and Contact.</summary>
    [HttpPost("customers/{customerId:guid}/sync")]
    [ProducesResponseType(typeof(SyncResultDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<SyncResultDto>> SyncCustomer(Guid customerId, CancellationToken cancellationToken)
    {
        var result = await _syncService.SyncCustomerToZohoAsync(customerId, cancellationToken);
        return Ok(result);
    }

    /// <summary>Syncs an ERP product to Zoho CRM Product.</summary>
    [HttpPost("products/{productId:guid}/sync")]
    [ProducesResponseType(typeof(SyncResultDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<SyncResultDto>> SyncProduct(Guid productId, CancellationToken cancellationToken)
    {
        var result = await _syncService.SyncProductToZohoAsync(productId, cancellationToken);
        return Ok(result);
    }

    /// <summary>Syncs an ERP invoice to Zoho CRM Invoice.</summary>
    [HttpPost("invoices/{invoiceId:guid}/sync")]
    [ProducesResponseType(typeof(SyncResultDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<SyncResultDto>> SyncInvoice(Guid invoiceId, CancellationToken cancellationToken)
    {
        var result = await _syncService.SyncInvoiceToZohoAsync(invoiceId, cancellationToken);
        return Ok(result);
    }
}
