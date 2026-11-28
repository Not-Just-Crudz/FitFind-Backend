namespace FitFind.Domain.Enums;

public enum PaymentTransactionStatus
{
    Initiated,
    Pending,
    Succeeded,
    Failed,
    Cancelled,
    Refunded,
    PartiallyRefunded
}
