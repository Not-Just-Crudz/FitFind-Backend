using FitFind.Domain.Entities.Accounting;

namespace FitFind.Domain.Entities.Identity;

/// <summary>
/// Seller profile for a user. The primary key is the user's id (one-to-one child of TbUser).
/// </summary>
public class TbSeller : SharedKernelBaseTable
{
    public Guid UserId { get; set; }

    #region Relations Props
    public ICollection<TbCommissionTransaction> CommissionTransactions { get; set; }
        = new List<TbCommissionTransaction>();
    #endregion
}
