using FitFind.Domain.Entities.Identity;
using FitFind.Domain.Enums;

namespace FitFind.Domain.Entities.Engagement;

/// <summary>
/// Shopping preferences for a customer, such as audience, style, color, and budget.
/// </summary>
public class TbCustomerPreference : SharedKernelBaseTable
{
    public Guid CustomerId { get; set; }
    public TbCustomer Customer { get; set; }


    public CustomerAudienceType? Audience { get; set; }
    public string? PreferredStyle { get; set; }
    public string? PreferredColor { get; set; }

    public decimal? BudgetMinAmount { get; set; }
    public decimal? BudgetMaxAmount { get; set; }
}
