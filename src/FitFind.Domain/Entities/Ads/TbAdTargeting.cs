namespace FitFind.Domain.Entities.Ads;

/// <summary>
/// Geographic and demographic targeting rules for an ad campaign.
/// </summary>
public class TbAdTargeting : SharedKernelBaseTable
{
    public Guid CampaignId { get; set; }
    public string? LocationName { get; set; }
    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }
    public int? RadiusKm { get; set; }
    public int? MinAge { get; set; }
    public int? MaxAge { get; set; }

    #region Relations Props
    public TbAdCampaign? Campaign { get; set; }
    public ICollection<TbAdTargetingTag> Tags { get; set; } = new List<TbAdTargetingTag>();
    #endregion
}
