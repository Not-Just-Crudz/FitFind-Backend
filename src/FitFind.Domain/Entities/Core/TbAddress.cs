namespace FitFind.Domain.Entities.Core;

public class TbAddress : SharedKernelBaseTable
{
    public Guid UserId { get; set; }
    public string? StreetName { get; set; }
    public int? BuildingNo { get; set; }
    public string? City { get; set; }
    public string? Region { get; set; }
    public string? PostalCode { get; set; }
    public string? CountryCode { get; set; }
}
