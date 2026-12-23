using System.ComponentModel.DataAnnotations;

namespace Procurement.Api.Contracts;

public record CreateLineItemDto(
    [Required, MaxLength(200)] string Description,
    [Range(1, 10000)] int Quantity,
    [Range(0, 1000000)] decimal UnitPrice);

public record CreatePurchaseRequestDto(
    [Required, MaxLength(200)] string Title,
    [Required, MaxLength(100)] string RequestedBy,
    [Required, MinLength(1)] List<CreateLineItemDto> LineItems);

public record PurchaseRequestResponse(
    int Id, string Title, string RequestedBy, string Status, decimal Total);

public record ApproveDto([Required] string Approver);
public record RejectDto([Required] string Approver, [Required, MaxLength(500)] string Reason);

public record PagedResult<T>(IReadOnlyList<T> Items, int Page, int PageSize, int TotalCount);