namespace FitFind.Domain.Entities.Ads;

public class TbAdCreative : SharedKernelBaseTable
{
    public Guid CampaignId { get; set; }
    public string CreativeType { get; set; } = null!;
    public string? Headline { get; set; }
    public string? BodyText { get; set; }
    public string? ImageUrl { get; set; }
    public string? VideoUrl { get; set; }
    public string TargetUrl { get; set; } = null!;
    public bool IsActive { get; set; } = true;

    public TbAdCampaign? Campaign { get; set; }
}
