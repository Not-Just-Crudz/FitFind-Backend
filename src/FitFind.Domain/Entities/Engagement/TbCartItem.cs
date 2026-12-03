using FitFind.Domain.Entities.Identity;

namespace FitFind.Domain.Entities.Engagement;

public class TbCartItem : SharedKernelBaseTable
{
    public Guid CustomerId { get; set; }
    public Guid ProductVariantId { get; set; }
    public int Quantity { get; set; }

    #region Relations Props
    public TbCustomer Customer { get; set; } = null!;
    #endregion
}
