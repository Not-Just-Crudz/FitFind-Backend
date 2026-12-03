using FitFind.Domain.Entities.Merchant;
using FitFind.Domain.Enums;

namespace FitFind.Domain.Entities.Core.Product;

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
    public ICollection<TbProductTagProduct> ProductTags { get; set; } = new List<TbProductTagProduct>();
}
