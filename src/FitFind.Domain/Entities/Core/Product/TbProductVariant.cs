using FitFind.Domain.Entities.Core.Product;
using FitFind.Domain.Entities.Delivery;
using FitFind.Domain.Entities.Reservation;
using FitFind.Domain.Entities.Engagement;
using FitFind.Domain.Entities.Inventory;
using FitFind.Domain.Entities.Merchant;
using FitFind.Domain.Entities.Purchase;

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
    public ICollection<TbSaleConfirmationItem> PurchaseConfirmationItems { get; set; } = new List<TbSaleConfirmationItem>();
    public ICollection<TbWishlistItem> WishlistItems { get; set; } = new List<TbWishlistItem>();
    public ICollection<TbCartItem> CartItems { get; set; } = new List<TbCartItem>();
    public ICollection<TbProductView> ProductWatches { get; set; } = new List<TbProductView>();
    public ICollection<TbBranchInventory> BranchInventories { get; set; } = new List<TbBranchInventory>();
    public ICollection<TbReservationItem> ReservationItems { get; set; } = new List<TbReservationItem>();
    public ICollection<TbDeliveryOrderItem> DeliveryOrderItems { get; set; } = new List<TbDeliveryOrderItem>();
    #endregion
}
