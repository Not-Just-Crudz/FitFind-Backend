using FitFind.Domain.Enums;

namespace FitFind.Domain.Entities.Merchant;

public class TbBusinessEmployee : SharedKernelBaseTable
{
    public Guid BusinessId { get; set; }
    public Guid UserId { get; set; }
    public Guid BusinessInvitationId { get; set; }
    public int Permissions { get; set; }
    public EmployeeStatus EmployeeStatus { get; set; } = EmployeeStatus.Invited;
    public DateTime InvitedAtUtc { get; set; }
    public DateTime? JoinedAtUtc { get; set; }

    public TbBusiness Business { get; set; } = new();
    public TbBusinessInvitation BusinessInvitation { get; set; } = new();
}
