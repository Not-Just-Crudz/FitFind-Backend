namespace FitFind.Domain.Entities.Merchant;

public class TbBranch : SharedKernelBaseTable
{
    public Guid BusinessId { get; set; }
    public string Name { get; set; } = null!;
    public string? AddressLine { get; set; }
    public string? City { get; set; }
    public string? Region { get; set; }
    public string? CountryCode { get; set; }
    public string? PostalCode { get; set; }
    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }
    public string? PhoneNumber { get; set; }
    public TimeOnly? OpenFrom { get; set; }
    public TimeOnly? OpenTo { get; set; }
    public bool IsActive { get; set; } = true;

    public TbBusiness? Business { get; set; }
    public ICollection<TbBranchHoliday> Holidays { get; set; } = new List<TbBranchHoliday>();
}
