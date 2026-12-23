using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Procurement.Api.Contracts;
using Procurement.Domain;
using Procurement.Infrastructure;
using System.ComponentModel.DataAnnotations;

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
        var request = await LoadAsync(id, ct);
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

    [HttpPost("{id:int}/approve")]
    public async Task<ActionResult<PurchaseRequestResponse>> Approve(
    int id, ApproveDto dto, CancellationToken ct)
    {
        var request = await LoadAsync(id, ct);
        if (request is null)
            return NotFound();
        request.Approve(dto.Approver);
        await db.SaveChangesAsync(ct);
        return ToResponse(request);

    }

    [HttpPost("{id:int}/reject")]
    public async Task<ActionResult<PurchaseRequestResponse>> Reject(
        int id, RejectDto dto, CancellationToken ct)
    {
        var request = await LoadAsync(id, ct);
        if (request is null)
            return NotFound();
        request.Reject(dto.Approver, dto.Reason);
        await db.SaveChangesAsync(ct);
        return ToResponse(request);
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<PurchaseRequestResponse>>> List(
    RequestStatus? status,
    [Range(1, 10000)] int page = 1,
    [Range(1, 100)] int pageSize = 20,
    CancellationToken ct = default)
    {
        var query = db.PurchaseRequests.AsNoTracking();

        // 1. If status is not null, keep only requests with that status
        if (status is not null)
            query = query.Where(r => r.Status == status);

        var totalCount = await query.CountAsync(ct);

        var items = await query
            // 2. Order by Id, newest first
            .OrderByDescending(r => r.Id)
            // 3. Skip the earlier pages
            .Skip((page - 1) * pageSize)
            // 4. Take one page
            .Take(pageSize)
            .Select(r => new PurchaseRequestResponse(
                r.Id, r.Title, r.RequestedBy, r.Status.ToString(),
                r.LineItems.Sum(i => i.Quantity * i.UnitPrice)))
            .ToListAsync(ct);

        return new PagedResult<PurchaseRequestResponse>(items, page, pageSize, totalCount);
    }

    private static PurchaseRequestResponse ToResponse(PurchaseRequest r) =>
      new(r.Id, r.Title, r.RequestedBy, r.Status.ToString(), r.Total);

    private Task<PurchaseRequest?> LoadAsync(int id, CancellationToken ct) =>
db.PurchaseRequests
    .Include(r => r.LineItems)
    .FirstOrDefaultAsync(r => r.Id == id, ct);
}