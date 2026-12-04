using FitFind.Domain.Entities.Core.Product;

namespace FitFind.Domain.Entities.Ads;

/// <summary>
/// Links an ad targeting rule to a product tag used for interest-based targeting.
/// </summary>
public class TbAdTargetingTag : SharedKernelBaseTable
{
    public Guid AdTargetingId { get; set; }
    public Guid ProductTagId { get; set; }

    #region Relations Props
    public TbAdTargeting? AdTargeting { get; set; }
    public TbProductTag? ProductTag { get; set; }
    #endregion
}
