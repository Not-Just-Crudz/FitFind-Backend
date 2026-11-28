using FitFind.Domain.Enums;

namespace FitFind.Domain.Entities.Merchant;

public class TbBusiness : SharedKernelBaseTable
{
    public string? LegalName { get; set; }
    public string DisplayName { get; set; } = null!;
    public string? Description { get; set; }
    public string? LogoUrl { get; set; }
    public BusinessVerificationStatus VerificationStatus { get; set; } = BusinessVerificationStatus.Unverified;
    public decimal? DeliveryCommissionPercentage { get; set; }
}
