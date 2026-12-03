namespace FitFind.Domain.Entities.Engagement;

public class TbCustomerFavoriteBrand : SharedKernelBaseTable
{
    public Guid CustomerId { get; set; }
    public string BrandName { get; set; } = null!;

    #region Relations Props
    #endregion
}
