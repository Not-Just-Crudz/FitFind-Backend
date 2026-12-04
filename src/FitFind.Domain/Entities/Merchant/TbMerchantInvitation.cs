using FitFind.Domain.Enums;

namespace FitFind.Domain.Entities.Merchant;

/// <summary>
/// Invitation for a prospective merchant to onboard to the platform.
/// </summary>
public class TbMerchantInvitation : SharedKernelBaseTable
{
    public Guid DemoRequestId { get; set; }
    public string Email { get; set; } = null!;
    public MerchantInvitationStatus Status { get; set; } = MerchantInvitationStatus.Pending;
    public string TokenHash { get; set; } = null!;
    public Guid InvitedByUserId { get; set; }
    public DateTime InvitedAtUtc { get; set; }
    public DateTime ExpiresAtUtc { get; set; }
    public DateTime? AcceptedAtUtc { get; set; }
    public DateTime? RevokedAtUtc { get; set; }

    public TbDemoRequest? DemoRequest { get; set; }
}
