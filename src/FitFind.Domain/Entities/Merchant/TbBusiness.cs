using FitFind.Domain.Enums;

namespace FitFind.Domain.Entities.Merchant;

public class TbBusiness : SharedKernelBaseTable
{
    public string? LegalName { get; set; }
    public string DisplayName { get; set; } = null!;
    public string? Description { get; set; }
    public string? LogoUrl { get; set; }
    public string Email { get; set; } = null!;
    public string? PhoneNumber { get; set; } = null!;

    public string? WebsiteUrl { get; set; }
    public string? FacebookUrl { get; set; }
    public string? InstagramUrl { get; set; }
    public string? TwitterUrl { get; set; }
    public Guid DemoReqId { get; set; }
    public TbDemoRequest DemoReq { get; set; }

    public BusinessVerificationStatus VerificationStatus { get; set; } = BusinessVerificationStatus.Unverified;
    public decimal? DeliveryCommissionPercentage { get; set; }
}
