using FitFind.Domain.Entities.Core;
using FitFind.Domain.Entities.Delivery;
using FitFind.Domain.Entities.Reservation;
using FitFind.Domain.Entities.Inventory;
using FitFind.Domain.Entities.Purchase;

namespace FitFind.Domain.Entities.Merchant;

/// <summary>
/// Physical branch or store location belonging to a business.
/// </summary>
public class TbBranch : SharedKernelBaseTable
{
    public Guid BusinessId { get; set; }
    public Guid? AddressId { get; set; }
    public string Name { get; set; } = null!;
    public string? PhoneNumber { get; set; }
    public TimeOnly? OpenFrom { get; set; }
    public TimeOnly? OpenTo { get; set; }
    public bool IsActive { get; set; } = true;

    public TbBusiness? Business { get; set; }
    public TbAddress? Address { get; set; }
    public ICollection<TbBranchHoliday> Holidays { get; set; } = new List<TbBranchHoliday>();
    public ICollection<TbSaleConfirmation> PurchaseConfirmations { get; set; } = new List<TbSaleConfirmation>();
    public ICollection<TbBranchInventory> BranchInventories { get; set; } = new List<TbBranchInventory>();
    public ICollection<TbReservation> Reservations { get; set; } = new List<TbReservation>();
    public ICollection<TbDeliveryReturn> DeliveryReturns { get; set; } = new List<TbDeliveryReturn>();
    public ICollection<TbDeliveryOrder> DeliveryOrders { get; set; } = new List<TbDeliveryOrder>();
}
