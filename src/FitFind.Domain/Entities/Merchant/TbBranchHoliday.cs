using FitFind.Domain.Enums;

namespace FitFind.Domain.Entities.Merchant;

/// <summary>
/// One-time or recurring holiday closure for a branch.
/// </summary>
public class TbBranchHoliday : SharedKernelBaseTable
{
    public Guid BranchId { get; set; }
    public BranchHolidayType HolidayType { get; set; } = BranchHolidayType.OneTime;
    public DateOnly? HolidayDate { get; set; }
    public DayOfWeek? DayOfWeek { get; set; }
    public string? Name { get; set; }
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;

    public TbBranch? Branch { get; set; }
}
