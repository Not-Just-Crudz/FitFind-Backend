using FitFind.Domain.Entities.Core.Product;

namespace FitFind.Domain.Entities.Merchant;

/// <summary>
/// Join entity linking a product to a collection.
/// </summary>
public class TbCollectionProduct : SharedKernelBaseTable
{
    public Guid CollectionId { get; set; }
    public Guid ProductId { get; set; }

    public TbCollection? Collection { get; set; }
    public TbProduct? Product { get; set; }
}
