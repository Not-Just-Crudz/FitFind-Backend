using FitFind.Domain.Entities.Billing;
using FitFind.Domain.Entities.Core;
using FitFind.Domain.Entities.Merchant;
using FitFind.Domain.Entities.Purchase;
using FitFind.Domain.Enums;

namespace FitFind.Domain.Entities.Reservation;

/// <summary>
/// Reservation request for products at a branch, including fee, status, and timing details.
/// </summary>
public class TbReservation : SharedKernelBaseTable
{
    public Guid CustomerId { get; set; }
    public Guid BranchId { get; set; }
    public Guid PaymentTransactionId { get; set; }

    public ReservationStatus Status { get; set; } = ReservationStatus.Pending;
    public decimal ReservationFeeAmount { get; set; }
    public Guid CurrencyId { get; set; }
    public string? CustomerNote { get; set; }
    public string? MerchantNote { get; set; }
    public DateTime RequestedAtUtc { get; set; }
    public DateTime? DeclinedAtUtc { get; set; }
    public DateTime? ApprovedAt { get; set; }
    public DateTime? ReadyAtUtc { get; set; }
    public DateTime? ExpiresAt { get; set; }

    #region Relations Props
    public TbPaymentTransaction PaymentTransaction { get; set; } = new TbPaymentTransaction();
    public TbBranch? Branch { get; set; }
    public TbCurrency Currency { get; set; } = null!;
    public ICollection<TbSaleConfirmation> PurchaseConfirmations { get; set; } = new List<TbSaleConfirmation>();
    public ICollection<TbReservationItem> ReservationItems { get; set; } = new List<TbReservationItem>();
    public ICollection<TbPaymentAllocation> PaymentAllocations { get; set; } = new List<TbPaymentAllocation>();
    #endregion
}
