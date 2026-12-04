namespace FitFind.Domain.Entities.Core.Product;

/// <summary>
/// Hierarchical product category used to organize the catalog.
/// </summary>
public class TbCategory : SharedKernelBaseTable
{
    public Guid? ParentCategoryId { get; set; }
    public string Name { get; set; } = null!;
    public string Slug { get; set; } = null!;
    public string? Description { get; set; }

    public TbCategory? ParentCategory { get; set; }
    #region Relations Props
    public ICollection<TbProduct> Products { get; set; } = new List<TbProduct>();
    public ICollection<TbCategory> Children { get; set; } = new List<TbCategory>();
    #endregion
}
