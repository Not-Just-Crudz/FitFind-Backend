using FitFind.Domain.Entities.Core.Product;

namespace FitFind.Domain.Entities.Engagement;

/// <summary>
/// Product variant saved to a customer's wishlist.
/// </summary>
public class TbWishlistItem : SharedKernelBaseTable
{
    public Guid CustomerId { get; set; }
    public Guid VariantId { get; set; }

    #region Relations Props
    public TbProductVariant? Variant { get; set; }
    #endregion
}
