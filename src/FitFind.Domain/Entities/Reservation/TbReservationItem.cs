using FitFind.Domain.Entities.Core.Product;
using FitFind.Domain.Entities.Purchase;

namespace FitFind.Domain.Entities.Reservation;

/// <summary>
/// Line item in a reservation with product and price snapshots captured at reservation time.
/// </summary>
public class TbReservationItem : SharedKernelBaseTable
{
    public Guid ReservationId { get; set; }
    public Guid ProductVariantId { get; set; }
    public string ProductNameSnapshot { get; set; } = null!;
    public string? VariantSnapshot { get; set; }
    public string? SKUSnapshot { get; set; }
    public decimal Quantity { get; set; }
    public decimal UnitPriceSnapshot { get; set; }

    #region Relations Props
    public TbReservation? Reservation { get; set; }
    public TbProductVariant? ProductVariant { get; set; }
    public ICollection<TbSaleConfirmationItem> PurchaseConfirmationItems { get; set; } = new List<TbSaleConfirmationItem>();
    #endregion
}
