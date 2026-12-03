using FitFind.Domain.Entities.Billing.Refund;
using FitFind.Domain.Entities.Engagement;

namespace FitFind.Domain.Entities.Identity;

/// <summary>
/// Customer profile for a user. The primary key is the user's id (one-to-one child of TbUser).
/// </summary>
public class TbCustomer : SharedKernelBaseTable
{
    public Guid UserId { get; set; }

    #region Relations Props
    public ICollection<TbRefund> Refunds { get; set; } = new List<TbRefund>();
    public ICollection<TbCartItem> CartItems { get; set; } = new List<TbCartItem>();
    #endregion
}
