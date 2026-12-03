using FitFind.Domain.Enums;
using FitFind.Domain.Entities.Merchant;
using FitFind.Domain.Entities.Delivery;
using FitFind.Domain.Entities.Reservation;
using FitFind.Domain.Entities.Identity;

namespace FitFind.Domain.Entities.Purchase;

public class TbPurchaseConfirmation : SharedKernelBaseTable
{
    public Guid CustomerId { get; set; }
    public Guid BranchId { get; set; }
    public Guid? ReservationId { get; set; }
    public Guid? DeliveryOrderId { get; set; }
    public PurchaseConfirmationStatus ConfirmationStatus { get; set; } = PurchaseConfirmationStatus.Confirmed;

    public DateTime ConfirmedAtUtc { get; set; }

    public TbBranch Branch { get; set; } = new TbBranch();
    public TbCustomer Customer { get; set; } = new TbCustomer();
    public TbReservation? Reservation { get; set; }
    public TbDeliveryOrder? DeliveryOrder { get; set; }
    public ICollection<TbPurchaseConfirmationItem> PurchaseConfirmationItems { get; set; } = new List<TbPurchaseConfirmationItem>();
}
