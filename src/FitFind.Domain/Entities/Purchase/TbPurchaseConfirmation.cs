using FitFind.Domain.Enums;
using FitFind.Domain.Entities.Merchant;
using FitFind.Domain.Entities.Delivery;

namespace FitFind.Domain.Entities.Reservation;

public class TbPurchaseConfirmation : SharedKernelBaseTable
{
    public Guid CustomerUserId { get; set; }
    public Guid BranchId { get; set; }
    public Guid? ReservationId { get; set; }
    public Guid? DeliveryOrderId { get; set; }
    public PurchaseConfirmationStatus ConfirmationStatus { get; set; } = PurchaseConfirmationStatus.Confirmed;

    public DateTime ConfirmedAtUtc { get; set; }

    public TbBranch Branch { get; set; } = new TbBranch();
    public TbReservation? Reservation { get; set; }
    public TbDeliveryOrder? DeliveryOrder { get; set; }
}
