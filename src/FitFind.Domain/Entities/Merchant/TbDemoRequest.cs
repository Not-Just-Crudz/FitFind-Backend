using FitFind.Domain.Entities.Core;
using FitFind.Domain.Enums;

namespace FitFind.Domain.Entities.Merchant;

/// <summary>
/// Demo request submitted by a prospective merchant.
/// </summary>
public class TbDemoRequest : SharedKernelBaseTable
{
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public string BusinessName { get; set; } = null!;
    public Guid? AddressId { get; set; }
    public string? ContactEmail { get; set; }
    public string? ContactPhoneNumber { get; set; }
    public DateTime RequestedAtUtc { get; set; }
    public DateTime? ScheduledAtUtc { get; set; }
    public DateTime? CompletedAtUtc { get; set; }
    public string? Description { get; set; }
    public string? POSProvider { get; set; }
    public string? Category { get; set; }
    public DemoRequestStatus Status { get; set; } = DemoRequestStatus.Pending;

    public TbAddress? Address { get; set; }
    public ICollection<TbBusiness> Businesses { get; set; } = new List<TbBusiness>();
}
