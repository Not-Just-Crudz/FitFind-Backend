using FitFind.Domain.Enums;

namespace FitFind.Domain.Entities.Ads;

/// <summary>
/// Creative asset, such as a headline, image, video, or link, shown for an ad campaign.
/// </summary>
public class TbAdCreative : SharedKernelBaseTable
{
    public Guid CampaignId { get; set; }
    public AdCreativeType Type { get; set; }
    public string? Headline { get; set; }
    public string? BodyText { get; set; }
    public string? ImageUrl { get; set; }
    public string? VideoUrl { get; set; }
    public string TargetUrl { get; set; } = null!;
    public bool IsActive { get; set; } = true;

    public TbAdCampaign? Campaign { get; set; }
}
