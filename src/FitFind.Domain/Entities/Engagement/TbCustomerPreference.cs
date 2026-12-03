using FitFind.Domain.Enums;

namespace FitFind.Domain.Entities.Engagement;

public class TbCustomerPreference : SharedKernelBaseTable
{
    public Guid CustomerUserId { get; set; }

    public CustomerAudienceType? Audience { get; set; }
    public string? PreferredStyle { get; set; }
    public string? PreferredColor { get; set; }

    public decimal? BudgetMinAmount { get; set; }
    public decimal? BudgetMaxAmount { get; set; }
}
