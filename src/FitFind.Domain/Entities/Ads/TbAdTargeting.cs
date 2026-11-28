namespace FitFind.Domain.Entities.Ads;

public class TbAdTargeting : SharedKernelBaseTable
{
    public Guid CampaignId { get; set; }
    public string? LocationName { get; set; }
    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }
    public int? RadiusKm { get; set; }
    public int? MinAge { get; set; }
    public int? MaxAge { get; set; }

    public TbAdCampaign? Campaign { get; set; }
    public ICollection<TbAdTargetingTag> Tags { get; set; } = new List<TbAdTargetingTag>();
}
