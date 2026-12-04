namespace FitFind.Domain.Entities.Core.Product;

/// <summary>
/// Image belonging to a product, with display order and a primary-image flag.
/// </summary>
public class TbProductImage : SharedKernelBaseTable
{
    public Guid ProductId { get; set; }
    public string ImageUrl { get; set; } = null!;
    public string? AltText { get; set; }
    public int SortOrder { get; set; }
    public bool IsPrimary { get; set; }

    public TbProduct? Product { get; set; }
}
