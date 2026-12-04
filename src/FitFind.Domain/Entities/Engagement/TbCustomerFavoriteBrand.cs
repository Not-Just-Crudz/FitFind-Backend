using FitFind.Domain.Entities.Identity;

namespace FitFind.Domain.Entities.Engagement;

/// <summary>
/// Brand saved as a favorite by a customer.
/// </summary>
public class TbCustomerFavoriteBrand : SharedKernelBaseTable
{
    public Guid CustomerId { get; set; }
    public string BrandName { get; set; } = null!;

    #region Relations Props
    public TbCustomer Customer { get; set; }

    #endregion
}
