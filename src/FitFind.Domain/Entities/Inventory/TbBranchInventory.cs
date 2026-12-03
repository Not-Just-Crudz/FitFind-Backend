using FitFind.Domain.Entities.Core.Product;
using FitFind.Domain.Entities.Merchant;

namespace FitFind.Domain.Entities.Inventory;

public class TbBranchInventory : SharedKernelBaseTable
{
    public Guid BranchId { get; set; }
    public Guid ProductVariantId { get; set; }
    public int QuantityAvailable { get; set; }
    public decimal Price { get; set; }

    public TbBranch? Branch { get; set; }
    public TbProductVariant? ProductVariant { get; set; }
}
