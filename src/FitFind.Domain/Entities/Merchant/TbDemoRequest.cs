using FitFind.Domain.Enums;

namespace FitFind.Domain.Entities.Merchant;

public class TbDemoRequest : SharedKernelBaseTable
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string BusinessName { get; set; }
    public string? ContactEmail { get; set; }
    public string? ContactPhoneNumber { get; set; }
    public string? Longitude { get; set; }
    public string? Latitude { get; set; }
    public DateTime RequestedAtUtc { get; set; }
    public DateTime? ScheduledAtUtc { get; set; }
    public DateTime? CompletedAtUtc { get; set; }
    public string? Description { get; set; }
    public string? POSProvider { get; set; }
    public string? Category { get; set; }
    public string? City { get; set; }
    public DemoRequestStatus Status { get; set; } = DemoRequestStatus.Pending;
}
