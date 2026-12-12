using FitFind.Domain.Entities.Accounting;
using FitFind.Domain.Entities.Ads;
using FitFind.Domain.Entities.Billing;
using FitFind.Domain.Entities.Delivery;
using FitFind.Domain.Entities.Reservation;
using FitFind.Domain.Entities.Subscription;
using FitFind.Domain.Entities.Core.Product;
using FitFind.Domain.Entities.Engagement;
using FitFind.Domain.Entities.Inventory;
using FitFind.Domain.Entities.Support;
using FitFind.Domain.Enums;

namespace FitFind.Domain.Entities.Merchant;

/// <summary>
/// Merchant business profile and storefront details on the platform.
/// </summary>
public class TbBusiness : SharedKernelBaseTable
{
    public string? LegalName { get; set; }
    public string DisplayName { get; set; } = null!;
    public string? Description { get; set; }
    public string? LogoUrl { get; set; }
    public string Email { get; set; } = null!;
    public string? PhoneNumber { get; set; } = null!;

    public string Slug { get; set; } = null!;
    public string? CoverImageUrl { get; set; }

    public string? WebsiteUrl { get; set; }
    public string? FacebookUrl { get; set; }
    public string? InstagramUrl { get; set; }
    public string? TwitterUrl { get; set; }
    public Guid DemoReqId { get; set; }
    public TbDemoRequest DemoReq { get; set; }

    public BusinessVerificationStatus VerificationStatus { get; set; } = BusinessVerificationStatus.Unverified;
    public decimal? DeliveryCommissionPercentage { get; set; }

    #region Relations Props
    public ICollection<TbProduct> Products { get; set; } = new List<TbProduct>();
    public ICollection<TbAccount> Accounts { get; set; } = new List<TbAccount>();
    public ICollection<TbCustomerFavoriteBusiness> CustomerFavoriteShops { get; set; } = new List<TbCustomerFavoriteBusiness>();
    public ICollection<TbShopFollow> ShopFollows { get; set; } = new List<TbShopFollow>();
    public ICollection<TbSupportTicket> SupportTickets { get; set; } = new List<TbSupportTicket>();
    public ICollection<TbInventoryIntegration> InventoryIntegrations { get; set; } = new List<TbInventoryIntegration>();
    public ICollection<TbBranch> Branches { get; set; } = new List<TbBranch>();
    public ICollection<TbCommissionTransaction> CommissionTransactions { get; set; } = new List<TbCommissionTransaction>();
    public ICollection<TbJournalEntryLine> JournalEntryLines { get; set; } = new List<TbJournalEntryLine>();
    public ICollection<TbPaymentTransaction> PaymentTransactions { get; set; } = new List<TbPaymentTransaction>();
    public ICollection<TbBusinessSubscription> BusinessSubscriptions { get; set; } = new List<TbBusinessSubscription>();
    public ICollection<TbAdCampaign> AdCampaigns { get; set; } = new List<TbAdCampaign>();
    #endregion
}
