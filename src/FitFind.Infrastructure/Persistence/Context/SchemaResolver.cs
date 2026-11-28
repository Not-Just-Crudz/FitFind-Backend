using FitFind.Domain.Entities.Billing;
using FitFind.Domain.Entities.Core;
using FitFind.Domain.Entities.Engagement;
using FitFind.Domain.Entities.Inventory;
using FitFind.Domain.Entities.Merchant;
using FitFind.Domain.Entities.Platform;
using SharedKernel.Domains.Models.Logging;
using SharedKernel.Domains.Models.RefreshToken;
using FitFind.Domain.Entities.Reservation;
using FitFind.Infrastructure.Identity;
using FitFind.Domain.Entities.Delivery;
using FitFind.Domain.Entities.Subscription;
using FitFind.Domain.Entities.Engagement.Question;
using FitFind.Domain.Entities.Purchase;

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

    #endregion

    private static readonly Dictionary<string, string> _schemaMap = new()
    {
        // Identity
        { nameof(TbUser),                    Identity },
        { nameof(TbRole),                    Identity },
        { nameof(TbRefreshToken),            Identity },
        { nameof(TbUserSession),             Identity },
        { nameof(TbAuditLog),                Audit },

        // Core: generic ecommerce content
        { nameof(TbAddress),                 Core },
        { nameof(TbCategory),                Core },
        { nameof(TbProduct),                 Core },
        { nameof(TbProductVariant),          Core },
        { nameof(TbProductImage),            Core },

        // Delivery
        { nameof(TbDeliveryOrder),           Delivery },
        { nameof(TbDeliveryOrderItem),       Delivery },

        // Reservation
        { nameof(TbReservation),             Reservation },
        { nameof(TbReservationItem),         Reservation },
        { nameof(TbPurchaseConfirmation),    Reservation },
        { nameof(TbPurchaseConfirmationItem),Reservation },

        // Merchant
        { nameof(TbBusiness),                Merchant },
        { nameof(TbStoreProfile),            Merchant },
        { nameof(TbBranch),                  Merchant },
        { nameof(TbBusinessEmployee),        Merchant },
        { nameof(TbCollection),              Merchant },
        { nameof(TbCollectionProduct),       Merchant },

        // Inventory
        { nameof(TbBranchInventory),         Inventory },
        { nameof(TbBranchPrice),             Inventory },

        // Engagement
        { nameof(TbProductReview),           Engagement },
        { nameof(TbCustomerPreference),      Engagement },
        { nameof(TbCustomerPreferenceStyle), Engagement },
        { nameof(TbCustomerPreferenceColor), Engagement },
        { nameof(TbWishlistItem),            Engagement },
        { nameof(TbShopFollow),              Engagement },
        { nameof(TbProductWatch),            Engagement },
        { nameof(TbRecentlyViewedProduct),   Engagement },
        { nameof(TbCustomerQuestion),        Engagement },
        { nameof(TbQuestionMessage),         Engagement },
        { nameof(TbSupportCase),             Engagement },
        { nameof(TbSupportCaseMessage),      Engagement },

        // Billing
        { nameof(TbSubscriptionPlan),        Billing },
        { nameof(TbFeature),                 Billing },
        { nameof(TbPlanFeature),             Billing },
        { nameof(TbBusinessSubscription),    Billing },
        { nameof(TbPaymentTransaction),      Billing },
        { nameof(TbPaymentAllocation),       Billing },

        // Platform
        { nameof(TbNotification),            Platform },
        { nameof(TbNotificationPreference),  Platform },
        { nameof(TbNotificationDelivery),    Platform },
        { nameof(TbBusinessInsight),         Platform },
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
