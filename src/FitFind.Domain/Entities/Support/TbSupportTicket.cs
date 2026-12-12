using FitFind.Domain.Entities.Merchant;
using FitFind.Domain.Enums;

namespace FitFind.Domain.Entities.Support;

/// <summary>
/// Support ticket raised by a customer, optionally against a business, with status and priority.
/// </summary>
public class TbSupportTicket : SharedKernelBaseTable
{
    public Guid UserId { get; set; }
    public Guid? BusinessId { get; set; }

    public Guid CategoryId { get; set; }

    public string Subject { get; set; } = null!;
    public string Description { get; set; } = null!;

    public SupportTicketStatus Status { get; set; }
        = SupportTicketStatus.Open;

    public SupportTicketPriority Priority { get; set; }
        = SupportTicketPriority.Normal;

    public string? Resolution { get; set; }
    public DateTime? ResolvedAtUtc { get; set; }
    public DateTime? ClosedAtUtc { get; set; }

    public TbSupportCategory? Category { get; set; }
    public TbBusiness? Business { get; set; }

    #region Relations Props
    public ICollection<TbSupportTicketMessage> Messages { get; set; } = new List<TbSupportTicketMessage>();
    public ICollection<TbSupportTicketAssignment> Assignments { get; set; } = new List<TbSupportTicketAssignment>();
    public ICollection<TbSupportTicketStatusHistory> StatusHistories { get; set; } = new List<TbSupportTicketStatusHistory>();
    #endregion
}
