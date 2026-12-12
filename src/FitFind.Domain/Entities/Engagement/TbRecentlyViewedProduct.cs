using FitFind.Domain.Entities.Core.Product;
using FitFind.Domain.Entities.Identity;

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
    public TbProduct Product { get; set; }
    public TbCustomer Customer { get; set; }

    #endregion
}
