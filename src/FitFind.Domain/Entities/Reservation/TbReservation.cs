using FitFind.Domain.Enums;
using FitFind.Domain.Entities.Merchant;
using FitFind.Domain.Entities.Billing;

namespace FitFind.Domain.Entities.Reservation;

public class TbReservation : SharedKernelBaseTable
{
    public Guid CustomerUserId { get; set; }
    public Guid BranchId { get; set; }
    public Guid PaymentTransactionId { get; set; }

    public ReservationStatus Status { get; set; } = ReservationStatus.Pending;
    public decimal ReservationFeeAmount { get; set; }
    public string CurrencyCode { get; set; } = null!;
    public string? CustomerNote { get; set; }
    public string? MerchantNote { get; set; }
    public DateTime RequestedAtUtc { get; set; }
    public DateTime? DecidedAtUtc { get; set; }
    public DateTime? ReadyAtUtc { get; set; }
    public DateTime? ClosedAtUtc { get; set; }

    public TbPaymentTransaction PaymentTransaction { get; set; } = new TbPaymentTransaction();
    public TbBranch? Branch { get; set; }
}
