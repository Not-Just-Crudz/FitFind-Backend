using FitFind.Domain.Enums;

namespace FitFind.Domain.Entities.Notification;

/// <summary>
/// Feature Priority: P1
/// Stores user preferences for receiving notifications.
/// </summary>
public class TbNotificationPreference : SharedKernelBaseTable
{
    public Guid UserId { get; set; }

    public NotificationType Type { get; set; }

    public NotificationChannelType Channel { get; set; }

    public bool IsEnabled { get; set; } = true;
}
