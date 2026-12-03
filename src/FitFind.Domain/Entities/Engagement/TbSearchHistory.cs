namespace FitFind.Domain.Entities.Engagement;

public class TbSearchHistory : SharedKernelBaseTable
{
    public Guid? CustomerUserId { get; set; }
    public string SearchTerm { get; set; } = null!;
    public string? Filters { get; set; }
    public int ResultCount { get; set; }
    public DateTime SearchedAt { get; set; }
}
