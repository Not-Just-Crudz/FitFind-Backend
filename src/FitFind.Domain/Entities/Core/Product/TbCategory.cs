namespace FitFind.Domain.Entities.Core;

public class TbCategory : SharedKernelBaseTable
{
    public Guid? ParentCategoryId { get; set; }
    public string Name { get; set; } = null!;
    public string Slug { get; set; } = null!;
    public string? Description { get; set; }

    public TbCategory? ParentCategory { get; set; }
}
