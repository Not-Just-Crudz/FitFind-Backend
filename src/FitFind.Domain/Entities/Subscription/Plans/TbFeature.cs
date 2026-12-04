namespace FitFind.Domain.Entities.Subscription.Plans;

/// <summary>
/// Feature that can be included in subscription plans.
/// </summary>
public class TbFeature : SharedKernelBaseTable
{
    public string? Name { get; set; }
    public string? Description { get; set; }

    #region Relations Props
    public ICollection<TbPlanFeature> PlanFeatures { get; set; } = new List<TbPlanFeature>();
    #endregion
}
