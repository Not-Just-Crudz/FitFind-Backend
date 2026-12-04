using FitFind.Domain.Entities.Merchant;
using FitFind.Domain.Entities.Engagement;
using FitFind.Domain.Entities.Core.Product;

namespace FitFind.Domain.Entities.Core.Product;

/// <summary>
/// Purchasable variant of a product, such as a specific size and color combination.
/// </summary>
public class TbProductVariant : SharedKernelBaseTable
{
    public Guid ProductId { get; set; }
    public string? SKU { get; set; }
    public string? Size { get; set; }
    public string? Color { get; set; }

    public bool IsActive { get; set; }

    public TbProduct? Product { get; set; }
    #region Relations Props
    public ICollection<TbPurchaseConfirmationItem> PurchaseConfirmationItems { get; set; } = new List<TbPurchaseConfirmationItem>();
    public ICollection<TbWishlistItem> WishlistItems { get; set; } = new List<TbWishlistItem>();
    public ICollection<TbCartItem> CartItems { get; set; } = new List<TbCartItem>();
    public ICollection<TbProductWatch> ProductWatches { get; set; } = new List<TbProductWatch>();
    public ICollection<TbBranchInventory> BranchInventories { get; set; } = new List<TbBranchInventory>();
    #endregion
}
