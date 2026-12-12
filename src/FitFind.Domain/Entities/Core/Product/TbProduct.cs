using FitFind.Domain.Entities.Merchant;
using FitFind.Domain.Entities.Engagement;
using FitFind.Domain.Enums;

namespace FitFind.Domain.Entities.Core.Product;

/// <summary>
/// Product listed by a business, including catalog details, status, and variants.
/// </summary>
public class TbProduct : SharedKernelBaseTable
{
    public Guid? CategoryId { get; set; }
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public string? BrandName { get; set; }
    public string? GenderAudience { get; set; }
    public ProductStatus ProductStatus { get; set; } = ProductStatus.Draft;

    public bool IsActive { get; set; }

    public Guid BusinessId { get; set; }

    public TbBusiness Business { get; set; } = new();
    public TbCategory? Category { get; set; }
    #region Relations Props
    public ICollection<TbProductTagProduct> ProductTags { get; set; } = new List<TbProductTagProduct>();
    public ICollection<TbProductVariant> Variants { get; set; } = new List<TbProductVariant>();
    public ICollection<TbProductImage> Images { get; set; } = new List<TbProductImage>();
    public ICollection<TbProductReview> ProductReviews { get; set; } = new List<TbProductReview>();
    public ICollection<TbRecentlyViewedProduct> RecentlyViewedProducts { get; set; } = new List<TbRecentlyViewedProduct>();
    #endregion
}
