using FitFind.Domain.Entities.Identity;

namespace FitFind.Domain.Entities.Engagement;

/// <summary>
/// Search query and filters recorded for a customer.
/// </summary>
public class TbSearchHistory : SharedKernelBaseTable
{
    public Guid? CustomerId { get; set; }
    public string SearchTerm { get; set; } = null!;
    public string? Filters { get; set; }
    public int ResultCount { get; set; }
    public DateTime SearchedAt { get; set; }
    public TbCustomer Customer { get; set; }

}
