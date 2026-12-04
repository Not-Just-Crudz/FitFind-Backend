using FitFind.Domain.Entities.Core.Product;
using FitFind.Domain.Entities.Identity;
using FitFind.Domain.Entities.Purchase;
using FitFind.Domain.Enums;

namespace FitFind.Domain.Entities.Engagement;

/// <summary>
/// Customer review and rating for a purchased product.
/// </summary>
public class TbProductReview : SharedKernelBaseTable
{
    public Guid CustomerId { get; set; }
    public Guid ProductId { get; set; }
    public Guid PurchaseConfirmationItemId { get; set; }
    public byte Rating { get; set; }
    public string? Comment { get; set; }
    public ReviewStatus ReviewStatus { get; set; } = ReviewStatus.Published;

    #region Relations Props
    public TbProduct? Product { get; set; }
    public TbPurchaseConfirmationItem? PurchaseConfirmationItem { get; set; }
    public TbCustomer Customer { get; set; }

    #endregion
}
