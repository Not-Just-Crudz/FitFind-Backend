namespace FitFind.Domain.Entities.Ads;

public class TbAdTargeting : SharedKernelBaseTable
{
    public Guid CampaignId { get; set; }
    public string TargetingType { get; set; } = null!;
    public string? LocationName { get; set; }
    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }
    public int? RadiusKm { get; set; }
    public int? MinAge { get; set; }
    public int? MaxAge { get; set; }
    public string? InterestTags { get; set; }

    public TbAdCampaign? Campaign { get; set; }
}
