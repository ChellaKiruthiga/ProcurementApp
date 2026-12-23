namespace Procurement.Domain;

public enum RequestStatus { Draft, Submitted, Approved, Rejected }

public class LineItem(string description, int quantity, decimal unitPrice)
{
    public int Id { get; private set; }
    public string Description { get; private set; } = description;
    public int Quantity { get; private set; } = quantity;
    public decimal UnitPrice { get; private set; } = unitPrice;
    public decimal LineTotal => Quantity * UnitPrice;
}

public class PurchaseRequest(string title, string requestedBy)
{
    private readonly List<LineItem> _lineItems = [];

    public int Id { get; private set; }
    public string Title { get; private set; } = title;
    public string RequestedBy { get; private set; } = requestedBy;
    public RequestStatus Status { get; private set; } = RequestStatus.Draft;
    public string? RejectionReason { get; private set; }
    public IReadOnlyCollection<LineItem> LineItems => _lineItems;
    public decimal Total => _lineItems.Sum(i => i.LineTotal);

    public void Submit()
    {
        if (Status != RequestStatus.Draft)
            //throw new InvalidOperationException("Only a draft can be submitted.");
            throw new DomainException("Only a draft can be submitted.");
        if (_lineItems.Count == 0)
            throw new DomainException("Add at least one line item.");
        Status = RequestStatus.Submitted;
    }

    public void AddLineItem(string description, int quantity, decimal unitPrice)
    {
        if (Status != RequestStatus.Draft)
            throw new DomainException("Items can only be added to a draft.");
        if (quantity <= 0)
            throw new ArgumentException("Quantity must be above 0.");
        if (unitPrice < 0)
            throw new ArgumentException("Price cannot be negative.");

        _lineItems.Add(new LineItem(description, quantity, unitPrice));
    }

    public void Approve(string approver)
    {
        // 1. If Status is not Submitted, throw DomainException    
        // 2. If approver is the same as RequestedBy, throw DomainException
        EnsureCanBeDecidedBy(approver);

        // 3. Set Status to Approved
        Status = RequestStatus.Approved;
    }

    public void Reject(string approver, string reason)
    {
        // 1 and 2. Same two checks as Approve
        EnsureCanBeDecidedBy(approver);
        // 3. If reason is empty, throw ArgumentException
        if (string.IsNullOrWhiteSpace(reason))
            throw new ArgumentException("A reason must be provided for rejection.");
        // 4. Set Status to Rejected
        Status = RequestStatus.Rejected;
        // 5. Save the reason
        RejectionReason = reason;
    }


    private void EnsureCanBeDecidedBy(string approver)
    {
        if (Status != RequestStatus.Submitted)
            throw new DomainException("Only submitted requests can be approved or rejected.");
        if (string.Equals(approver, RequestedBy, StringComparison.OrdinalIgnoreCase))
            throw new DomainException("You cannot approve or reject your own request.");
    }
}