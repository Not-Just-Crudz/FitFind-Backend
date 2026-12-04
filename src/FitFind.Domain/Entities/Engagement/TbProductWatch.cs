using FitFind.Domain.Entities.Core.Product;

namespace FitFind.Domain.Entities.Engagement;

/// <summary>
/// Product variant a customer is watching for availability or price changes.
/// </summary>
public class TbProductWatch : SharedKernelBaseTable
{
    public Guid CustomerId { get; set; }
    public Guid ProductVariantId { get; set; }

    #region Relations Props
    public TbProductVariant? ProductVariant { get; set; }
    #endregion
}
