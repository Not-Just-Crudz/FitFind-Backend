using FitFind.Domain.Entities.Core;

namespace FitFind.Domain.Entities.Reservation;

public class TbReservationItem : SharedKernelBaseTable
{
    public Guid ReservationId { get; set; }
    public Guid ProductVariantId { get; set; }
    public string ProductNameSnapshot { get; set; } = null!;
    public string? VariantSnapshot { get; set; }
    public string? SKUSnapshot { get; set; }
    public decimal Quantity { get; set; }
    public decimal UnitPriceSnapshot { get; set; }
    public string CurrencyCode { get; set; } = null!;

    public TbReservation? Reservation { get; set; }
    public TbProductVariant? ProductVariant { get; set; }
}
