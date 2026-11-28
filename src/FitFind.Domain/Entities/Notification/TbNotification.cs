using FitFind.Domain.Enums;

namespace FitFind.Domain.Entities.Notification;

public class TbNotification : SharedKernelBaseTable
{
    public Guid UserId { get; set; }
    public string Title { get; set; } = null!;
    public string Message { get; set; } = null!;
    public NotificationType Type { get; set; }
    public bool IsRead { get; set; }
    public DateTime? ReadAtUtc { get; set; }
}
