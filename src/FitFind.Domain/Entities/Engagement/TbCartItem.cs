using FitFind.Domain.Entities.Identity;

namespace FitFind.Domain.Entities.Engagement;

/// <summary>
/// Product variant currently in a customer's shopping cart.
/// </summary>
public class TbCartItem : SharedKernelBaseTable
{
    public Guid CustomerId { get; set; }
    public Guid ProductVariantId { get; set; }
    public int Quantity { get; set; }

    #region Relations Props
    public TbCustomer Customer { get; set; } = null!;
    #endregion
}
