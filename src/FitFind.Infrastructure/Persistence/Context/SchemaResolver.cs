using FitFind.Domain.Entities.Accounting;
using FitFind.Domain.Entities.Ads;
using FitFind.Domain.Entities.Billing;
using FitFind.Domain.Entities.Billing.Refund;
using FitFind.Domain.Entities.Core;
using FitFind.Domain.Entities.Core.Product;
using FitFind.Domain.Entities.Delivery;
using FitFind.Domain.Entities.Engagement;
using FitFind.Domain.Entities.Identity;
using FitFind.Domain.Entities.Inventory;
using FitFind.Domain.Entities.Merchant;
using FitFind.Domain.Entities.Notification;
using FitFind.Domain.Entities.Purchase;
using FitFind.Domain.Entities.Reservation;
using FitFind.Domain.Entities.Subscription;
using FitFind.Domain.Entities.Subscription.Plans;
using FitFind.Domain.Entities.Support;
using FitFind.Infrastructure.Identity;
using SharedKernel.Domains.Models.Logging;
using SharedKernel.Domains.Models.RefreshToken;

namespace FitFind.Infrastructure.Persistence.Context;

public static class SchemaResolver
{
    #region Schema Name Constants

    public const string Identity = "Identity";
    public const string Audit = "Audit";
    public const string Core = "Core";
    public const string Auth = "Auth";
    public const string Merchant = "Merchant";
    public const string Catalog = "Catalog";
    public const string Inventory = "Inventory";
    public const string Commerce = "Commerce";
    public const string Engagement = "Engagement";
    public const string Billing = "Billing";
    public const string Platform = "Platform";
    public const string Delivery = "Delivery";
    public const string Reservation = "Reservation";
    public const string Purchase = "Purchase";
    public const string Ads = "Ads";
    public const string Support = "Support";
    public const string Accounting = "Accounting";

    #endregion

    private static readonly Dictionary<string, string> _schemaMap = new()
    {
        // Identity
        { nameof(TbUser),                    Identity },
        { nameof(TbRole),                    Identity },
        { nameof(TbRefreshToken),            Identity },
        { nameof(TbUserSession),             Identity },
        { nameof(TbCustomer),                Identity },
        { nameof(TbSeller),                  Identity },
        { nameof(TbSystemTeam),              Identity },
        { nameof(TbAuditLog),                Audit },

        // Core
        { nameof(TbCurrency),                Core },
        { nameof(TbAddress),                 Core },
        { nameof(TbCategory),                Core },
        { nameof(TbProduct),                 Core },
        { nameof(TbProductVariant),          Core },
        { nameof(TbProductImage),            Core },
        { nameof(TbProductTag),              Core },
        { nameof(TbProductTagProduct),       Core },

        // Inventory
        { nameof(TbBranchInventory),         Inventory },
        { nameof(TbInventoryIntegration),    Inventory },

        // Ads
        { nameof(TbAdCampaign),              Ads },
        { nameof(TbAdCreative),              Ads },
        { nameof(TbAdTargeting),             Ads },
        { nameof(TbAdTargetingTag),          Ads },
        { nameof(TbAdMetric),                Ads },

        // Delivery
        { nameof(TbDeliveryOrder),           Delivery },
        { nameof(TbDeliveryOrderItem),       Delivery },
        { nameof(TbDeliveryReturn),          Delivery },
        { nameof(TbDeliveryReturnItem),      Delivery },

        // Reservation
        { nameof(TbReservation),             Reservation },
        { nameof(TbReservationItem),         Reservation },

        // Purchase
        { nameof(TbPurchaseConfirmation),    Purchase },
        { nameof(TbPurchaseConfirmationItem),Purchase },

        // Merchant
        { nameof(TbBusiness),                Merchant },
        { nameof(TbStoreProfile),            Merchant },
        { nameof(TbBranch),                  Merchant },
        { nameof(TbBranchHoliday),           Merchant },
        { nameof(TbBusinessEmployee),        Merchant },
        { nameof(TbBusinessInvitation),      Merchant },
        { nameof(TbDemoRequest),             Merchant },
        { nameof(TbMerchantInvitation),      Merchant },
        { nameof(TbCollection),              Merchant },
        { nameof(TbCollectionProduct),       Merchant },
        { nameof(TbProductPromotion),        Merchant },

        // Engagement
        { nameof(TbProductReview),           Engagement },
        { nameof(TbWishlistItem),            Engagement },
        { nameof(TbShopFollow),              Engagement },
        { nameof(TbCustomerPreference),      Engagement },
        { nameof(TbCustomerFavoriteShop),    Engagement },
        { nameof(TbCustomerFavoriteBrand),   Engagement },
        { nameof(TbProductWatch),            Engagement },
        { nameof(TbRecentlyViewedProduct),   Engagement },
        { nameof(TbSearchHistory),           Engagement },
        { nameof(TbCartItem),                Engagement },

        // Billing
        { nameof(TbSubscriptionPlan),        Billing },
        { nameof(TbFeature),                 Billing },
        { nameof(TbFeatureValue),            Billing },
        { nameof(TbPlanFeature),             Billing },
        { nameof(TbBusinessSubscription),    Billing },
        { nameof(TbPaymentTransaction),      Billing },
        { nameof(TbPaymentAllocation),       Billing },
        { nameof(TbRefund),                  Billing },
        { nameof(TbRefundItem),              Billing },

        // Accounting
        { nameof(TbAccount),              Accounting },
        { nameof(TbJournalEntry),         Accounting },
        { nameof(TbJournalEntryLine),     Accounting },
        { nameof(TbFinancialDisbursement),Accounting },
        { nameof(TbCommissionTransaction), Accounting },

        // Platform
        { nameof(TbNotification),            Platform },
        { nameof(TbNotificationPreference),  Platform },
        { nameof(TbNotificationDelivery),    Platform },

        // Support
        { nameof(TbSupportCategory),         Support },
        { nameof(TbSupportTicket),           Support },
        { nameof(TbSupportTicketAssignment), Support },
        { nameof(TbSupportTicketAttachment), Support },
        { nameof(TbSupportTicketMessage),    Support },
        { nameof(TbSupportTicketStatusHistory), Support },
    };

    /// <summary>
    /// Returns the SQL Server schema name for the given entity type.
    /// Falls back to "dbo" if not explicitly mapped.
    /// </summary>
    public static string Resolve(Type entityType)
        => _schemaMap.TryGetValue(entityType.Name, out string? schema)
            ? schema
            : "dbo";
}
