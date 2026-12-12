using FitFind.Domain.Entities.Core.Product;
using FitFind.Domain.Entities.Identity;
using FitFind.Domain.Entities.Merchant;

namespace FitFind.Domain.Entities.Engagement;

/// <summary>
/// Product variant a customer is watching for availability or price changes.
/// </summary>
public class TbProductView
{
    public Guid? CustomerId { get; set; }
    public Guid ProductVariantId { get; set; }
    public Guid BranchId { get; set; }
    public DateTimeOffset ViewedAt { get; set; }

    #region Relations Props
    public TbProductVariant ProductVariant { get; set; }
    public TbCustomer? Customer { get; set; }
    public TbBranch Branch { get; set; }
    #endregion
}
