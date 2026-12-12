using FitFind.Domain.Entities.Notification;
using FitFind.Domain.Entities.Support;
using SharedKernel.Infra.Identity;

namespace FitFind.Infrastructure.Identity;

/// <summary>
/// Application user account and its related customer, merchant, notification, and support data.
/// </summary>
public class TbUser : SharedKernelAppUser
{
    public TbUser() : base() { }

    public TbUser(string userName) : base(userName) { }

    public string? ProfileImageUrl { get; set; }

    public ICollection<TbNotification> Notifications { get; set; } = new List<TbNotification>();
    public ICollection<TbNotificationPreference> NotificationPreferences { get; set; } = new List<TbNotificationPreference>();

    public ICollection<TbSupportTicketMessage> SentMessages { get; set; } = new List<TbSupportTicketMessage>();
}
