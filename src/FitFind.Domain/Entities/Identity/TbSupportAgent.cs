namespace FitFind.Domain.Entities.Identity;

public class TbSupportAgent : SharedKernelBaseTable
{
    public Guid SystemTeamId { get; set; }

    public TbSystemTeam SystemTeam { get; set; }
}
