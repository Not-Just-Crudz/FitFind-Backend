namespace FitFind.Domain.Entities.Core.Product;

/// <summary>
/// Join entity linking a product to a product tag.
/// </summary>
public class TbProductTagProduct : SharedKernelBaseTable
{
    public Guid ProductId { get; set; }
    public Guid ProductTagId { get; set; }

    public TbProduct? Product { get; set; }
    public TbProductTag? ProductTag { get; set; }
}
