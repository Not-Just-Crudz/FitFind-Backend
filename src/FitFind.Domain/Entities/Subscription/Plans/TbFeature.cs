namespace FitFind.Domain.Entities.Subscription.Plans;

public class TbFeature : SharedKernelBaseTable
{
    public string? Name { get; set; }
    public string? Description { get; set; }

    #region Relations Props
    public ICollection<TbPlanFeature> PlanFeatures { get; set; } = new List<TbPlanFeature>();
    #endregion
}
