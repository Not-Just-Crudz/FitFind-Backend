using FitFind.Domain.Entities.Core;

namespace FitFind.Domain.Entities.Ads;

/// <summary>
/// Daily performance metrics recorded for an ad campaign, such as impressions, clicks, conversions, and spend.
/// </summary>
public class TbAdMetric : SharedKernelBaseTable
{
    public Guid CampaignId { get; set; }
    public DateTime MetricDate { get; set; }
    public long Impressions { get; set; }
    public long Clicks { get; set; }
    public long Conversions { get; set; }
    public decimal SpendAmount { get; set; }
    public Guid CurrencyId { get; set; }

    public TbAdCampaign? Campaign { get; set; }
    public TbCurrency Currency { get; set; } = null!;
}
