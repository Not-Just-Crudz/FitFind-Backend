using FitFind.Domain.Entities.Merchant;

namespace FitFind.Domain.Entities.Core;
/// <summary>
/// Postal address used by branches and business demo requests.
/// </summary>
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
