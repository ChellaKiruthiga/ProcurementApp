using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Procurement.Api.Contracts;
using Procurement.Domain;
using Procurement.Infrastructure;

namespace Procurement.Api.Controllers;

[ApiController]
[Route("api/purchase-requests")]
public class PurchaseRequestsController(ProcurementDbContext db) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<PurchaseRequestResponse>> Create(
        CreatePurchaseRequestDto dto, CancellationToken ct)
    {
        var request = new PurchaseRequest(dto.Title, dto.RequestedBy);
        foreach (var item in dto.LineItems)
            request.AddLineItem(item.Description, item.Quantity, item.UnitPrice);

        db.PurchaseRequests.Add(request);
        await db.SaveChangesAsync(ct);

        return CreatedAtAction(nameof(GetById), new { id = request.Id }, ToResponse(request));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<PurchaseRequestResponse>> GetById(int id, CancellationToken ct)
    {
        var request = await db.PurchaseRequests
            .AsNoTracking()
            .Include(r => r.LineItems)
            .FirstOrDefaultAsync(r => r.Id == id, ct);

        return request is null ? NotFound() : ToResponse(request);
    }

    [HttpPost("{id:int}/submit")]
    public async Task<ActionResult<PurchaseRequestResponse>> Submit(int id, CancellationToken ct)
    {
        // 1. Load the request with its line items (like GetById, but without AsNoTracking)
        var request = await db.PurchaseRequests
            .Include(r => r.LineItems)
            .FirstOrDefaultAsync(r => r.Id == id, ct);
        // 2. If it's null, return NotFound()
        if (request is null)
            return NotFound();
        // 3. Call request.Submit()
        request.Submit();
        // 4. Save the changes
        await db.SaveChangesAsync(ct);
        // 5. Return ToResponse(request)
        return ToResponse(request);
    }

    private static PurchaseRequestResponse ToResponse(PurchaseRequest r) =>
        new(r.Id, r.Title, r.RequestedBy, r.Status.ToString(), r.Total);
}