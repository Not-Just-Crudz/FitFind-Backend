using FitFind.Domain.Entities.Core.Product;
using FitFind.Domain.Entities.Identity;

namespace FitFind.Domain.Entities.Engagement;

/// <summary>
/// Product variant a customer is watching for availability or price changes.
/// </summary>
public class TbProductWatch : SharedKernelBaseTable
{
    public Guid CustomerId { get; set; }
    public Guid ProductVariantId { get; set; }

    #region Relations Props
    public TbProductVariant ProductVariant { get; set; }
    public TbCustomer Customer { get; set; }
    #endregion
}
