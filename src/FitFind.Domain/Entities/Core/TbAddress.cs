using FitFind.Domain.Entities.Merchant;
using FitFind.Domain.Entities.Core;

namespace FitFind.Domain.Entities.Core;

public class TbAddress : SharedKernelBaseTable
{
    public string? StreetName { get; set; }
    public string? AddressLine { get; set; }
    public int? BuildingNo { get; set; }
    public string? City { get; set; }
    public string? Region { get; set; }
    public string? PostalCode { get; set; }
    public string? CountryCode { get; set; }
    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }

    #region Relations Props
    public ICollection<TbBranch> Branches { get; set; } = new List<TbBranch>();
    #endregion
}
