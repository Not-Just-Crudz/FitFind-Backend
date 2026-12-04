namespace FitFind.Domain.Entities.Identity;

/// <summary>
/// System team member for a user. The primary key is the user's id (one-to-one child of TbUser).
/// </summary>
public class TbSystemTeam : SharedKernelBaseTable
{
    public Guid UserId { get; set; }
}
