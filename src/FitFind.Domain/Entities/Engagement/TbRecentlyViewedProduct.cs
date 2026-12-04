using FitFind.Domain.Entities.Core.Product;

namespace FitFind.Domain.Entities.Engagement;

/// <summary>
/// Product recently viewed by a customer.
/// </summary>
public class TbRecentlyViewedProduct : SharedKernelBaseTable
{
    public Guid CustomerId { get; set; }
    public Guid ProductId { get; set; }
    public DateTime ViewedAt { get; set; }

    #region Relations Props
    public TbProduct? Product { get; set; }
    #endregion
}
