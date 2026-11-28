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

    public TbCategory? Category { get; set; }
    public ICollection<TbProductTagProduct> ProductTags { get; set; } = new List<TbProductTagProduct>();
}
