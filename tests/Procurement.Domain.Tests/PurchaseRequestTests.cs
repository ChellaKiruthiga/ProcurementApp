using Procurement.Domain;

namespace Procurement.Domain.Tests;

public class PurchaseRequestTests
{
    private static PurchaseRequest CreateSubmitted()
    {
        var request = new PurchaseRequest("New laptops", "chella");
        request.AddLineItem("Laptop", 2, 1200.50m);
        request.Submit();
        return request;
    }

    [Fact]
    public void Submit_WithNoLineItems_Throws()
    {
        var request = new PurchaseRequest("New laptops", "chella");

        Assert.Throws<DomainException>(() => request.Submit());
        Assert.Equal(RequestStatus.Draft, request.Status);
    }

    [Fact]
    public void Approve_BySomeoneElse_SetsStatusToApproved()
    {
        var request = CreateSubmitted();

        request.Approve("maria");

        Assert.Equal(RequestStatus.Approved, request.Status);
    }

    [Fact]
    public void Approve_ByRequester_Throws()
    {
        var request = CreateSubmitted();

        Assert.Throws<DomainException>(() => request.Approve("Chella"));
        Assert.Equal(RequestStatus.Submitted, request.Status);
    }

    [Fact]
    public void Reject_WithReason_SavesReason()
    {
        var request = CreateSubmitted();

        request.Reject("maria", "Over budget");

        Assert.Equal(RequestStatus.Rejected, request.Status);
        Assert.Equal("Over budget", request.RejectionReason);
    }

    [Fact]
    public void Reject_WithoutReason_Throws()
    {
        var request = CreateSubmitted();

        Assert.Throws<ArgumentException>(() => request.Reject("maria", ""));
        Assert.Equal(RequestStatus.Submitted, request.Status);
    }
}