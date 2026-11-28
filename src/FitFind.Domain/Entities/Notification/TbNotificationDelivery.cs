using FitFind.Domain.Enums;

namespace FitFind.Domain.Entities.Notification;

public class TbNotificationDelivery : SharedKernelBaseTable
{
    public Guid NotificationId { get; set; }
    public NotificationChannelType Channel { get; set; }
    public NotificationDeliveryStatusType Status { get; set; } = NotificationDeliveryStatusType.Queued;
    public string? ProviderReference { get; set; }
    public DateTime? SentAtUtc { get; set; }
    public string? FailureReason { get; set; }

    public TbNotification? Notification { get; set; }
}
