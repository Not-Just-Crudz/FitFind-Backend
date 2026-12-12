using FitFind.Domain.Enums;

namespace FitFind.Domain.Entities.Merchant;

/// <summary>
/// Invitation for a user to join a business as an employee.
/// </summary>
public class TbBusinessInvitation : SharedKernelBaseTable
{
    public Guid BusinessId { get; set; }

    public string Email { get; set; } = null!;
    public int Permissions { get; set; }
    public BusinessInvitationStatus Status { get; set; } = BusinessInvitationStatus.Pending;
    public string TokenHash { get; set; } = null!;
    public Guid InvitedByUserId { get; set; }
    public DateTime InvitedAtUtc { get; set; }
    public DateTime ExpiresAtUtc { get; set; }
    public DateTime? AcceptedAtUtc { get; set; }
    public DateTime? RevokedAtUtc { get; set; }

    public TbBusiness? Business { get; set; }
}
