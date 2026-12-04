using FitFind.Domain.Entities.Core.Product;
using FitFind.Domain.Entities.Merchant;
using FitFind.Domain.Enums;

namespace FitFind.Domain.Entities.Inventory;

/// <summary>
/// Stock level and pricing for a product variant at a branch.
/// </summary>
public class TbBranchInventory : SharedKernelBaseTable
{
    public Guid BranchId { get; set; }
    public Guid ProductVariantId { get; set; }
    public int QuantityAvailable { get; set; }
    public decimal Price { get; set; }
    public decimal Discount { get; set; }
    public DiscountType DiscountType { get; set; }

    public TbBranch? Branch { get; set; }
    public TbProductVariant? ProductVariant { get; set; }
}
